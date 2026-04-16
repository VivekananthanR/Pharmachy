using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using static chc_pharma_API.Service.Common_manager.GeocodingService;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IGeocodingService
    {
        Task<ResponseDTO> GetLatLngFromAddress(string address);
        Task<(double? lat, double? lng, string error)> GetLatLngFromAddressAsync(string address);

        //Review Api
        //Task<List<BranchPlaceDTO>> GetBranchPlaceIds();
        Task<List<BranchPlaceDTO>> GetBranchList(GoogleReviewsReqDTO obj);
        Task<ResponseDTO> GetAllBranchReviews(GoogleReviewsReqDTO req);


    }
}
