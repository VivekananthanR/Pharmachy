using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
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

        private readonly string _textsearchurl = "https://maps.googleapis.com/maps/api/place/textsearch/json";

        private readonly string _placeidurl = "https://maps.googleapis.com/maps/api/place/details/json";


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


        //GetBranchPlaceIds
        public async Task<List<BranchPlaceDTO>> GetBranchPlaceIds()
        {
            var list = new List<BranchPlaceDTO>();

            try
            {
                var url = $"{_textsearchurl}?query=CHC Pharmacy&key={_apiKey}";

                var json = await _httpClient.GetStringAsync(url);

                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("status", out var statusEl) || statusEl.GetString() != "OK")
                {
                    return list;
                }

                if (!doc.RootElement.TryGetProperty("results", out var results))
                    return list;

                foreach (var item in results.EnumerateArray())
                {
                    var name = item.TryGetProperty("name", out var nameEl) ? nameEl.GetString() : string.Empty;

                    var placeId = item.TryGetProperty("place_id", out var placeIdEl) ? placeIdEl.GetString() : string.Empty;
                    var rating = item.TryGetProperty("rating", out var ratingEl) ? ratingEl.GetDouble() : 0;
                    var user_ratings_total = item.TryGetProperty("user_ratings_total", out var user_ratings_totalEl) ? user_ratings_totalEl.GetInt64() : 0;

                    if (!string.IsNullOrWhiteSpace(placeId))
                    {
                        if (rating > 0)
                        {
                            list.Add(new BranchPlaceDTO
                            {
                                BranchName = name,
                                PlaceId = placeId,
                                rating = rating,
                                user_ratings_total = user_ratings_total
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("GetBranchPlaceIds", ex.ToString());
            }

            return list;
        }

        public async Task<ResponseDTO> GetAllBranchReviews(GoogleReviewsReqDTO obj)
        {
            try
            {
                var branches = await GetBranchPlaceIds();

                var allReviews = new List<GoogleReviewDTO>();

                foreach (var branch in branches)
                {
                    var reviewResponse = await GetReviewsByPlaceId(branch.PlaceId);

                    if (reviewResponse.Count == 0)
                        continue;

                    foreach (var review in reviewResponse)
                    {
                        review.BranchName = branch.BranchName;
                        review.PlaceId = branch.PlaceId;
                        allReviews.Add(review);
                    }
                }

                if (!string.IsNullOrWhiteSpace(obj.BranchName))
                {
                    allReviews = allReviews
                        .Where(r => r.BranchName != null &&
                               r.BranchName.Contains(obj.BranchName,
                               StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                IEnumerable<GoogleReviewDTO> ordered = obj.SortColumn switch
                {
                    "Rating" => obj.OrderBy?.ToLower() == "desc"
                        ? allReviews.OrderByDescending(r => r.Rating)
                        : allReviews.OrderBy(r => r.Rating),

                    "ReviewTime" => obj.OrderBy?.ToLower() == "desc"
                        ? allReviews.OrderByDescending(r => r.ReviewTime)
                        : allReviews.OrderBy(r => r.ReviewTime),

                    _ => allReviews.OrderByDescending(r => r.ReviewTime)
                };

                var pagedData = ordered
                    .Skip((obj.PageNumber - 1) * obj.PageSize)
                    .Take(obj.PageSize)
                    .ToList();


                var totalUsers = branches.Sum(x => x.user_ratings_total ?? 0);

                var weightedRating = totalUsers == 0
                    ? 0
                    : branches.Sum(x =>
                        (x.rating ?? 0) *
                        (x.user_ratings_total ?? 0)
                      ) / totalUsers;


                return new ResponseDTO(new
                {
                    totalreviewCount = totalUsers,   
                    average_ratings = Math.Round(weightedRating, 1),
                    items = pagedData
                });
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("ALL_BRANCH_REVIEWS", ex.ToString());
                return new ResponseDTO(false, ResponseMessage.Please_Try_Again);
            }
        }



        private async Task<List<GoogleReviewDTO>> GetReviewsByPlaceId(string placeId)
        {
            var url = $"{_placeidurl}?place_id={placeId}&fields=name,rating,reviews&key={_apiKey}";

            var json = await _httpClient.GetStringAsync(url);

            using var doc = JsonDocument.Parse(json);

            if (doc.RootElement.GetProperty("status").GetString() != "OK")
                return new List<GoogleReviewDTO>();

            var result = doc.RootElement.GetProperty("result");

            var reviews = new List<GoogleReviewDTO>();

            if (result.TryGetProperty("reviews", out var reviewEl))
            {
                foreach (var r in reviewEl.EnumerateArray())
                {

                    var unixTime = r.GetProperty("time").GetInt64();

                    var reviewDate = DateTimeOffset.FromUnixTimeSeconds(unixTime);

                    reviews.Add(new GoogleReviewDTO
                    {
                        AuthorName = r.GetProperty("author_name").GetString(),
                        ProfilePhotoUrl = r.TryGetProperty("profile_photo_url", out var photo) ? photo.GetString() : null,
                        Rating = r.GetProperty("rating").GetDouble(),
                        Text = r.GetProperty("text").GetString(),
                        Month = reviewDate.Month,
                        ReviewTime = reviewDate
                    });

                }
            }

            return reviews;
        }

        public class BranchPlaceDTO
        {
            public string BranchName { get; set; }
            public string PlaceId { get; set; }
            public double? rating { get; set; }
            public long? user_ratings_total { get; set; }
        }

        internal class GoogleReviewDTO
        {
            public string AuthorName { get; set; }
            public string ProfilePhotoUrl { get; set; }
            public double Rating { get; set; }
            public string Text { get; set; }
            public int Month { get; set; }
            public DateTimeOffset ReviewTime { get; set; }

            public string BranchName { get; set; }
            public string PlaceId { get; set; }
        }

    }
};
