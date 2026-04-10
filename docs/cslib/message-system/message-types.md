# MessageType Enum (HSMS Control Messages)

## Definition

```csharp
public enum MessageType : byte
{
    DataMessage       = 0b_0000_0000,  // 0x00
    SelectRequest     = 0b_0000_0001,  // 0x01
    SelectResponse    = 0b_0000_0010,  // 0x02
    Deselect_req      = 0b_0000_0011,  // 0x03
    Deselect_rsp      = 0b_0000_0100,  // 0x04
    LinkTestRequest   = 0b_0000_0101,  // 0x05
    LinkTestResponse  = 0b_0000_0110,  // 0x06
    Reject_req        = 0b_0000_0111,  // 0x07
    SeparateRequest   = 0b_0000_1001,  // 0x09
}
```

## Control Message Processing (in HsmsConnection)

| Message | Direction | Processing |
|---------|-----------|------------|
| **SelectRequest** | Incoming | Reply with `SelectResponse` (F=0); transition to `Selected` |
| **SelectResponse** | Incoming (reply) | Check F value: 0=success, 1=already active, 2=not ready, 3=exhaust |
| **LinkTestRequest** | Incoming | Reply with `LinkTestResponse` (same ID) |
| **LinkTestResponse** | Incoming (reply) | Complete pending awaiter |
| **SeparateRequest** | Incoming | Transition to `Retry` (disconnect + reconnect) |
| **Deselect_req** | - | Not handled (rejected) |
| **Reject_req** | - | Not handled |

### Control Message Encoding

Control messages are always 14 bytes (4-byte length + 10-byte header, no item data):

```csharp
static ReadOnlyMemory<byte> EncodeControlMessage(MessageType msgType, int id)
{
    // length = 10 (header only)
    // DeviceId = 0xFFFF (standard for control messages)
    new MessageHeader
    {
        DeviceId = 0xFFFF,
        MessageType = msgType,
        Id = id
    }.EncodeTo(buffer);
}
```

### Odd/Even Rule

- **Odd message type** → expects a reply (SelectRequest, LinkTestRequest, etc.)
- **Even message type** → is a reply (SelectResponse, LinkTestResponse, etc.)
- `SeparateRequest` (0x09, odd) is an exception: no reply expected

## MessageHeader Decoding

```csharp
static void Decode(ReadOnlySpan<byte> span, out MessageHeader header)
{
    header.DeviceId      = (ushort)(ReadUInt16BigEndian(span) & 0x7FFF);
    header.ReplyExpected = (span[2] & 0x80) != 0;
    header.S             = span[2] & 0x7F;
    header.F             = span[3];
    header.MessageType   = (MessageType)span[5];
    header.Id            = ReadInt32BigEndian(span[6..]);
}
```
