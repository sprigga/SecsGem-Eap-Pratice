# SecsMessage & Related Types

## SecsMessage

```csharp
public sealed class SecsMessage : IDisposable
{
    public byte S { get; }              // Stream number (must be < 127)
    public byte F { get; }              // Function number
    public bool ReplyExpected { get; internal set; }
    public string? Name { get; set; }
    public Item? SecsItem { get; set; } // Root data item

    public SecsMessage(byte s, byte f, bool replyExpected = true);

    public void Dispose() => SecsItem?.Dispose();

    public override string ToString() => $"'S{S}F{F}' {(ReplyExpected ? "W" : "")} {Name ?? ""}";
}
```

### Construction

```csharp
// Request message (odd F, expects reply)
var s1f13 = new SecsMessage(1, 13)
{
    Name = "EstablishCommunicationsRequest",
    SecsItem = L(U2(1), A("SECS4NET"))
};

// Reply message (even F, no reply expected)
var s1f14 = new SecsMessage(1, 14, replyExpected: false)
{
    Name = "EstablishCommunicationsAck",
    SecsItem = L(U2(0))
};

// Event notification (no reply expected)
var s6f11 = new SecsMessage(6, 11, replyExpected: false)
{
    Name = "EventReport",
    SecsItem = L(...)
};
```

### Naming Convention

- `W` suffix in SML/ToString means "Wait for reply" (ReplyExpected = true)
- Odd F = primary/request message
- Even F = secondary/reply message

## PrimaryMessageWrapper

Wraps a received primary message and provides reply capability.

```csharp
public sealed class PrimaryMessageWrapper
{
    public SecsMessage PrimaryMessage { get; }
    public int Id { get; }
    public SecsMessage? SecondaryMessage { get; private set; }

    // Reply with custom message
    public Task<bool> TryReplyAsync(SecsMessage? replyMessage, CancellationToken ct = default);

    // Reply with S9F7 (Unknown Message) if null
    // Returns false if already replied
}
```

### Usage

```csharp
await foreach (var e in secsGem.GetPrimaryMessageAsync(ct))
{
    using var primaryMsg = e.PrimaryMessage;

    // Option 1: Reply with custom message
    using var reply = new SecsMessage(primaryMsg.S, (byte)(primaryMsg.F + 1))
    {
        SecsItem = BuildReplyData(primaryMsg),
    };
    var success = await e.TryReplyAsync(reply, ct);

    // Option 2: Reply with S9F7 (unknown/unhandled)
    await e.TryReplyAsync(null, ct);  // sends S9F7 with original header bytes
}
```

### Thread Safety
- Uses `SemaphoreSlim` to ensure only one reply per message
- Second `TryReplyAsync()` call returns `false`
- Uses `WeakReference<SecsGem>` to avoid preventing GC of the connection

## SecsException

```csharp
public sealed class SecsException : Exception
{
    public SecsMessage? Message { get; }
    // Thrown on: T3 timeout, SxF0 reply, S9Fy error reply
}
```

### When SecsException is thrown

From `SecsGem.SendAsync()`:
- **T3 timeout**: No reply received within T3 ms
- **SxF0**: Device replied with "Unrecognized Device ID or Illegal Stream"
- **S9F1**: Unrecognized Device ID
- **S9F3**: Unrecognized Stream Type
- **S9F5**: Unrecognized Function Type
- **S9F7**: Illegal Data (data parse error)
- **S9F9**: Transaction Timer Timeout
- **S9F11**: Access Denied
- **S9F13**: Data Out of Range

From `PrimaryMessageWrapper.TryReplyAsync()`:
- "The message does not need to reply" (if ReplyExpected is false)
- "Hsms connector loss" (if SecsGem was GC'd)
