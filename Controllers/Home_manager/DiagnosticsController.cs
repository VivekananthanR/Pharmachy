using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IHome_manager;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace chc_pharma_API.Controllers.Home_manager
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosticsController : ControllerBase
    {
        private readonly IDiagnosticsService _diagnosticsService;

        public DiagnosticsController(IDiagnosticsService diagnosticsService)
        {
            _diagnosticsService = diagnosticsService;
        }

        #region HttpPost=api/Diagnostics/AddandUpdateDiagnostics
        [HttpPost("AddandUpdateDiagnostics")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateDiagnostics(AddandUpdateDiagnosticsReqDTO obj)
        {
            return await _diagnosticsService.AddandUpdateDiagnostics(obj);
        }
        #endregion

        #region HttpGet=api/Diagnostics/GetDiagnosticsList
        [HttpGet("GetDiagnosticsList")]
        public async Task<ActionResult<ResponseDTO>> GetDiagnosticsList()
        {
            return await _diagnosticsService.GetDiagnosticsList();
        }
        #endregion

        #region HttpPost=api/Diagnostics/RemoveDiagnostics
        [HttpPost("RemoveDiagnostics")]
        public async Task<ActionResult<ResponseDTO>> RemoveDiagnostics(AddandUpdateDiagnosticsReqDTO obj)
        {
            return await _diagnosticsService.RemoveDiagnostics(obj);
        }
        #endregion


        #region HttpPost=api/Diagnostics/AddandUpdateDiagnosticsNotes
        [HttpPost("AddandUpdateDiagnosticsNotes")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateDiagnosticsNotes(AddandUpdateDiagnosticsNotesReqDTO obj)
        {
            return await _diagnosticsService.AddandUpdateDiagnosticsNotes(obj);
        }
        #endregion


        #region HttpGet=api/Diagnostics/GetDiagnosticsNotesList?home_diagnostics_id=
        [HttpGet("GetDiagnosticsNotesList")]
        public async Task<ActionResult<ResponseDTO>> GetDiagnosticsNotesList(long home_diagnostics_id)
        {
            return await _diagnosticsService.GetDiagnosticsNotesList(home_diagnostics_id);
        }
        #endregion


        #region HttpPost=api/Diagnostics/RemoveDiagnosticsNotes
        [HttpPost("RemoveDiagnosticsNotes")]
        public async Task<ActionResult<ResponseDTO>> RemoveDiagnosticsNotes(AddandUpdateDiagnosticsNotesReqDTO obj)
        {
            return await _diagnosticsService.RemoveDiagnosticsNotes(obj);
        }
        #endregion

        #region HttpPost=api/Diagnostics/AddandUpdateDiagnosticsImg
        [HttpPost("AddandUpdateDiagnosticsImg")]
        public async Task<ActionResult<ResponseDTO>> AddandUpdateDiagnosticsImg(List<DiagnosticsImgReqDTO> obj)
        {
            return await _diagnosticsService.AddandUpdateDiagnosticsImg(obj);
        }
        #endregion
                
        #region HttpPost=api/Diagnostics/BookDiagnostics
        [HttpPost("BookDiagnostics")]
        public async Task<ActionResult<ResponseDTO>> BookDiagnostics(DiagnosticsBookingReqDTO obj)
        {
            return await _diagnosticsService.BookDiagnostics(obj);
        }
        #endregion

               
        #region HttpPost=api/Diagnostics/GetBookDiagnosticsList
        [HttpPost("GetBookDiagnosticsList")]
        public async Task<ActionResult<ResponseDTO>> GetBookDiagnosticsList(DiagnosticsBookingReqDTO obj)
        {
            return await _diagnosticsService.GetBookDiagnosticsList(obj);
        }
        #endregion









    }
}
