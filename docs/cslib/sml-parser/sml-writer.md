# SmlWriter - SecsMessage to SML Text

## API

```csharp
namespace Secs4Net.Sml;

public static class SmlWriter
{
    public static int SmlIndent { get; set; } = 4;  // Default indent width

    // Convert message to SML string
    public static string ToSml(this SecsMessage msg);

    // Write message to TextWriter
    public static void WriteSmlTo(this SecsMessage msg, TextWriter writer, int indent = 4);
    public static Task WriteSmlToAsync(this SecsMessage msg, TextWriter writer, int indent = 4);

    // Write item to TextWriter
    public static void Write(this TextWriter writer, Item item, int indent = 4);
    public static Task WriteAsync(this TextWriter writer, Item item, int indent = 4);
}
```

## Output Format

### Message
```
Name:'S1F13' W
    <A [5] SECS-II>
    <L [0] >
.
```

- If `Name` is not null: `Name:'SxFy' W`
- If `Name` is null: `'SxFy' W`
- `W` only present when `ReplyExpected == true`
- `.` terminates the message

### Items

Format: `<SmlFormat [count] value>`

| Item Type | Output | Example |
|-----------|--------|---------|
| List | Recursively nested | `<L [2] \n    <A [3] a>\n    <U1 [1] 1>\n>` |
| ASCII | Quoted string | `<A [5] 'hello'>` |
| JIS8 | Quoted string | `<J [5] 'hello'>` |
| Binary | Hex with 0x prefix | `<B [3] 0x01 0x02 0x03>` |
| Numeric | Space-separated | `<U4 [3] 100 200 300>` |
| Boolean | Space-separated | `<Boolean [2] True False>` |
| Empty | No value | `<L [0] >` or `<A [0] >` |

## SecsFormat to SML Name Mapping

```csharp
static string ToSml(this SecsFormat format) => format switch
{
    List    => "L",
    Binary  => "B",
    Boolean => "Boolean",
    ASCII   => "A",
    JIS8    => "J",
    I1 => "I1", I2 => "I2", I4 => "I4", I8 => "I8",
    U1 => "U1", U2 => "U2", U4 => "U4", U8 => "U8",
    F4 => "F4", F8 => "F8",
};
```

## Numeric Value Formatting

Uses `CultureInfo.InvariantCulture` for all numeric output.

- **Integer types**: `value.ToString(CultureInfo.InvariantCulture)`
- **F4**: `value.ToString("G9", CultureInfo.InvariantCulture)` (full precision)
- **F8**: `value.TryFormat(...)` with `CultureInfo.InvariantCulture`
- **Binary**: `0x` + two hex chars per byte (uppercase: `0x0A`, `0xFF`)

## Performance Notes

- Uses `SpanOwner<T>` from `CommunityToolkit.HighPerformance` for F8/F4 formatting
- Pointer-based iteration for array writing (avoids indexer overhead)
- `AggressiveInlining` on hot paths
