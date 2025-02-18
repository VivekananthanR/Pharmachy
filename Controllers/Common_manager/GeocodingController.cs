using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Common_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeocodingController : ControllerBase
    {


        private readonly IGeocodingService _geocodingService;

        public GeocodingController(IGeocodingService geocodingService)
        {
            _geocodingService = geocodingService;
        }

        #region HttpGet=api/Geocoding/GetLatLngFromAddress?address=
        [HttpGet("GetLatLngFromAddress")]
        public async Task<ActionResult<ResponseDTO>> GetLatLngFromAddress(string address)
        {
            return await _geocodingService.GetLatLngFromAddress(address);
        }
        #endregion




    }
}
