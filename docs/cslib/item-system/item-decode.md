# Item Binary Decode

## Decode Entry Points

### `Item.DecodeFromFullBuffer(ref ReadOnlySequence<byte> bytes)`

Main recursive decoder. Parses one complete Item from a byte sequence and advances the cursor.

```
Algorithm:
1. Read 1 byte: format (upper 6 bits) + lengthByteCount (lower 2 bits)
2. Read lengthByteCount bytes: data length (big-endian)
3. If format == List:
   a. If dataLength == 0 → return L() (empty list)
   b. Else: recurse dataLength times, collect into Item[], return L(items)
4. Else:
   a. Read dataLength bytes of raw data
   b. Call DecodeDataItem(format, rawData)
```

### `Item.DecodeFormatAndLengthByteCount(ReadOnlySequence, out SecsFormat, out byte)`

Extracts format code and length byte count from the first byte:
```csharp
format = (SecsFormat)(byte >> 2);          // upper 6 bits
lengthByteCount = byte & 0b00000011;       // lower 2 bits
```

### `Item.DecodeDataLength(ReadOnlySequence)`

Reads 1-3 length bytes (big-endian, reversed from wire order).

### `Item.DecodeDataItem(SecsFormat, ReadOnlySequence)`

Pattern-matches on (format, length) to create the appropriate Item:

| Condition | Action |
|-----------|--------|
| Length == 0 | Return empty singleton (e.g., `A()`, `B()`, `U1()`) |
| String format, length >= 256 | Use `Encoding.GetString()` directly |
| String format, length < 256 | Use pooled `SpanOwner` + `StringPool.Shared.GetOrAdd()` |
| Numeric format, length >= 1024 | Use `DecodeMemoryOwner<T>()` (pooled) |
| Numeric format, length < 1024 | Use `DecodeMemory<T>()` (new array) |

### Memory decode helpers

```csharp
static Memory<T> DecodeMemory<T>(int length, ReadOnlySequence<byte> bytes)
{
    var memory = new T[length / sizeof(T)];
    bytes.CopyTo(memory.AsSpan().AsBytes());
    ReverseEndiannessHelper.Reverse(memory.AsSpan());  // big-endian → little-endian
    return memory;
}

static IMemoryOwner<T> DecodeMemoryOwner<T>(int length, ReadOnlySequence<byte> bytes)
{
    var owner = MemoryOwner<T>.Allocate(length / sizeof(T));  // from pool
    bytes.CopyTo(owner.Span.AsBytes());
    ReverseEndiannessHelper.Reverse(owner.Span);
    return owner;
}
```

## PipeDecoder

`PipeDecoder` reads raw HSMS byte stream from a `PipeReader` and produces decoded messages.

### Message Frame Format

```
[4 bytes: total length][10 bytes: MessageHeader][N bytes: Item data]
```

Total length = 10 + N (or just 10 for header-only control messages).

### Decoding Loop

```
while not cancelled:
    1. Read 4 bytes → total message length
    2. Read 10 bytes → MessageHeader
    3. If totalLength == 10: control message (no item data)
       → route to control channel
    4. If buffer has all remaining bytes:
       → call Item.DecodeFromFullBuffer() directly (fast path)
    5. Else: chunked decode
       a. Read 1 byte → format + lengthByteCount
       b. Read lengthByteCount bytes → item data length
       c. If List with count > 0: push ItemList onto stack, goto (a)
       d. Else: read data, call DecodeDataItem()
       e. When stack item is full: pop, create L(), repeat unwind
       f. When stack empty: message complete
```

### Channels

- **Control channel** (`_controlMessageChannel`): `Channel<MessageHeader>` for HSMS control messages
- **Data channel** (`_dataMessageChannel`): `Channel<(MessageHeader, Item?)>` for SECS data messages

### Optimization Notes

- Uses `System.IO.Pipelines` for efficient byte stream handling
- `PipeReadAsync` fast-path checks `TryRead()` before awaiting
- `ValueTask<ReadOnlySequence<byte>>` used to avoid allocation when data is already available
- `SkipLocalsInit` attribute reduces stack initialization overhead
