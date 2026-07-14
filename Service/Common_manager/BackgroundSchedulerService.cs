using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.Service.Token;

namespace chc_pharma_API.Service.Common_manager
{
    public class BackgroundSchedulerService : BackgroundService
    {

        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<StandardTokenService> _logger;
        public BackgroundSchedulerService(IServiceProvider serviceProvider, ILogger<StandardTokenService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                await remainderPeriodically(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the execution of the background service.");
            }
        }


        private async Task remainderPeriodically(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    //using (var scope = _serviceProvider.CreateScope())
                    //{
                    //var standardService = scope.ServiceProvider.GetRequiredService<IConsultationService>();
                    //await standardService.Consultation_Reminding_Schedular();

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var consultationService = scope.ServiceProvider.GetRequiredService<IConsultationService>();
                        var physiotherapyService = scope.ServiceProvider.GetRequiredService<IPhysiotheraphyService>();

                        await Task.WhenAll(
                            consultationService.Consultation_Reminding_Schedular(),
                            physiotherapyService.Physiotherapy_Reminding_Schedular()
                        );
                    }

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching token");
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }








    }
}
