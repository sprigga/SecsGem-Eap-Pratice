# Item Binary Encode

## Message Encode (SecsGem.EncodeMessage)

```csharp
public static void EncodeMessage(SecsMessage msg, int id, ushort deviceId, ArrayPoolBufferWriter buffer)
{
    buffer.GetSpan(14);                     // reserve space
    buffer.Advance(4);                      // 4 bytes for total length (filled later)
    new MessageHeader { ... }.EncodeTo(buffer);  // 10 bytes header
    msg.SecsItem?.EncodeTo(buffer);         // variable item data
    // Fill total length (big-endian): buffer.WrittenCount - 4
    BinaryPrimitives.WriteInt32BigEndian(lengthBytes, buffer.WrittenCount - 4);
}
```

## MessageHeader Encode/Decode (10 bytes)

```
Offset  Size  Field
0       2     DeviceId (big-endian, upper bit reserved)
2       1     S (upper 7 bits) + ReplyExpected (bit 7)
3       1     F (function number)
4       1     padding (0x00)
5       1     MessageType
6       4     Message ID (big-endian)
```

```csharp
void EncodeTo(IBufferWriter<byte> buffer)
{
    span[0..2] = DeviceId (big-endian, upper bit = 0)
    span[2]    = S | (ReplyExpected ? 0x80 : 0)
    span[3]    = F
    span[4]    = 0
    span[5]    = (byte)MessageType
    span[6..]  = Id (big-endian)
}
```

## Item Header Encode

```csharp
static void EncodeItemHeader(SecsFormat format, int count, IBufferWriter<byte> buffer)
{
    var formatByte = (int)format << 2;

    if (count <= 0xFF):        // 1-byte length
        byte[0] = formatByte | 1
        byte[1] = count
        → 2 bytes total

    if (count <= 0xFFFF):      // 2-byte length
        byte[0] = formatByte | 2
        byte[1] = count >> 8
        byte[2] = count & 0xFF
        → 3 bytes total

    if (count <= 0xFFFFFF:     // 3-byte length
        byte[0] = formatByte | 3
        byte[1] = count >> 16
        byte[2] = (count >> 8) & 0xFF
        byte[3] = count & 0xFF
        → 4 bytes total
}
```

### Empty Item Encode

```csharp
static void EncodeEmptyItem(SecsFormat format, IBufferWriter<byte> buffer)
{
    byte[0] = (format << 2) | 1   // format + 1-byte length indicator
    byte[1] = 0                     // length = 0
    → 2 bytes total
}
```

## Item Encode by Type

### ListItem
```
EncodeItemHeader(List, items.Length, buffer)
foreach item in items:
    item.EncodeTo(buffer)
```

### StringItem
```
EncodeItemHeader(format, byteLength, buffer)
encoder.GetBytes(value, buffer)   // ASCII or JIS8
```

### MemoryItem\<T\>
```
EncodeItemHeader(format, byteLength, buffer)
bytes = MemoryMarshal.AsBytes(value.Span)
CopyTo buffer
ReverseEndiannessHelper.Reverse()   // little-endian → big-endian
```

## Endianness

- All multi-byte numeric values are **big-endian** on the wire (SECS standard)
- secs4net assumes **little-endian** platform (checked in static constructor)
- `ReverseEndiannessHelper.Reverse()` handles byte swapping during encode/decode
- MessageHeader uses `BinaryPrimitives.WriteInt32BigEndian` / `ReadInt32BigEndian`
