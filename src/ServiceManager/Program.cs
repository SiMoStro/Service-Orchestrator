using Microsoft.Extensions.Hosting.WindowsServices;

namespace ServiceManager
{
    public class Program
    {
        public static void Main(string[] args)
        {
            HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

            builder.Services.AddWindowsService(options =>
            {
                options.ServiceName = "Service Manager";
            });

            builder.Logging.AddEventLog(options =>
            {
                options.SourceName = "Service Manager";
            });

            builder.Services.AddHostedService<Worker>();

            IHost host = builder.Build();
            host.Run();
        }
    }
}
