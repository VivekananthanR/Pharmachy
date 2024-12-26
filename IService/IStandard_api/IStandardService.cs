using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IStandard_api
{
    public interface IStandardService
    {
        Task<ResponseDTO> GetProducts(GetProductsReqDTO obj);
        Task<ResponseDTO> AddProducts(ProductList2ResDTO obj);
    }
}
