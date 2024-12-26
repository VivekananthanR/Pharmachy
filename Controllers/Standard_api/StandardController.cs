using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IStandard_api;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Standard_api
{
    [Route("api/[controller]")]
    [ApiController]
    public class StandardController : ControllerBase
    {
        private readonly IStandardService _standardService;

        public StandardController(IStandardService standardService)
        {
            _standardService = standardService;
        }


        #region HttpPost=api/Standard/GetProducts
        [HttpPost("GetProducts")]
        public async Task<ActionResult<ResponseDTO>> GetProducts(GetProductsReqDTO obj)
        {
            return await _standardService.GetProducts(obj);
        }
        #endregion

          #region HttpPost=api/Standard/AddProducts
        [HttpPost("AddProducts")]
        public async Task<ActionResult<ResponseDTO>> AddProducts(ProductList2ResDTO obj)
        {
            return await _standardService.AddProducts(obj);
        }
        #endregion


    }
}
