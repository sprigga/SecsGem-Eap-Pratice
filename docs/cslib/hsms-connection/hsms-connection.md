# HsmsConnection - HSMS TCP Communication

## Overview

`HsmsConnection` implements `ISecsConnection` and manages the low-level TCP socket communication, HSMS control message protocol, and connection lifecycle.

## ISecsConnection Interface

```csharp
public interface ISecsConnection
{
    event EventHandler<ConnectionState> ConnectionChanged;
    ConnectionState State { get; }
    void Start(CancellationToken cancellation);
    void Reconnect();
    Task SendAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellation);
    IAsyncEnumerable<(MessageHeader header, Item? rootItem)> GetDataMessages(CancellationToken ct);
}
```

## ConnectionState Enum

```
Connecting → Connected → Selected
     ↑           │           │
     └── Retry ←─┴─── Retry ←┘
```

## Constructor

```csharp
public HsmsConnection(IOptions<SecsGemOptions> options, ISecsGemLogger logger)
```

Initializes:
- `PipeDecoder` with `System.IO.Pipelines`
- Connection state change handler
- Timer for T7 (not-selected timeout)
- Timer for T8 (inter-block timeout)
- Timer for LinkTest
- Background task for control message processing

## Connection Modes

### Active Mode (`IsActive: true`)
```
HsmsConnection → TCP Connect → Remote:IpAddress:Port
              → Send SelectRequest
              → Wait for SelectResponse
```

Connection loop:
```csharp
do {
    CommunicationStateChanging(ConnectionState.Connecting);
    socket = new Socket(...);
    await socket.ConnectAsync(IpAddress, Port, cancellation);
    CommunicationStateChanging(ConnectionState.Connected);
} while (!connected);
await SendControlMessage(SelectRequest, id);
```

### Passive Mode (`IsActive: false`)
```
HsmsConnection → TCP Listen → IpAddress:Port
              → Wait for Accept
              → Receive SelectRequest → Send SelectResponse
```

## Control Message Processing

Background task processes control messages from `PipeDecoder`:

| Incoming Message | Action |
|-----------------|--------|
| SelectRequest | Reply SelectResponse (F=0), transition to Selected |
| SelectResponse | Check F: 0→Selected, 1→error, 2→error, 3→error |
| LinkTestRequest | Reply LinkTestResponse (same ID) |
| LinkTestResponse | Complete pending awaiter |
| SeparateRequest | Transition to Retry |

### SelectResponse F Values

| F | Meaning | Action |
|---|---------|--------|
| 0 | SUCCESS | Transition to Selected |
| 1 | ALREADY ACTIVE | Log error |
| 2 | NOT READY | Log error |
| 3 | EXHAUST | Log error |

## Timers

### T7 Timer (Not-Selected Timeout)
- **Start**: When TCP Connected
- **Stop**: When Selected
- **Fire**: Log error, transition to Retry

### T8 Timer (Inter-Block Timeout)
- **Start**: When a data chunk is received (conceptual; implemented via PipeDecoder)
- **Stop**: When next chunk or complete message received
- **Fire**: Log error, transition to Retry

### LinkTest Timer
- **Interval**: `LinkTestInterval` (default 60s)
- **Condition**: Only sends when State == Selected
- **Action**: Send LinkTestRequest, wait for LinkTestResponse (T6 timeout)

## Data Flow

### Sending
```
SendAsync(buffer) → _sendLock.WaitAsync()
                 → socket.SendAsync(buffer, partial sends loop)
                 → _sendLock.Release()
```

### Receiving
```
socket.ReceiveAsync() → PipeDecoder.Input (PipeWriter)
                     → PipeDecoder decodes → control/data channels
```

Two concurrent tasks:
1. **Producer**: Reads from socket → writes to `PipeDecoder.Input`
2. **Consumer**: Runs `PipeDecoder.StartAsync()` → writes decoded messages to channels

## Send Control Message

```csharp
async Task SendControlMessage(MessageType msgType, int id, CancellationToken ct)
{
    // If request (odd): register awaiter for T6 timeout
    // Encode: 4-byte length (0,0,0,10) + 10-byte header (DeviceId=0xFFFF)
    // Send via SendAsync()
    // If request: await reply with T6 timeout
    // On T6 timeout: log error, reconnect
    // Finally: remove from pending dictionary
}
```

## Disposal

```csharp
async ValueTask DisposeAsync()
{
    // If Selected: send SeparateRequest
    Disconnect();   // stop timers, stop pipe decoder, close socket
    // Cancel and dispose control message processing
    // Dispose timers
}
```
