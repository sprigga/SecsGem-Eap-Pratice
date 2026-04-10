# SecsGem - Message Orchestration

## ISecsGem Interface

```csharp
public interface ISecsGem
{
    ushort DeviceId { get; }
    IAsyncEnumerable<PrimaryMessageWrapper> GetPrimaryMessageAsync(CancellationToken ct = default);
    Task<SecsMessage> SendAsync(SecsMessage message, CancellationToken ct = default);
}
```

## SecsGem Implementation

### Constructor
```csharp
public SecsGem(
    IOptions<SecsGemOptions> secsGemOptions,
    ISecsConnection hsmsConnector,
    ISecsGemLogger logger)
```

Starts a background task that processes all incoming data messages from the connection.

### SendAsync(message)

```csharp
public Task<SecsMessage> SendAsync(SecsMessage message, CancellationToken ct)
    => SendDataMessageAsync(message, MessageIdGenerator.NewId(), ct);
```

#### Send flow:
1. Check connection state is `Selected`
2. If `ReplyExpected`: register in `_replyExpectedMessages[id]` dictionary
3. Encode message (4-byte length + 10-byte header + item data) using `ArrayPoolBufferWriter`
4. Send via `HsmsConnection.SendAsync()`
5. Auto-grow encode buffer if needed
6. If `ReplyExpected`: await reply via `ValueTaskCompletionSource` with T3 timeout
7. On timeout: throw `SecsException`
8. On reply: check for SxF0 or S9Fy → throw `SecsException`; otherwise return message

### GetPrimaryMessageAsync()

Returns an `IAsyncEnumerable<PrimaryMessageWrapper>` that yields each incoming primary message.

### ProcessDataMessageAsync (internal)

Routes incoming data messages:

```
if deviceId mismatch and not S9F1:
    → send S9F1 (Unrecognized Device ID) back

if F is odd (primary message):
    → if S != 9: yield to primary message channel
    → if S == 9: error message (S9Fy), correlate with original request

if F is even (secondary message):
    → look up pending request by message ID
    → if found: complete the awaiter (or set exception for S9Fy)
    → if not found: log warning "unexpected secondary message"
```

### Message Encoding

```csharp
static void EncodeMessage(SecsMessage msg, int id, ushort deviceId, ArrayPoolBufferWriter buffer)
{
    buffer.Advance(4);  // reserve space for total length
    new MessageHeader { DeviceId, ReplyExpected, S, F, MessageType=DataMessage, Id }
        .EncodeTo(buffer);     // 10 bytes
    msg.SecsItem?.EncodeTo(buffer);  // variable
    // Write total length at position 0 (big-endian)
    BinaryPrimitives.WriteInt32BigEndian(span, buffer.WrittenCount - 4);
}
```

### Reply Message Handling

When a secondary message arrives for a pending request:

| Reply | Action |
|-------|--------|
| S==9, F==0 | Exception: unrecognized |
| S==9, F==1 | Exception: unrecognized device ID |
| S==9, F==3 | Exception: unrecognized stream |
| S==9, F==5 | Exception: unrecognized function |
| S==9, F==7 | Exception: illegal data |
| S==9, F==9 | Exception: transaction timeout |
| S==9, F==11 | Exception: access denied |
| S==9, F==13 | Exception: data out of range |
| S==9, other | Exception: unknown S9Fy |
| F==0 | Exception: unrecognized (SxF0) |
| Normal | Return the SecsMessage (success) |

## ISecsGemLogger Interface

```csharp
public interface ISecsGemLogger
{
    void MessageOut(SecsMessage msg, int id);
    void MessageIn(SecsMessage msg, int id);
    void Error(string message);
    void Error(string message, Exception ex);
    void Error(string message, SecsMessage msg, Exception ex);
    void Info(string message);
    void Warning(string message);
    void Debug(string message);
}
```

## IDisposable

```csharp
public void Dispose()
{
    // Cancel background data processing
    _cancellationSourceForDataMessageProcessing.Cancel();
    // Clear pending reply awaiters
    _replyExpectedMessages.Clear();
}
```
