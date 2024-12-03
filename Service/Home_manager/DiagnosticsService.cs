using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IToken;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Home_manager
{
    public class DiagnosticsService : IDiagnosticsService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;

        public DiagnosticsService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
        }

        public async Task<ResponseDTO> AddandUpdateDiagnostics(AddandUpdateDiagnosticsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.home_diagnostics_id == 0) query = AddandUpdateDiagnosticsReqDTO.home_diagnostics_insert(obj);
                else query = AddandUpdateDiagnosticsReqDTO.home_diagnostics_update(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Saved_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDiagnosticsList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            List<DiagnosticsResDTO> ml = new List<DiagnosticsResDTO>();
            try
            {
                query = AddandUpdateDiagnosticsReqDTO.home_diagnostics_select();
                var data = (await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn])).ToList();
                if (data.Count > 0)
                {
                    foreach (var item in data)
                    {
                        DiagnosticsResDTO sl = new DiagnosticsResDTO();

                        sl.home_diagnostics_id = item.home_diagnostics_id;
                        sl.gu_id = item.gu_id;
                        sl.title = item.title;
                        sl.description = item.description;
                        sl.notes = await GetNotes(item.home_diagnostics_id);
                        sl.priority = item.priority;
                        sl.is_active = item.is_active;
                        ml.Add(sl);
                    }
                }
                return new ResponseDTO(ml);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> RemoveDiagnostics(AddandUpdateDiagnosticsReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.home_diagnostics_id != 0) query = AddandUpdateDiagnosticsReqDTO.home_diagnostics_delete(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Remove_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> AddandUpdateDiagnosticsNotes(AddandUpdateDiagnosticsNotesReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.notes_id == 0) query = AddandUpdateDiagnosticsNotesReqDTO.diagnostics_notes_insert(obj);
                else query = AddandUpdateDiagnosticsNotesReqDTO.diagnostics_notes_update(obj);

                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Saved_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDiagnosticsNotesList(long home_diagnostics_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                var data = await GetNotes(home_diagnostics_id);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<DiagnosticsNotesResDTO>> GetNotes(long home_diagnostics_id)
        {
            string query = AddandUpdateDiagnosticsNotesReqDTO.diagnostics_notes_select(home_diagnostics_id);
            var data = (await _dp.SelectQuery<DiagnosticsNotesResDTO>(query, connectionString: _config[App.Conn])).ToList();
            return data ?? new List<DiagnosticsNotesResDTO>();
        }

        public async Task<ResponseDTO> RemoveDiagnosticsNotes(AddandUpdateDiagnosticsNotesReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.notes_id != 0) query = AddandUpdateDiagnosticsNotesReqDTO.diagnostics_notes_delete(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Remove_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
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
