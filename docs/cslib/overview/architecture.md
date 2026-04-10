# secs4net Architecture

## Component Diagram

```
                    Application
                        |
                   ISecsGem (SecsGem)
                   /            \
            SendAsync()    GetPrimaryMessageAsync()
                |                  |
           Message Encode     PrimaryMessageChannel
                |                  |
          +-----------+    +------------------+
          | EncodeMessage() | ProcessDataMessage()
          +-----------+    +------------------+
                |                  |
          ArrayPoolBufferWriter   PipeDecoder
                |            (control/data channels)
          HsmsConnection        |
          (ISecsConnection)  MessageHeader + Item
                |              decode
          Socket (TCP)    Item.DecodeFromFullBuffer()
                |                  |
          HSMS Wire Format    Item subclasses
                            (ListItem, MemoryItem,
                             StringItem, MemoryOwnerItem)
```

## Core Classes

### `SecsGem` (implements `ISecsGem`)
- Main entry point for SECS communication
- Orchestrates message sending and receiving
- Manages reply correlation via `_replyExpectedMessages` dictionary
- Routes incoming messages: primary → channel, secondary → awaiter, error → exception

### `HsmsConnection` (implements `ISecsConnection`)
- Manages TCP socket connection (Active mode = client, Passive mode = server)
- Handles HSMS control messages (Select, LinkTest, Separate, Deselect, Reject)
- Manages connection state machine (Connecting → Connected → Selected → Retry)
- Feeds raw bytes into `PipeDecoder` via `System.IO.Pipelines`

### `PipeDecoder`
- Decodes raw HSMS byte stream into `MessageHeader` + `Item` pairs
- Uses a stack-based approach for nested List items
- Separates control messages from data messages into two channels
- Supports chunked decoding when data arrives incrementally

### `Item` (abstract base)
- Represents a SECS-II data item
- Subclasses: `ListItem`, `MemoryItem<T>`, `StringItem`, `MemoryOwnerItem<T>`
- Factory methods: `L()`, `A()`, `J()`, `B()`, `U1()`..`U8()`, `I1()`..`I8()`, `F4()`, `F8()`, `Boolean()`
- Supports encoding to and decoding from binary SECS format

### `SecsMessage`
- Represents a SECS-II message with Stream (S), Function (F), and root Item
- Implements `IDisposable` (disposes root Item)

### `PrimaryMessageWrapper`
- Wraps a received primary message with reply capability
- `TryReplyAsync()` sends secondary message back to device
- Thread-safe: uses semaphore to prevent double reply

## Data Flow

### Sending a message:
1. `SecsGem.SendAsync(message)` → generates message ID
2. `EncodeMessage()` → writes to `ArrayPoolBufferWriter` (4-byte length + 10-byte header + item data)
3. `HsmsConnection.SendAsync()` → sends over TCP socket
4. Waits for reply via `ValueTaskCompletionSource` with T3 timeout

### Receiving a message:
1. Socket receives bytes → `PipeDecoder` producer writes to pipe
2. `PipeDecoder` consumer decodes: reads 4-byte length → 10-byte header → item data
3. Control messages → handled internally (Select, LinkTest, etc.)
4. Data messages → `SecsGem.ProcessDataMessageAsync()`:
   - Primary (odd F) → written to `_primaryMessageChannel`
   - Secondary (even F) → correlated with pending send via message ID
   - Error (S9Fy) → sets exception on pending send

## Memory Management

- `Item` implements `IDisposable` to release pooled arrays
- `MemoryItem<T>` holds `Memory<T>` backed by `new T[]` or `IMemoryOwner<T>`
- `MemoryOwnerItem<T>` wraps `IMemoryOwner<T>` for large data (returns array to pool on Dispose)
- `SecsMessage.Dispose()` cascades to root `Item.Dispose()`
- Large items (>1024 bytes) use pooled `MemoryOwner<T>` from `CommunityToolkit.HighPerformance`
