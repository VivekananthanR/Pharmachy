using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.VisualBasic;
using System.Collections.Concurrent;
using System.Runtime.Intrinsics.Arm;
using System.Text.Json;

namespace chc_pharma_API.Service.Common_manager
{
    public class GeocodingService : IGeocodingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private readonly string _geocodingUrl = "https://maps.googleapis.com/maps/api/geocode/json";
        private readonly string _placeDetailsUrl = "https://maps.googleapis.com/maps/api/place/details/json";

        public GeocodingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleMaps:ApiKey"]; // Load API Key from appsettings.json
        }


        //public async Task<ResponseDTO> GetLatLngFromAddress(string address)
        //{
        //    string ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {

        //        var data = await GetLatLngFromAddressAsync(address);
        //        return new ResponseDTO(data);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(address, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}

        //public async Task<(double? lat, double? lng, string error)> GetLatLngFromAddressAsync(string address)
        //{
        //    var url = $"{_geocodingUrl}?address={Uri.EscapeDataString(address)}&key={_apiKey}";

        //    var response = await _httpClient.GetAsync(url);
        //    if (!response.IsSuccessStatusCode)
        //    {
        //        return (null, null, "Failed to connect to the geocoding API");
        //    }

        //    var json = await response.Content.ReadAsStringAsync();
        //    using var doc = JsonDocument.Parse(json);

        //    if (doc.RootElement.GetProperty("status").GetString() == "OK")
        //    {
        //        var location = doc.RootElement
        //            .GetProperty("results")[0]
        //            .GetProperty("geometry")
        //            .GetProperty("location");

        //        double lat = location.GetProperty("lat").GetDouble();
        //        double lng = location.GetProperty("lng").GetDouble();

        //        return (lat, lng, string.Empty);
        //    }
        //    else
        //    {
        //        return (null, null, "Unable to geocode address");
        //    }
        //}

        public async Task<ResponseDTO> GetLatLngFromAddress(string address)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(address))
                    return new ResponseDTO(false, "Address is required");

                var (lat, lng, error) = await GetLatLngFromAddressAsync(address);

                if (!string.IsNullOrEmpty(error))
                    return new ResponseDTO(false, error);

                return new ResponseDTO(new
                {
                    Latitude = lat,
                    Longitude = lng
                });
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(address, ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }

        public async Task<(double? lat, double? lng, string error)> GetLatLngFromAddressAsync(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                return (null, null, "Address is required");

            var url = $"{_geocodingUrl}?address={Uri.EscapeDataString(address)}&key={_apiKey}";

            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
                return (null, null, "Failed to connect to Google Maps");

            var json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var status = doc.RootElement.GetProperty("status").GetString();

            if (status != "OK")
            {
                string error = status switch
                {
                    "ZERO_RESULTS" => "No location found for this address",
                    "OVER_QUERY_LIMIT" => "Google API quota exceeded",
                    "REQUEST_DENIED" => "Invalid or restricted API key",
                    "INVALID_REQUEST" => "Invalid address input",
                    _ => "Geocoding failed"
                };

                return (null, null, error);
            }

            var results = doc.RootElement.GetProperty("results");
            if (results.GetArrayLength() == 0)
                return (null, null, "No results found");

            var location = results[0]
                .GetProperty("geometry")
                .GetProperty("location");

            return (
                location.GetProperty("lat").GetDouble(),
                location.GetProperty("lng").GetDouble(),
                string.Empty
            );
        }

        public async Task<ResponseDTO> GetReviewsByPlaceId(string placeId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(placeId))
                    return new ResponseDTO(false, "PlaceId is required");
               
                var url = $"{_placeDetailsUrl}?place_id={placeId}&fields=reviews,name,rating&key={_apiKey}";

                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return new ResponseDTO(false, "Failed to connect to Google Places API");

                var json = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(json);

                var status = doc.RootElement.GetProperty("status").GetString();
                if (status != "OK")
                    return new ResponseDTO(false, status);

                var result = doc.RootElement.GetProperty("result");

                var responseDto = new GooglePlaceReviewResponseDTO
                {
                    PlaceName = result.GetProperty("name").GetString(),
                    OverallRating = result.TryGetProperty("rating", out var rating)
                                        ? rating.GetDouble()
                                        : null,
                    Reviews = new List<GoogleReviewDTO>()
                };

                if (result.TryGetProperty("reviews", out var reviewsElement))
                {

                    foreach (var review in reviewsElement.EnumerateArray())
                    {
                        var unixTime = review.GetProperty("time").GetInt64();
                        var reviewDate = DateTimeOffset.FromUnixTimeSeconds(unixTime);
                        var reviewDto = new GoogleReviewDTO
                        {
                            AuthorName = review.GetProperty("author_name").GetString(),
                            ProfilePhotoUrl = review.GetProperty("profile_photo_url").GetString(),
                            Rating = review.GetProperty("rating").GetDouble(),
                            Text = review.GetProperty("text").GetString(),
                            ReviewTime = reviewDate,
                            Month = reviewDate.Month   
                        };
                        responseDto.Reviews.Add(reviewDto);
                    }
                }

                return new ResponseDTO(responseDto);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(placeId, ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }

        public async Task<ResponseDTO> GetAllBranchReviews(List<(string Name, string PlaceId)> branches)
                {
            try
            {
                var allReviews = new ConcurrentBag<BranchReviewResponseDTO>();

                var tasks = branches.Select(async branch =>
                {
                    var res = await GetReviewsByPlaceId(branch.PlaceId);

                    if (!res.Status ||
                        res.Data is not GooglePlaceReviewResponseDTO data ||
                        data.Reviews == null)
                        return;

                    foreach (var review in data.Reviews)
                    {
                        allReviews.Add(new BranchReviewResponseDTO
                        {
                            AuthorName = review.AuthorName,
                            ProfilePhotoUrl = review.ProfilePhotoUrl,
                            Rating = review.Rating,
                            Text = review.Text,
                            Month = review.Month,
                            ReviewTime = review.ReviewTime,
                            Name = branch.Name
                        });
                    }
                });

                await Task.WhenAll(tasks);

                return new ResponseDTO(new
                {
                    TotalReviewCount = allReviews.Count,
                    Reviews = allReviews.OrderByDescending(x => x.ReviewTime) 
                });
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("ALL_BRANCH_REVIEWS", ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }      

    }

    internal class GoogleReviewDTO
    {
        public string AuthorName { get; set; }
        public string ProfilePhotoUrl { get; set; }
        public double Rating { get; set; }
        public string Text { get; set; }
        public int Month { get; set; }  
        public DateTimeOffset ReviewTime { get; set; }
    }

    internal class GooglePlaceReviewResponseDTO
    {
        public string PlaceName { get; set; }
        public double? OverallRating { get; set; }
        public List<GoogleReviewDTO> Reviews { get; set; }
    }

    internal class BranchReviewResponseDTO : GoogleReviewDTO
    {
        public string Name   { get; set; }
       
    }
}
