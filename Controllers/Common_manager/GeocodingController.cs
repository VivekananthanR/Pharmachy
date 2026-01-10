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

        #region HttpGet = api/Geocoding/GetReviewsByPlaceId?placeId=
        [HttpGet("GetReviewsByPlaceId")]
        public async Task<IActionResult> GetReviewsByPlaceId([FromQuery] string placeId)
        {
            var result = await _geocodingService.GetReviewsByPlaceId(placeId);
            return Ok(result);
        }
        #endregion

        #region HttpGet = api/Geocoding/GetAllBranchReviews
        [HttpGet("GetAllBranchReviews")]
        public async Task<IActionResult> GetAllBranchReviews()
        {
            var branches = new List<(string Name, string PlaceId)>
            {
                ("CHC Pharmacy & Clinic,West Mambalam", "ChIJ438Yw3tnUjoRWWFbs0xwAkU"),
                ("CHC Pharmacy & Clinic,Nungambakkam", "ChIJtftzk1FnUjoR3aNaz-8uIJE"),
                ("CHC Pharmacy & Clinic,Virugambakkam", "ChIJV_qDZvJnUjoRfwV3_oDI6W4"),
                ("CHC Pharmacy Mini,Valasaravakkam", "ChIJc28HbilhUjoRR0G_nV6nHgo"),
                ("CHC Pharmacy Mini,Mogappair West", "ChIJqXhcUBJjUjoRXvoTimXTQ0w")

            };
            var result = await _geocodingService.GetAllBranchReviews(branches);
            return Ok(result);
        }
        #endregion

                
    }
}
