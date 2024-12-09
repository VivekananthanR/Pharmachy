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



    }
}
