# Sample: DeviceWorkerService

A complete sample demonstrating secs4net as an HSMS passive-mode device.

## Files

- `Program.cs` - Entry point
- `ServiceProvider.cs` - DI configuration
- `DeviceWorker.cs` - Message handling logic
- `DeviceLogger.cs` - ISecsGemLogger implementation

## Program.cs

```csharp
var builder = Host.CreateDefaultBuilder(args);
builder.ConfigureServices(ConfigureServices);
using var host = builder.Build();
await host.RunAsync();
```

## ServiceProvider.cs

```csharp
public void ConfigureServices(IServiceCollection services)
{
    services.AddSecs4Net<DeviceLogger>(Configuration);
    services.AddHostedService<DeviceWorker>();
}

class DeviceLogger : ISecsGemLogger
{
    private readonly ILogger _logger;
    public DeviceLogger(ILogger<DeviceLogger> logger) => _logger = logger;

    public void MessageOut(SecsMessage msg, int id)
        => _logger.LogInformation("TX[{0:X8}] {1}", id, msg);

    public void MessageIn(SecsMessage msg, int id)
        => _logger.LogInformation("RX[{0:X8}] {1}", id, msg);

    public void Error(string message) => _logger.LogError(message);
    public void Error(string message, Exception ex) => _logger.LogError(ex, message);
    public void Error(string message, SecsMessage msg, Exception ex) => _logger.LogError(ex, message);
    public void Info(string message) => _logger.LogInformation(message);
    public void Warning(string message) => _logger.LogWarning(message);
    public void Debug(string message) => _logger.LogDebug(message);
}
```

## DeviceWorker.cs

```csharp
internal sealed class DeviceWorker : BackgroundService
{
    private readonly ISecsConnection _hsmsConnection;
    private readonly ISecsGem _secsGem;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        // Subscribe to connection state changes
        _hsmsConnection.ConnectionChanged += (sender, state) =>
        {
            switch (state)
            {
                case ConnectionState.Retry:
                    _logger.LogError("Connection loss, try to reconnect.");
                    break;
                case ConnectionState.Connecting:
                case ConnectionState.Connected:
                    _logger.LogWarning(state.ToString());
                    break;
                default:
                    _logger.LogInformation($"Connection state = {state}");
                    break;
            }
        };

        // Start connection (passive mode: listen for incoming connection)
        _hsmsConnection.Start(stoppingToken);

        // Process primary messages
        await foreach (var e in _secsGem.GetPrimaryMessageAsync(stoppingToken))
        {
            using var primaryMessage = e.PrimaryMessage;
            try
            {
                // Echo reply: same stream, F+1, same SecsItem
                using var secondaryMessage = new SecsMessage(
                    primaryMessage.S,
                    (byte)(primaryMessage.F + 1))
                {
                    SecsItem = primaryMessage.SecsItem,
                };
                await e.TryReplyAsync(secondaryMessage, stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception processing primary message");
            }
        }
    }
}
```

## Key Patterns

1. **Connection lifecycle**: Start → ConnectionChanged events → Selected state
2. **Message loop**: `await foreach` over `GetPrimaryMessageAsync()`
3. **Reply pattern**: `new SecsMessage(S, F+1)` with `TryReplyAsync()`
4. **Using/dispose**: Both primary and secondary messages are `using`-wrapped
5. **Error handling**: Individual message errors don't break the message loop
