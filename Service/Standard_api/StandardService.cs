using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.DTO.ResDTO.Token;
using chc_pharma_API.IService.IStandard_api;

namespace chc_pharma_API.Service.Standard_api
{
    public class StandardService : IStandardService
    {
        public string ErrorMessage = string.Empty;
        private readonly IHttpClientFactory _httpClientFactory;

        public StandardService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<ResponseDTO> GetProducts(GetProductsReqDTO obj)
        {
            string query = string.Empty;
            try
            {

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);

        }

        
        public async Task<ResponseDTO> CallAPI(GetProductsReqDTO obj)
        {
            string query = string.Empty;
            try
            {

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);

        }


        

    }
}
