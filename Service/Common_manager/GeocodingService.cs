using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;

namespace chc_pharma_API.Service.Common_manager
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _geocodingUrl = "https://maps.googleapis.com/maps/api/geocode/json";

        public GeocodingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleMaps:ApiKey"]; // Load API Key from appsettings.json
        }


        public async Task<ResponseDTO> GetLatLngFromAddress(string address)
        {
            string ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
               
                var data = await GetLatLngFromAddressAsync(address);
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(address, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<(double? lat, double? lng, string error)> GetLatLngFromAddressAsync(string address)
        {
            var url = $"{_geocodingUrl}?address={Uri.EscapeDataString(address)}&key={_apiKey}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return (null, null, "Failed to connect to the geocoding API");
            }

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.GetProperty("status").GetString() == "OK")
            {
                var location = doc.RootElement
                    .GetProperty("results")[0]
                    .GetProperty("geometry")
                    .GetProperty("location");

                double lat = location.GetProperty("lat").GetDouble();
                double lng = location.GetProperty("lng").GetDouble();

                return (lat, lng, string.Empty);
            }
            else
            {
                return (null, null, "Unable to geocode address");
            }
        }


    }
}
