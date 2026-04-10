# secs4net Configuration

## DI Setup

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddSecs4Net<DeviceLogger>(Configuration);
}

class DeviceLogger : ISecsGemLogger { }
```

## SecsGemOptions

Configured via `"secs4net"` section in `appsettings.json`:

```json
{
  "secs4net": {
    "DeviceId": 0,
    "IsActive": true,
    "IpAddress": "127.0.0.1",
    "Port": 5000,
    "T3": 45000,
    "T5": 10000,
    "T6": 5000,
    "T7": 10000,
    "T8": 5000,
    "LinkTestInterval": 60000,
    "SocketReceiveBufferSize": 8192,
    "EncodeBufferInitialSize": 4096
  }
}
```

## Property Reference

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `DeviceId` | `ushort` | 0 | SECS device ID |
| `IsActive` | `bool` | false | Active (client) vs Passive (server) mode |
| `IpAddress` | `string` | "127.0.0.1" | Remote device IP (Active) or bind IP (Passive) |
| `Port` | `int` | 5000 | Remote device port (Active) or bind port (Passive) |
| `T3` | `int` | 45000 | Reply timeout (ms) between primary send and secondary receive |
| `T5` | `int` | 10000 | Connect retry timeout (ms) |
| `T6` | `int` | 5000 | Control message reply timeout (ms) |
| `T7` | `int` | 10000 | Not-selected timeout (ms), from Connected to Selected |
| `T8` | `int` | 5000 | Inter-block timeout (ms), between data chunks during decode |
| `LinkTestInterval` | `int` | 60000 | LinkTest request interval (ms) |
| `SocketReceiveBufferSize` | `int` | 8192 | Socket receive buffer size (bytes) |
| `EncodeBufferInitialSize` | `int` | 4096 | Initial encode buffer size (bytes), auto-grows |

## Connection Modes

### Active Mode (`IsActive: true`)
- secs4net acts as HSMS client
- Connects to remote device at `IpAddress:Port`
- Sends `SelectRequest` after TCP connect
- Retries connection every T5 ms on failure

### Passive Mode (`IsActive: false`)
- secs4net acts as HSMS server
- Listens on `IpAddress:Port`
- Waits for remote device to connect and send `SelectRequest`
- Retries accept every 2000 ms on failure

## Connection State Machine

```
[Start] → Connecting → Connected → Selected
              ↑            │             │
              └── Retry ←──┴─── Retry ←──┘
                         (T5 timeout)  (T7 timeout, socket error,
                                        SeparateRequest received)
```

## Timer Summary

| Timer | Start Condition | Stop Condition | Trigger Action |
|-------|----------------|----------------|----------------|
| T5 | Connection attempt failed | On Connect | Retry connection |
| T6 | Control msg sent | On control reply | Reconnect (timeout) |
| T7 | TCP Connected | On Selected | Reconnect (timeout) |
| T8 | Data chunk received | Next chunk received | Reconnect (timeout) |
| LinkTest | Selected state | Disabled | Send LinkTestRequest |
