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

        #region HttpGet=api/Standard/AddProducts
        [HttpGet("AddProducts")]
        public async Task<ActionResult<ResponseDTO>> AddProducts()
        {
            return await _standardService.AddProducts();
        }
        #endregion

        #region HttpPost=api/Standard/SearchCustomer
        [HttpPost("SearchCustomer")]
        public async Task<ActionResult<StandardResDTO>> SearchCustomer(SearchCustomerReqDTO obj)
        {
            return await _standardService.SearchCustomer(obj);
        }
        #endregion
        #region HttpPost=api/Standard/GetInventory
        [HttpPost("GetInventory")]
        public async Task<ActionResult<ResponseDTO>> GetInventory(GetInventoryReqDTO obj)
        {
            return await _standardService.GetInventory(obj);
        }
        #endregion


        #region HttpPost=api/Standard/AddCustomer
        [HttpPost("AddCustomer")]
        public async Task<ActionResult<StandardResDTO>> AddCustomer(Customer obj)
        {
            return await _standardService.AddCustomer(obj);
        }
        #endregion


    }
}
