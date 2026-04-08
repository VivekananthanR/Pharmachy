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
        private readonly string _searchQuery;

        private readonly string _geocodingUrl = "https://maps.googleapis.com/maps/api/geocode/json";

        private readonly string _textsearchurl = "https://maps.googleapis.com/maps/api/place/textsearch/json";

        private readonly string _placeidurl = "https://maps.googleapis.com/maps/api/place/details/json";


        public GeocodingService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleMaps:ApiKey"];
            _searchQuery = configuration["GoogleMaps:SearchQuery"] ?? "CHC Pharmacy"; 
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
                string? nextPageToken = null;

                do
                {
                    var url = nextPageToken != null
                        ? $"{_textsearchurl}?pagetoken={nextPageToken}&key={_apiKey}"
                        : $"{_textsearchurl}?query={Uri.EscapeDataString(_searchQuery)}&key={_apiKey}";

                    var json = await _httpClient.GetStringAsync(url);
                    using var doc = JsonDocument.Parse(json);

                    if (!doc.RootElement.TryGetProperty("status", out var statusEl) || statusEl.GetString() != "OK")
                        break;

                    if (!doc.RootElement.TryGetProperty("results", out var results))
                        break;

                    foreach (var item in results.EnumerateArray())
                    {
                        var name = item.TryGetProperty("name", out var nameEl) ? nameEl.GetString() : string.Empty;
                        var placeId = item.TryGetProperty("place_id", out var placeIdEl) ? placeIdEl.GetString() : string.Empty;

                        if (string.IsNullOrWhiteSpace(placeId)) continue;
   
                        list.Add(new BranchPlaceDTO
                        {
                            BranchName = name, 
                            PlaceId = placeId,
                            rating = null,
                            user_ratings_total = null
                        });
                    }

                    nextPageToken = doc.RootElement.TryGetProperty("next_page_token", out var token)
                        ? token.GetString()
                        : null;

                    if (nextPageToken != null)
                        await Task.Delay(2000);

                } while (nextPageToken != null);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("GetBranchPlaceIds", ex.ToString());
            }

            return list
                .Where(x => !string.IsNullOrWhiteSpace(x.PlaceId))
                .GroupBy(x => x.PlaceId)
                .Select(g => g.First())
                .ToList();
        }
        public async Task<ResponseDTO> GetAllBranchReviews(GoogleReviewsReqDTO obj)
        {
            try
            {
                var branches = await GetBranchPlaceIds();

                branches = branches
                    .Where(b => !string.IsNullOrWhiteSpace(b.PlaceId))
                    .DistinctBy(b => b.PlaceId)
                    .ToList();

                var allReviews = new List<GoogleReviewDTO>();

                foreach (var branch in branches)
                {

                    var (reviews, placeRating, placeTotal) = await GetReviewsByPlaceId(branch.PlaceId);

                    branch.rating = placeRating;
                    branch.user_ratings_total = placeTotal;

                    if (reviews == null || reviews.Count == 0)
                        continue;

                    foreach (var review in reviews)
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
                                    r.BranchName.Contains(obj.BranchName, StringComparison.OrdinalIgnoreCase))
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

                var pagedData = ordered .Skip((obj.PageNumber - 1) * obj.PageSize).Take(obj.PageSize).ToList();

                var validBranches = branches .Where(x => x.rating != null && x.user_ratings_total != null && x.user_ratings_total > 0).ToList();

                var totalUsers = validBranches.Sum(x => x.user_ratings_total!.Value);

                var weightedRating = totalUsers == 0
                    ? 0
                    : validBranches.Sum(x => x.rating!.Value * x.user_ratings_total!.Value) / totalUsers;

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


        private async Task<(List<GoogleReviewDTO> Reviews, double PlaceRating, long PlaceTotal)> GetReviewsByPlaceId(string placeId)
        {
            if (string.IsNullOrWhiteSpace(placeId))
                return (new List<GoogleReviewDTO>(), 0, 0);

            var url = $"{_placeidurl}?place_id={placeId}&fields=name,rating,reviews,user_ratings_total&key={_apiKey}";

            var json = await _httpClient.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("status", out var status) ||
                status.GetString() != "OK")
                return (new List<GoogleReviewDTO>(), 0, 0);

            var result = doc.RootElement.GetProperty("result");

            var placeRating = result.TryGetProperty("rating", out var ratingEl)
                ? ratingEl.GetDouble() : 0;

            var placeTotal = result.TryGetProperty("user_ratings_total", out var totalEl)
                ? totalEl.GetInt64() : 0;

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

            return (reviews, placeRating, placeTotal); 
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
