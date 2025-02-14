using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IDoctor_manager;
using chc_pharma_API.IService.IToken;
using System.Security.Cryptography;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Doctor_manager
{
    public class DoctorService : IDoctorService
    {

        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly IConsultationService _consultationService;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public DoctorService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IConsultationService consultationService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _consultationService = consultationService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }

        public async Task<ResponseDTO> AddSpecialityType(AddSpecialityTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.specialty_type_id == 0) query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_insert(obj);
                else query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_Update(obj);
                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UploadImgSpecialityType(UploadImgReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (Validation.FileValidation(obj.img_file) != null)
                {
                    return new ResponseDTO(false, Validation.FileValidation(obj.img_file));
                }

                var extension = Path.GetExtension(obj.img_file.FileName).ToLowerInvariant();
                var newFileName = obj.gu_id + extension;
                var folderPath = CommonFunctions.FolderPath("Img\\Doctor\\SpecialityType");
                string path = await CommonFunctions.InsertImage(obj.img_file, folderPath, newFileName);
                if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = UploadImgReqDTO.doctors_specialty_type_insert();
                var parameters = new
                {
                    Specialty_type_id = obj.id,
                    File_path = path.Replace(Directory.GetCurrentDirectory() + "\\", "")
                };

                int a = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetSpecialityType(string speciality_type)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_select(speciality_type);
                var data = (await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn])).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(speciality_type, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


          public async Task<ResponseDTO> GetSpecialityType_SP(GetSpecialityType_SPReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetSpecialityType_SPReqDTO.doctors_specialty_type_select(obj);

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, dynamic>(query, obj, Ecom_db);

                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };

                //var data = (await _dp.SelectQuery<dynamic>(query,obj,Ecom_db)).ToList();
                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }









        public async Task<ResponseDTO> RemoveSpecialityType(long speciality_type_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_delete(speciality_type_id);
                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(speciality_type_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddUpdateDoctor(DoctorReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.doctors_id == 0) query = DoctorReqDTO.doctors_insert();
                else query = DoctorReqDTO.doctors_update();

                int changed = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(changed > 0, changed > 0 ? (obj.doctors_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        
        public async Task<ResponseDTO> UploadImgDoctor(UploadImgReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (Validation.FileValidation(obj.img_file) != null)
                {
                    return new ResponseDTO(false, Validation.FileValidation(obj.img_file));
                }

                var extension = Path.GetExtension(obj.img_file.FileName).ToLowerInvariant();
                var newFileName = obj.gu_id + extension;
                var folderPath = CommonFunctions.FolderPath("Img\\Doctor\\Profile_Img");
                string path = await CommonFunctions.InsertImage(obj.img_file, folderPath, newFileName);
                if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = UploadImgReqDTO.doctors_insert();
                var parameters = new
                {
                    gu_id = obj.gu_id,
                    File_path = path.Replace(Directory.GetCurrentDirectory() + "\\", "")
                };

                int a = await _dp.Execute(query, parameters, Ecom_db);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }



        public async Task<ResponseDTO> GetDoctorList(DoctorReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetDoctorArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> GetDoctorObj(DoctorReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO((await GetDoctorArray(obj)).FirstOrDefault());
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<List<DoctorReqDTO>> GetDoctorArray(DoctorReqDTO obj)
        {
            try
            {
                string query = DoctorReqDTO.doctors_select();
                var data = (await _dp.SelectQuery<DoctorReqDTO>(query, obj, Ecom_db)).ToList();
                if (data != null && data.Count() > 0)
                {
                    DoctorAvailableReqDTO reqObj = new DoctorAvailableReqDTO();
                    foreach (var d in data)
                    {
                        reqObj.doctors_id = d.doctors_id;
                        d.doctorAvailableList = await GetDoctorAvailableDayArray(reqObj);

                        d.consult_type = (await _consultationService.GetConsultTypeArray())
                                            .Where(a => a.consult_type_id == d.consult_type_id)
                                            .Select(a => a.constult_type).FirstOrDefault();
                    }
                }
                return data;
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                return new List<DoctorReqDTO>();
            }
        }

        public async Task<ResponseDTO> AddUpdateDoctorAvailableDay(DoctorAvailableReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                if (obj.available_id == 0)
                {
                    //Check Validation
                    DoctorAvailableReqDTO validObj = new DoctorAvailableReqDTO();
                    validObj.doctors_id = obj.doctors_id;
                    validObj.day_id = obj.day_id;

                    if ((await GetDoctorAvailableDayArray(validObj)).Any() == true) return new ResponseDTO(true, ResponseMessage.Saved_Successfully);
                    query = DoctorAvailableReqDTO.doctor_available_insert();
                }
                else query = DoctorAvailableReqDTO.doctor_available_update();

                int changed = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(changed > 0, changed > 0 ? (obj.available_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDoctorAvailableDayList(DoctorAvailableReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetDoctorAvailableDayArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<DoctorAvailableReqDTO>> GetDoctorAvailableDayArray(DoctorAvailableReqDTO obj)
        {
            string query = DoctorAvailableReqDTO.doctor_available_select();
            var data = (await _dp.SelectQuery<DoctorAvailableReqDTO>(query, obj, Ecom_db)).ToList();
            if (data != null && data.Count > 0)
            {
                DoctorDayTimeReqDTO requestObj = new DoctorDayTimeReqDTO();
                foreach (var item in data)
                {
                    requestObj.available_id = item.available_id;
                    item.doctorDayTimeList = await GetDoctorAvailableDayTimeArray(requestObj);
                }
            }
            return data;
        }

        public async Task<ResponseDTO> AddUpdateDoctorAvailableDayTime(DoctorDayTimeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.day_time_id == 0)
                {
                    //Check Validation
                    DoctorDayTimeReqDTO validObj = new DoctorDayTimeReqDTO();
                    validObj.available_id = obj.available_id;
                    validObj.consultation_timings_id = obj.consultation_timings_id;

                    if ((await GetDoctorAvailableDayTimeArray(validObj)).Any() == true) return new ResponseDTO(true, ResponseMessage.Saved_Successfully);
                    query = DoctorDayTimeReqDTO.doctor_day_time_insert();
                }
                else query = DoctorDayTimeReqDTO.doctor_day_time_update();

                int changed = await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(changed > 0, changed > 0 ? (obj.day_time_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetDoctorAvailableDayTimeList(DoctorDayTimeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetDoctorAvailableDayTimeArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<DoctorDayTimeReqDTO>> GetDoctorAvailableDayTimeArray(DoctorDayTimeReqDTO obj)
        {
            string query = DoctorDayTimeReqDTO.doctor_day_time_select();
            var data = (await _dp.SelectQuery<DoctorDayTimeReqDTO>(query, obj, Ecom_db)).ToList();
            return data;
        }

    }
}
