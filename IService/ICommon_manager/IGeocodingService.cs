using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IGeocodingService
    {
        Task<ResponseDTO> GetLatLngFromAddress(string address);
        Task<(double? lat, double? lng, string error)> GetLatLngFromAddressAsync(string address);
    }
}
