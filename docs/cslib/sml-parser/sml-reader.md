# SmlReader - SML Text to SecsMessage

## SML Format

SML (SECS Message Language) is a human-readable text representation of SECS messages:

```
MessageName:'S<stream>F<function>' W
    <Format [count] value>
.
```

- `W` = Wait for reply (ReplyExpected = true)
- `.` = Message terminator
- `>` = End of item
- Items are indented with spaces (default 4)

### Example

```
EstablishCommunicationsRequest_Host:'S1F13' W
    <A [5] SECS-II>
    <L [0] >
.
```

## API

```csharp
namespace Secs4Net.Sml;

public static class SmlReader
{
    // Parse single message from string
    public static SecsMessage ToSecsMessage(this string str);

    // Parse single message from TextReader
    public static SecsMessage ToSecsMessage(this TextReader sr);

    // Parse single message async
    public static Task<SecsMessage> ToSecsMessageAsync(this TextReader sr);

    // Parse all messages from TextReader
    public static IAsyncEnumerable<SecsMessage> ToSecsMessages(this TextReader reader);
}
```

## Parsing Algorithm

### First Line Parse
```
"Name:'S1F13' W"
  → name = "Name"
  → s = 1, f = 13, replyExpected = true
```

### Item Parse (per line)

```
"<L [3] "           → List with 3 items, push stack
    "<A [5] hello>"  → ASCII item, add to current list
    "<U1 [2] 1 2>"   → U1 item with values [1, 2], add to list
">"                  → Pop stack, create L(items), add to parent list
```

Stack-based approach handles nested lists:
1. `<L [N]` → push new list builder
2. `<Format [count] value>` → create item, add to stack top
3. `>` → pop list builder, create L(items), add to parent (or set as root)

### Format Parsing

```csharp
static SecsFormat ParseFormat(ReadOnlySpan<char> format)
{
    return format.ToString() switch
    {
        "A" => SecsFormat.ASCII,
        "JIS8" or "J" => SecsFormat.JIS8,
        "Bool" or "Boolean" => SecsFormat.Boolean,
        "Binary" or "B" => SecsFormat.Binary,
        "I1" => SecsFormat.I1, "I2" => SecsFormat.I2,
        "I4" => SecsFormat.I4, "I8" => SecsFormat.I8,
        "U1" => SecsFormat.U1, "U2" => SecsFormat.U2,
        "U4" => SecsFormat.U4, "U8" => SecsFormat.U8,
        "F4" => SecsFormat.F4, "F8" => SecsFormat.F8,
        "L" => SecsFormat.List,
        _ => throw SecsException
    };
}
```

### Value Parsing by Format

| Format | Parser | Example |
|--------|--------|---------|
| A / JIS8 | String (trim quotes/spaces) | `'hello'` → "hello" |
| B (Binary) | Hex bytes | `0x0D 0x0A` |
| I1 | sbyte.Parse | `-1 2` |
| I2 | short.Parse | `-100 200` |
| I4 | int.Parse | `-1000 2000` |
| I8 | long.Parse | `-10000 20000` |
| U1 | byte.Parse | `1 2 3` |
| U2 | ushort.Parse | `100 200` |
| U4 | uint.Parse | `1000 2000` |
| U8 | ulong.Parse | `10000 20000` |
| F4 | float.Parse | `1.5 2.5` |
| F8 | double.Parse | `1.5 2.5` |
| Boolean | bool.Parse | `True False` |

### Inline List Syntax

For single-element inline lists:
```
<U2 [2] 18000 18001>   → U2 item
<U2 [1] 18000>         → U2 item
<U2 [1] 18000  >       → same (trailing space before > is allowed)
```

## Termination Conditions

Parsing stops when a line starts with `.` (message terminator) or end of stream.
