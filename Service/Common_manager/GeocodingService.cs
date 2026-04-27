using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.Extensions.Caching.Memory;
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
        private readonly IMemoryCache _cache;

        private readonly string _geocodingUrl = "https://maps.googleapis.com/maps/api/geocode/json";

        private readonly string _textsearchurl = "https://maps.googleapis.com/maps/api/place/textsearch/json";

        private readonly string _placeidurl = "https://maps.googleapis.com/maps/api/place/details/json";

        private static readonly SemaphoreSlim _cacheLock = new SemaphoreSlim(1, 1);


        public GeocodingService(HttpClient httpClient, IConfiguration configuration, IMemoryCache cache)
        {
            _httpClient = httpClient;
            _apiKey = configuration["GoogleMaps:ApiKey"];
            _searchQuery = configuration["GoogleMaps:SearchQuery"] ?? "CHC Pharmacy";
            _cache = cache; 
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




        //public async Task<ResponseDTO> GetAllBranchReviews(GoogleReviewsReqDTO obj)
        //{
        //    try
        //    {
        //        var allBranches = await GetBranchList(obj);

        //        if (allBranches == null || !allBranches.Any())
        //            return new ResponseDTO(false, "No branches found");

        //        var tasks = allBranches.Select(async branch =>
        //        {
        //            var reviews = await GetReviewsByPlaceId(branch.PlaceId);
        //            if (reviews != null)
        //            {
        //                foreach (var r in reviews)
        //                {
        //                    r.BranchName = branch.BranchName;
        //                    r.PlaceId = branch.PlaceId;
        //                }
        //            }
        //            return reviews;
        //        }).ToList();

        //        var reviewsResults = await Task.WhenAll(tasks);

        //        var finalReviewsList = reviewsResults.Where(r => r != null).SelectMany(r => r).Where(r => r.Rating == 5 && !string.IsNullOrWhiteSpace(r.Text) && r.Text.Length > 2).ToList();

        //        var validBranches = allBranches.Where(x => x.rating > 0 && x.user_ratings_total > 0).ToList();

        //        long totalUsersCount = validBranches.Sum(x => (long)(x.user_ratings_total ?? 0));

        //        double weightedRating = 0;

        //        if (totalUsersCount > 0)
        //        {
        //            double totalWeight = validBranches.Sum(x => (x.rating ?? 0) * (double)(x.user_ratings_total ?? 0));
        //            weightedRating = totalWeight / totalUsersCount;
        //        }

        //        var query = finalReviewsList.AsEnumerable();
        //        bool isDesc = obj.OrderBy?.ToLower() == "desc";

        //        var ordered = obj.SortColumn switch
        //        {
        //            "ReviewTime" => isDesc ? query.OrderByDescending(r => r.ReviewTime) : query.OrderBy(r => r.ReviewTime),
        //            _ => query.OrderByDescending(r => r.ReviewTime)
        //        };

        //        var pagedData = ordered.Skip((obj.PageNumber - 1) * obj.PageSize).Take(obj.PageSize).ToList();

        //        return new ResponseDTO(new
        //        {
        //            totalreviewCount = totalUsersCount,
        //            average_ratings = Math.Round(weightedRating, 1),
        //            items = pagedData
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging("ALL_BRANCH_REVIEWS", ex.ToString());
        //        return new ResponseDTO(false, "Error fetching reviews");
        //    }
        //}
        //public async Task<List<BranchPlaceDTO>> GetBranchList(GoogleReviewsReqDTO obj)
        //{
        //    try
        //    {
        //        var branchList = new List<BranchPlaceDTO>();
        //        var url = $"{_textsearchurl}?query={Uri.EscapeDataString(string.IsNullOrEmpty(obj.BranchName) ? "CHC Pharmacy" : obj.BranchName)}&type=pharmacy,health,establishment,store&key={_apiKey}";
        //        var json = await _httpClient.GetStringAsync(url);
        //        var doc = JsonDocument.Parse(json);
        //        var root = doc.RootElement;

        //        var status = root.GetProperty("status").GetString();

        //        if (status != "OK" && status != "ZERO_RESULTS")
        //            return branchList;

        //        if (root.TryGetProperty("results", out var results))
        //        {
        //            foreach (var item in results.EnumerateArray())
        //            {
        //                var name = item.TryGetProperty("name", out var nameEl) ? nameEl.GetString() : string.Empty;
        //                var placeId = item.TryGetProperty("place_id", out var placeIdEl) ? placeIdEl.GetString() : string.Empty;

        //                var raitng = item.TryGetProperty("rating", out var ratEl) ? ratEl.GetDouble() : 0;

        //                var reviewTotal = item.TryGetProperty("user_ratings_total", out var countEl) ? countEl.GetInt32() : 0;

        //                branchList.Add(new BranchPlaceDTO
        //                {
        //                    BranchName = name,
        //                    PlaceId = placeId,
        //                    rating = raitng,
        //                    user_ratings_total = reviewTotal

        //                });
        //            }
        //        }

        //        return branchList;
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging("GetBranchList", ex.ToString());
        //    }

        //    return new List<BranchPlaceDTO>();
        //}


        //private async Task<List<GoogleReviewDTO>> GetReviewsByPlaceId(string placeId)
        //{
        //    if (string.IsNullOrWhiteSpace(placeId))
        //        return new List<GoogleReviewDTO>();

        //    try
        //    {
        //        var url = $"{_placeidurl}?place_id={placeId}&fields=reviews&reviews_sort=newest&key={_apiKey}";

        //        var json = await _httpClient.GetStringAsync(url);
        //        using var doc = JsonDocument.Parse(json);

        //        if (!doc.RootElement.TryGetProperty("status", out var status) || status.GetString() != "OK")
        //            return new List<GoogleReviewDTO>();

        //        var result = doc.RootElement.GetProperty("result");
        //        var reviews = new List<GoogleReviewDTO>();

        //        if (result.TryGetProperty("reviews", out var reviewEl))
        //        {
        //            foreach (var r in reviewEl.EnumerateArray())
        //            {
        //                var unixTime = r.GetProperty("time").GetInt64();
        //                var reviewDate = DateTimeOffset.FromUnixTimeSeconds(unixTime);

        //                reviews.Add(new GoogleReviewDTO
        //                {
        //                    AuthorName = r.GetProperty("author_name").GetString(),
        //                    ProfilePhotoUrl = r.TryGetProperty("profile_photo_url", out var photo) ? photo.GetString() : null,
        //                    Rating = r.GetProperty("rating").GetDouble(),
        //                    Text = r.GetProperty("text").GetString(),
        //                    Month = reviewDate.Month,
        //                    ReviewTime = reviewDate
        //                });
        //            }
        //        }

        //        return reviews;
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging("GetReviewsByPlaceId", ex.ToString());
        //        return new List<GoogleReviewDTO>();
        //    }
        //}

        //GetBranchPlaceIds

        public async Task<List<BranchPlaceDTO>> GetBranchPlaceIds()
        {
            const string cacheKey = "branch_place_ids";

            if (_cache.TryGetValue(cacheKey, out List<BranchPlaceDTO> cached))
                return cached;

            await _cacheLock.WaitAsync();
            try
            {
                if (_cache.TryGetValue(cacheKey, out cached))
                    return cached;

                var list = new List<BranchPlaceDTO>();
                string? nextPageToken = null;

                do
                {
                    var url = nextPageToken != null
                            ? $"{_textsearchurl}?pagetoken={nextPageToken}&key={_apiKey}"
                            : $"{_textsearchurl}?query={Uri.EscapeDataString(_searchQuery)}&location=13.0827,80.2707&radius=2000&type=pharmacy&key={_apiKey}";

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

                        if (!name.Contains("CHC Pharmacy", StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (string.IsNullOrWhiteSpace(placeId)) continue;

                        var rating = item.TryGetProperty("rating", out var ratingEl) ? ratingEl.GetDouble() : (double?)null;
                        var userTotal = item.TryGetProperty("user_ratings_total", out var totalEl) ? totalEl.GetInt64() : (long?)null;

                        list.Add(new BranchPlaceDTO
                        {
                            BranchName = name,
                            PlaceId = placeId,
                            rating = rating,
                            user_ratings_total = userTotal
                        });
                    }

                    nextPageToken = doc.RootElement.TryGetProperty("next_page_token", out var token)
                        ? token.GetString() : null;

                    if (nextPageToken != null)
                        await Task.Delay(2000);

                } while (nextPageToken != null);

                var finalList = list
                    .Where(x => !string.IsNullOrWhiteSpace(x.PlaceId))
                    .GroupBy(x => x.PlaceId)
                    .Select(g => g.First())
                    .ToList();

                _cache.Set(cacheKey, finalList, TimeSpan.FromHours(6));
                return finalList;
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("GetBranchPlaceIds", ex.ToString());
                return new List<BranchPlaceDTO>();
            }
            finally
            {
                _cacheLock.Release();
            }
        }

        public async Task<ResponseDTO> GetAllBranchReviews(GoogleReviewsReqDTO obj)
        {
            try
            {
                const string reviewsCacheKey = "all_branch_reviews_raw";

                if (!_cache.TryGetValue(reviewsCacheKey,
                    out (List<GoogleReviewDTO> reviews, List<BranchPlaceDTO> branches) cachedData))
                {
                    var branches = await GetBranchPlaceIds();

                    var allReviews = new ConcurrentBag<GoogleReviewDTO>();

                    using var semaphore = new SemaphoreSlim(50);

                    var tasks = branches.Select(async branch =>
                    {
                        await semaphore.WaitAsync();
                        try
                        {
                            var (reviews, rating, userTotal) = await GetReviewsByPlaceId(branch.PlaceId);

                            if (rating.HasValue) branch.rating = rating;
                            if (userTotal.HasValue) branch.user_ratings_total = userTotal;

                            foreach (var review in reviews)
                            {
                                review.BranchName = branch.BranchName;
                                review.PlaceId = branch.PlaceId;
                                allReviews.Add(review);
                            }
                        }
                        finally { semaphore.Release(); }
                    });

                    await Task.WhenAll(tasks);

                    cachedData = (allReviews.ToList(), branches);

                    _cache.Set(reviewsCacheKey, cachedData, TimeSpan.FromMinutes(5));
                }

                // Filtering
                var filteredReviews = cachedData.reviews.AsEnumerable();

                if (!string.IsNullOrWhiteSpace(obj.BranchName)) filteredReviews = filteredReviews.Where(r => r.BranchName != null && r.BranchName.Contains(obj.BranchName, StringComparison.OrdinalIgnoreCase));

                filteredReviews = filteredReviews.Where(r => r.Rating == 5 && !string.IsNullOrWhiteSpace(r.Text) && r.Text.Length > 2);

                // valid time
                var filteredValidReviews = filteredReviews.Where(r => r.ReviewTime != default).ToList();

                var ordered = filteredValidReviews.OrderByDescending(r => r.ReviewTime.UtcDateTime);

                //IEnumerable<GoogleReviewDTO> ordered = obj.SortColumn switch
                //{
                //    "Rating" => obj.OrderBy?.ToLower() == "desc"
                //        ? filteredValidReviews.OrderByDescending(r => r.Rating)
                //        : filteredValidReviews.OrderBy(r => r.Rating),

                //    "ReviewTime" => obj.OrderBy?.ToLower() == "desc"
                //        ? filteredValidReviews.OrderByDescending(r => r.ReviewTime.UtcDateTime)
                //        : filteredValidReviews.OrderBy(r => r.ReviewTime.UtcDateTime),

                //    // Default = ALWAYS latest first
                //    _ => filteredValidReviews.OrderByDescending(r => r.ReviewTime.UtcDateTime)
                //};

                var pagedData = ordered.Skip((obj.PageNumber - 1) * obj.PageSize).Take(obj.PageSize).ToList();

                var validBranches = cachedData.branches.Where(x => x.rating != null && x.user_ratings_total > 0).ToList();

                var totalUsersCount = validBranches.Sum(x => x.user_ratings_total!.Value);

                var weightedRating = totalUsersCount == 0 ? 0 : validBranches.Sum(x => x.rating!.Value * x.user_ratings_total!.Value) / (double)totalUsersCount;

                var totalApiReviews = cachedData.branches.Sum(x => x.user_ratings_total ?? 0);

                return new ResponseDTO(new
                {
                    totalreviewCount = totalUsersCount,
                    totalGoogleApiCount = totalApiReviews,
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

        private async Task<(List<GoogleReviewDTO> Reviews, double? Rating, long? UserRatingsTotal)> GetReviewsByPlaceId(string placeId)
        {
            if (string.IsNullOrWhiteSpace(placeId))
                return (new List<GoogleReviewDTO>(), null, null);

            try
            {
                var url = $"{_placeidurl}?place_id={placeId}&fields=reviews,rating,user_ratings_total&reviews_sort=newest&key={_apiKey}";

                var json = await _httpClient.GetStringAsync(url);
                using var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("status", out var status) || status.GetString() != "OK")
                    return (new List<GoogleReviewDTO>(), null, null);

                var result = doc.RootElement.GetProperty("result");

                double? rating = result.TryGetProperty("rating", out var r) ? r.GetDouble() : null;
                long? userTotal = result.TryGetProperty("user_ratings_total", out var t) ? t.GetInt64() : null;

                var reviews = new List<GoogleReviewDTO>();

                if (result.TryGetProperty("reviews", out var reviewEl))
                {
                    foreach (var rv in reviewEl.EnumerateArray())
                    {
                        var unixTime = rv.GetProperty("time").GetInt64();
                        var reviewDate = DateTimeOffset.FromUnixTimeSeconds(unixTime);

                        reviews.Add(new GoogleReviewDTO
                        {
                            AuthorName = rv.GetProperty("author_name").GetString(),
                            ProfilePhotoUrl = rv.TryGetProperty("profile_photo_url", out var photo) ? photo.GetString() : null,
                            Rating = rv.GetProperty("rating").GetDouble(),
                            Text = rv.GetProperty("text").GetString(),
                            Month = reviewDate.Month,
                            ReviewTime = reviewDate
                        });
                    }
                }

                return (reviews, rating, userTotal);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("GetReviewsByPlaceId", ex.ToString());
                return (new List<GoogleReviewDTO>(), null, null);
            }
        }

        //private async Task<List<GoogleReviewDTO>> GetReviewsByPlaceId(string placeId)
        //{
        //    if (string.IsNullOrWhiteSpace(placeId))
        //        return new List<GoogleReviewDTO>();

        //    try
        //    {
        //        var url = $"{_placeidurl}?place_id={placeId}&fields=reviews&reviews_sort=newest&key={_apiKey}";

        //        var json = await _httpClient.GetStringAsync(url);
        //        using var doc = JsonDocument.Parse(json);

        //        if (!doc.RootElement.TryGetProperty("status", out var status) || status.GetString() != "OK")
        //            return new List<GoogleReviewDTO>();

        //        var result = doc.RootElement.GetProperty("result");
        //        var reviews = new List<GoogleReviewDTO>();

        //        if (result.TryGetProperty("reviews", out var reviewEl))
        //        {
        //            foreach (var r in reviewEl.EnumerateArray())
        //            {
        //                var unixTime = r.GetProperty("time").GetInt64();
        //                var reviewDate = DateTimeOffset.FromUnixTimeSeconds(unixTime);

        //                reviews.Add(new GoogleReviewDTO
        //                {
        //                    AuthorName = r.GetProperty("author_name").GetString(),
        //                    ProfilePhotoUrl = r.TryGetProperty("profile_photo_url", out var photo) ? photo.GetString() : null,
        //                    Rating = r.GetProperty("rating").GetDouble(),
        //                    Text = r.GetProperty("text").GetString(),
        //                    Month = reviewDate.Month,
        //                    ReviewTime = reviewDate
        //                });
        //            }
        //        }

        //        return reviews;
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging("GetReviewsByPlaceId", ex.ToString());
        //        return new List<GoogleReviewDTO>();
        //    }
        //}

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
