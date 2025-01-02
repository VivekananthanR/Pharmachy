using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IToken;
using chc_pharma_API.Service.Consultation_manager;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Home_manager
{
    public class DiagnosticsService : IDiagnosticsService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        private readonly IConsultationService _consultationService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public DiagnosticsService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IConsultationService consultationService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _consultationService = consultationService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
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
                        sl.imgs = await GetImgs(item.home_diagnostics_id);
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
        public async Task<List<DiagnosticsImgReqDTO>> GetImgs(long home_diagnostics_id)
        {
            string query = DiagnosticsImgReqDTO.diagnostics_img_select();
            var data = (await _dp.SelectQuery<DiagnosticsImgReqDTO>(query, new { home_diagnostics_id = home_diagnostics_id }, Ecom_db)).ToList();
            return data ?? new List<DiagnosticsImgReqDTO>();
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
        
        public async Task<ResponseDTO> AddandUpdateDiagnosticsImg(List<DiagnosticsImgReqDTO> obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.Count > 0)
                {
                    foreach (var item in obj)
                    {
                        if (Validation.FileValidation(item.img_file) != null)
                        {
                            return new ResponseDTO(false, Validation.FileValidation(item.img_file));
                        }

                        var extension = Path.GetExtension(item.img_file.FileName).ToLowerInvariant();
                        var newFileName = item.img_name+ extension;
                        var folderPath = CommonFunctions.FolderPath("Img\\Diagnostics");
                        string path = await CommonFunctions.InsertImage(item.img_file, folderPath, newFileName);
                        if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                        query = UploadImgReqDTO.category_insert();
                        item.img_name = path.Replace(Directory.GetCurrentDirectory() + "\\", "");

                        int a = await _dp.Execute(query, item, Ecom_db);
                        return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);
                    }
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> BookDiagnostics(DiagnosticsBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.diagnostics_booking_id == 0) query = DiagnosticsBookingReqDTO.home_diagnostics_booking_insert();
                else query = DiagnosticsBookingReqDTO.home_diagnostics_booking_update();

                int changed = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(changed > 0, changed > 0 ? (obj.diagnostics_booking_id == 0? ResponseMessage.Booked : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetBookDiagnosticsList(DiagnosticsBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = DiagnosticsBookingReqDTO.home_diagnostics_booking_select();
                var data = (await _dp.SelectQuery<DiagnosticsBookingReqDTO>(query, obj, Ecom_db)).ToList();

                if (data != null && data.Count > 0)
                {
                    foreach (var item in data) {
                        item.consultdation_time = (await _consultationService.GetTimes()).Where(x=>x.consultation_timings_id == item.consultation_timings_id).Select(x=>x.consultation_time).FirstOrDefault();
                    }
                }

                return new ResponseDTO(data);
                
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
