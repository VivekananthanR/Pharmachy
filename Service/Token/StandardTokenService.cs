using chc_pharma_API.Common;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IStandard_api;
using System.Text;
using System.Text.Json;

namespace chc_pharma_API.Service.Token
{
    public class StandardTokenService : BackgroundService
    {
        private readonly StandardTokenResDTO _tokenService;
        private readonly IHttpClientFactory _httpClientFactory;

        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<StandardTokenService> _logger;


        public StandardTokenService(StandardTokenResDTO tokenService, IHttpClientFactory httpClientFactory, IServiceProvider serviceProvider,
            ILogger<StandardTokenService> logger)
        {
            _tokenService = tokenService;
            _httpClientFactory = httpClientFactory;

            _serviceProvider = serviceProvider;
            _logger = logger;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                // Step 1: Run FetchTokenPeriodically until it completes successfully.
                await FetchTokenPeriodically(stoppingToken);

              
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during the execution of the background service.");
            }
        }

        private async Task FetchTokenPeriodically(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var client = _httpClientFactory.CreateClient();
                    var content = new StringContent("{\"key\":\"value\"}", Encoding.UTF8, "application/json");

                    // Add headers
                    client.DefaultRequestHeaders.Add("SERVICE_METHODNAME", "GetToken");
                    client.DefaultRequestHeaders.Add("Username", "ecom");
                    client.DefaultRequestHeaders.Add("Password", "Chc@ws12");

                    // Send POST request
                    var response = await client.PostAsync(StandardAPI.url + StandardAPI.token, content, stoppingToken);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseBody = await response.Content.ReadAsStringAsync(stoppingToken);
                        var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseBody);

                        if (tokenResponse?.Response?.Result == "SUCCESS" &&
                            !string.IsNullOrEmpty(tokenResponse.Response.Access_Token))
                        {
                            bool tokennull = (_tokenService.Token==null);

                            var token = tokenResponse.Response.Access_Token;
                            _tokenService.UpdateToken(token);

                            if(tokennull)
                            {
                                var t = Task.Run(async delegate
                                {
                                    await Task.Delay(5000);
                                    await ScheduleAddProductsAtMidnight(stoppingToken);
                                });
                            }
                        }
                    }
                    else
                    {
                        var errorResponse = await response.Content.ReadAsStringAsync(stoppingToken);
                        _logger.LogWarning($"Token fetch failed: {errorResponse}");
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error fetching token");
                }

                await Task.Delay(TimeSpan.FromMinutes(25), stoppingToken);
            }
        }

        private async Task ScheduleAddProductsAtMidnight(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var now = DateTime.Now;
                    var nextRun = now.Date.AddDays(1); // Next midnight
                    var delay = nextRun - now;

                    _logger.LogInformation($"Next AddProducts call scheduled for: {nextRun}");
                    

                    using (var scope = _serviceProvider.CreateScope())
                    {
                        var standardService = scope.ServiceProvider.GetRequiredService<IStandardService>();
                        await standardService.AddProducts();
                    }
                    await Task.Delay(delay, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error while calling AddProducts");
                }
            }
        }


        //protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        //{
        //    while (!stoppingToken.IsCancellationRequested)
        //    {
        //        try
        //        {
        //            // Simulate an API call to fetch the token
        //            var client = _httpClientFactory.CreateClient();
        //            // Prepare the request content (if required)
        //            var content = new StringContent("{\"key\":\"value\"}", Encoding.UTF8, "application/json");

        //            // Add headers if necessary
        //            client.DefaultRequestHeaders.Add("SERVICE_METHODNAME", "GetToken");
        //            client.DefaultRequestHeaders.Add("Username", "ecom");
        //            client.DefaultRequestHeaders.Add("Password", "Chc@ws12");
        //            // Send a POST request
        //            var response = await client.PostAsync(StandardAPI.url + StandardAPI.token, content, stoppingToken);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                var responseBody = await response.Content.ReadAsStringAsync(stoppingToken);

        //                // Deserialize the JSON response
        //                var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseBody);

        //                if (tokenResponse?.Response?.Result == "SUCCESS" && !string.IsNullOrEmpty(tokenResponse.Response.Access_Token))
        //                {
        //                    var token = tokenResponse.Response.Access_Token;
        //                    _tokenService.UpdateToken(token); // Update the token
        //                }
        //            }
        //            else
        //            {
        //                // Handle the error response
        //                var errorResponse = await response.Content.ReadAsStringAsync(stoppingToken);
        //            }

        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Error fetching token: {ex.Message}");
        //        }

        //        await Task.Delay(TimeSpan.FromMinutes(25), stoppingToken);
        //    }



        //}

        private class TokenResponse
        {
            public TokenResponseData Response { get; set; }
        }

        public class TokenResponseData
        {
            public string Result { get; set; }
            public string Access_Token { get; set; }
        }
    }
}
