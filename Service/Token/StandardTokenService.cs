using chc_pharma_API.Common;
using chc_pharma_API.DTO.ResDTO.Token;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Text.Json;

namespace chc_pharma_API.Service.Token
{
    public class StandardTokenService : BackgroundService
    {
        private readonly StandardTokenResDTO _tokenService;
        private readonly IHttpClientFactory _httpClientFactory;

        public StandardTokenService(StandardTokenResDTO tokenService, IHttpClientFactory httpClientFactory)
        {
            _tokenService = tokenService;
            _httpClientFactory = httpClientFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Simulate an API call to fetch the token
                    var client = _httpClientFactory.CreateClient();
                    // Prepare the request content (if required)
                    var content = new StringContent("{\"key\":\"value\"}", Encoding.UTF8, "application/json");

                    // Add headers if necessary
                    client.DefaultRequestHeaders.Add("SERVICE_METHODNAME", "GetToken");
                    client.DefaultRequestHeaders.Add("Username", "ecom");
                    client.DefaultRequestHeaders.Add("Password", "Chc@ws12");
                    // Send a POST request
                    var response = await client.PostAsync(StandardAPI.url + StandardAPI.token, content, stoppingToken);

                    if (response.IsSuccessStatusCode)
                    {
                        var responseBody = await response.Content.ReadAsStringAsync(stoppingToken);

                        // Deserialize the JSON response
                        var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseBody);

                        if (tokenResponse?.Response?.Result == "SUCCESS" && !string.IsNullOrEmpty(tokenResponse.Response.Access_Token))
                        {
                            var token = tokenResponse.Response.Access_Token;
                            _tokenService.UpdateToken(token); // Update the token
                        }
                    }
                    else
                    {
                        // Handle the error response
                        var errorResponse = await response.Content.ReadAsStringAsync(stoppingToken);
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error fetching token: {ex.Message}");
                }

                await Task.Delay(TimeSpan.FromMinutes(25), stoppingToken);
            }
        }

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
