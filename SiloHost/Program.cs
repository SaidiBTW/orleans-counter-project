using Orleans;
using Orleans.Hosting;
using Grains;

using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;


IHostBuilder hostBuilder = Host.CreateDefaultBuilder(args)
.UseOrleans(silo =>
{
  silo.UseLocalhostClustering()
  .ConfigureLogging(logging => logging.AddConsole());
})
.UseConsoleLifetime();

using IHost host = hostBuilder.Build();

await host.RunAsync();

