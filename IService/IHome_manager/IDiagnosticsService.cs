using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;

namespace chc_pharma_API.IService.IHome_manager
{
    public interface IDiagnosticsService
    {
        Task<ResponseDTO> AddandUpdateDiagnostics(AddandUpdateDiagnosticsReqDTO obj);
        Task<ResponseDTO> GetDiagnosticsList();
        Task<ResponseDTO> RemoveDiagnostics(AddandUpdateDiagnosticsReqDTO obj);
        Task<ResponseDTO> AddandUpdateDiagnosticsNotes(AddandUpdateDiagnosticsNotesReqDTO obj);
        Task<ResponseDTO> GetDiagnosticsNotesList(long home_diagnostics_id);
        Task<ResponseDTO> RemoveDiagnosticsNotes(AddandUpdateDiagnosticsNotesReqDTO obj);
        Task<ResponseDTO> AddandUpdateDiagnosticsImg(List<DiagnosticsImgReqDTO> obj);
        Task<ResponseDTO> BookDiagnostics(DiagnosticsBookingReqDTO obj);
        Task<ResponseDTO> GetBookDiagnosticsList(DiagnosticsBookingReqDTO obj);
    }
}
