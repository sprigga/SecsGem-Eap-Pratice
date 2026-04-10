using DeviceWorkerService;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Host.CreateDefaultBuilder(args)
 .ConfigureServices((hostContext, services) =>
 {
 services.AddSecs4Net(hostContext.Configuration);
 services.AddHostedService();
 }).Build().Run();