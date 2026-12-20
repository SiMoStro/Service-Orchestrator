using ServiceOrchestrator;

namespace ServiceManager
{
    public class Worker(ILogger<Worker> logger) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                //if (logger.IsEnabled(LogLevel.Information))
                //{
                    //logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                //}
                await Task.Delay(1000, stoppingToken);
            }
        }

        public override Task StartAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Service starting");
            ServiceOrchestrator.Orchestrator.Instance.Initialize();
            return base.StartAsync(cancellationToken);
        }

        public override Task StopAsync(CancellationToken cancellationToken)
        {
            logger.LogInformation("Service stopping");
            ServiceOrchestrator.Orchestrator.Instance.Shutdown();
            return base.StopAsync(cancellationToken);
        }
    }
}
