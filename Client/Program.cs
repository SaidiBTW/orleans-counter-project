using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using GrainsInterfaces;


IHostBuilder builder = Host.CreateDefaultBuilder(args)
.UseOrleansClient(client =>
{
  client.UseLocalhostClustering();

})
.ConfigureLogging(logging => logging.AddConsole())
.UseConsoleLifetime();

using IHost host = builder.Build();

await host.StartAsync();

IClusterClient client = host.Services.GetRequiredService<IClusterClient>();

ICounterGrain grain = client.GetGrain<ICounterGrain>("user 1");

for (int i = 0; i < 10; i++)
{
  int count = await grain.Increment();
  Console.WriteLine($"Count: {count}");
}

Console.WriteLine("Press Enter to terminate...");
Console.ReadLine();
await host.StopAsync();

