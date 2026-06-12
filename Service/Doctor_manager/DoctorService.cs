using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IDoctor_manager;
using chc_pharma_API.IService.IToken;
using System.Text.RegularExpressions;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Doctor_manager
{
    public class DoctorService : IDoctorService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly IConsultationService _consultationService;
        private readonly ITokenService _tokenService;
        private readonly IQikberrychatService _qikberrychatService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public DoctorService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IConsultationService consultationService, IQikberrychatService qikberrychatService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _consultationService = consultationService;
            _qikberrychatService = qikberrychatService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }

        public async Task<ResponseDTO> AddSpecialityType(AddSpecialityTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                long specialtyId;

                if (string.IsNullOrWhiteSpace(obj.specialty_type))
                    return new ResponseDTO(false, "Specialty type is required");

                if (obj.specialty_type_id == null || obj.specialty_type_id == 0)
                {

                    obj.gu_id = Guid.NewGuid();

                    query = AddSpecialityTypeReqDTO
                            .tbl_doctors_specialty_type_insert();
                    specialtyId = await _dp.ExecuteAndGetId(
                        query,
                        obj,
                        Ecom_db);

                    if (specialtyId <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);

                    obj.specialty_type_id = specialtyId;
                    ErrorMessage = ResponseMessage.Saved_Successfully;
                }
                else
                {
                    specialtyId = obj.specialty_type_id.Value;

                    var guidList = await _dp.SelectQuery<Guid>(
                        AddSpecialityTypeReqDTO
                            .tbl_doctors_specialty_type_get_guid(),
                        new { specialty_type_id = specialtyId },
                        Ecom_db);

                    if (!guidList.Any())
                        return new ResponseDTO(false, "GUID not found");

                    obj.gu_id = guidList.First();

                    query = AddSpecialityTypeReqDTO
                            .tbl_doctors_specialty_type_Update();

                    await _dp.Execute(query, obj, Ecom_db);
                    ErrorMessage = ResponseMessage.Updated_Successfully;
                }


                if (specialtyId > 0 && obj.img_name != null)
                {

                    var validationMsg = Validation.FileValidation(obj.img_name);
                    if (validationMsg != null)
                        return new ResponseDTO(false, validationMsg);

                    var extension = Path.GetExtension(obj.img_name.FileName);
                    var fileName = $"{obj.gu_id}{extension}";

                    var folderPath = CommonFunctions.FolderPath("Img\\Doctor\\SpecialityType");
                    Directory.CreateDirectory(folderPath);

                    string path = await CommonFunctions.InsertImage(obj.img_name, folderPath, fileName);

                    query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_img_insert();
                    int rows = await _dp.Execute(query,
                            new
                            {
                                specialty_type_id = specialtyId,
                                File_path = path.Replace(
                                    Directory.GetCurrentDirectory() + "\\", "")
                            },
                            Ecom_db);


                    if (rows == 0)
                        return new ResponseDTO(false, "Image path not updated in DB");
                }

                return new ResponseDTO(true, ErrorMessage);

                //if (obj.specialty_type_id == 0) query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_insert(obj);
                //else query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_Update(obj);
                //int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                //return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<ResponseDTO> UploadImgSpecialityType(UploadImgReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        if (Validation.FileValidation(obj.img_file) != null)
        //        {
        //            return new ResponseDTO(false, Validation.FileValidation(obj.img_file));
        //        }

        //        var extension = Path.GetExtension(obj.img_file.FileName).ToLowerInvariant();
        //        var newFileName = obj.gu_id + extension;
        //        var folderPath = CommonFunctions.FolderPath("Img\\Doctor\\SpecialityType");
        //        string path = await CommonFunctions.InsertImage(obj.img_file, folderPath, newFileName);
        //        if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

        //        query = UploadImgReqDTO.doctors_specialty_type_insert();
        //        var parameters = new
        //        {
        //            Specialty_type_id = obj.id,
        //            File_path = path.Replace(Directory.GetCurrentDirectory() + "\\", "")
        //        };

        //        int a = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
        //        return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.File_Uploaded : ResponseMessage.Failed);

        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> GetSpecialityType(string specialty_type)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddSpecialityTypeReqDTO.tbl_doctors_specialty_type_select(specialty_type);
                var data = (await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn])).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(specialty_type, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> UpdateDoctorSpecialtyTypePriority(UpdateDoctorSpecialtyTypePriorityReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj?.items == null || obj.items.Count == 0)
                    return new ResponseDTO(false, "Invalid request");

                if (obj.items.Select(x => x.priority).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Priority duplicate not allowed");

                if (obj.items.Select(x => x.specialty_type_id).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Duplicate specialty type id not allowed");

                query = UpdateDoctorSpecialtyTypePriorityReqDTO.temp_priority_reset();
                string updateQuery = UpdateDoctorSpecialtyTypePriorityReqDTO.priority_update();

                await _dp.Execute(query, null, Ecom_db);

                foreach (var item in obj.items)
                {
                    await _dp.Execute(updateQuery, new
                    {
                        specialty_type_id = item.specialty_type_id,
                        priority = item.priority,
                        created_by = obj.created_by
                    }, Ecom_db);
                }

                return new ResponseDTO(true, "Priority updated successfully");
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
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
        public async Task<ResponseDTO> GetLanguagesMaster(int languages_id)
        {
            ErrorMessage = string.Empty;
            try
            {
                return new ResponseDTO(await LanguagesGetList(languages_id));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<List<AddUpdateLanguagesReqDTO>> LanguagesGetList(int languages_id)
        {
            string query = AddUpdateLanguagesReqDTO.select_Languages();
            var result = (await _dp.SelectQuery<AddUpdateLanguagesReqDTO>(query, new { languages_id = languages_id }, Ecom_db)).ToList();
            return result;
        }

        public async Task<ResponseDTO> AddUpdateLanguages(AddUpdateLanguagesReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null) return new ResponseDTO(false, ResponseMessage.Invalid_Details);

                if (obj.languages_id == 0) query = AddUpdateLanguagesReqDTO.insert_languages();
                else query = AddUpdateLanguagesReqDTO.update_languages();

                var result = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(result > 0, result > 0 ? (obj.languages_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> UpdatePriorityLanguages(AddUpdateLanguagesReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj == null || obj.priority_items == null || !obj.priority_items.Any()) return new ResponseDTO(false, ResponseMessage.Invalid_Details);

                var priorities = new HashSet<int>();

                foreach (var item in obj.priority_items)
                {
                    if (priorities.Contains(item.priority)) return new ResponseDTO(false, "Duplicate priority Not Allowed");
                    priorities.Add(item.priority);
                }

                query = AddUpdateLanguagesReqDTO.priority_reset();
                await _dp.Execute(query, null, Ecom_db);

                query = AddUpdateLanguagesReqDTO.update_priority();

                foreach (var item in obj.priority_items)
                {
                    if (item.languages_id <= 0)
                        return new ResponseDTO(false, "Invalid Language Id");

                    await _dp.Execute(query,
                        new
                        {
                            languages_id = item.languages_id,
                            priority = item.priority
                        }, Ecom_db);
                }
                return new ResponseDTO(true, "Priority updated successfully");

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> SaveDoctorLanguages(long doctors_id, List<int> languages)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (doctors_id <= 0)
                    return new ResponseDTO(false, "Invalid Doctor ID");

                query = doctor_languages_ReqDTO.Doctor_languages_delete_by_doctor();
                await _dp.Execute(query, new { doctors_id }, Ecom_db);

                var distinct = languages.Where(x => x > 0).Distinct().ToList();
                foreach (var languages_id in distinct)
                {
                    query = doctor_languages_ReqDTO.Doctor_languages_insert();
                    await _dp.Execute(query, new { doctors_id, languages_id }, Ecom_db);
                }

                return new ResponseDTO(true, ResponseMessage.Saved_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
        public async Task<ResponseDTO> AddUpdateDoctor(DoctorReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            int changed = 0;
            try
            {

                bool hasDoctorSpecialties = obj.doctor_specialties_fees != null && obj.doctor_specialties_fees.Any();
                bool hasPhysioSpecialties = obj.physiotherapy_specialties_fees != null && obj.physiotherapy_specialties_fees.Any();

                bool isDoctor = obj.User_Type?.Trim().ToLower() == "doctor" || hasDoctorSpecialties;
                bool isPhysio = obj.User_Type?.Trim().ToLower() == "physiotherapy" || hasPhysioSpecialties;

                if (hasDoctorSpecialties && hasPhysioSpecialties)
                    return new ResponseDTO(false, "Doctor cannot have both Doctor and Physiotherapy specialties at the same time");

                if (hasDoctorSpecialties)
                {
                    foreach (var fee in obj.doctor_specialties_fees)
                    {
                        bool hasClinicFee = fee.clinic_fee.HasValue && fee.clinic_fee.Value > 0;
                        bool hasOnlineFee = fee.online_fee.HasValue && fee.online_fee.Value > 0;

                        if (!hasClinicFee && !hasOnlineFee)
                            return new ResponseDTO(false, "Please provide at least one fee (Clinic or Online) for each Doctor specialty");

                        if ((fee.clinic_fee.HasValue && fee.clinic_fee < 0) || (fee.online_fee.HasValue && fee.online_fee < 0))
                            return new ResponseDTO(false, "Fees cannot be negative");
                    }
                }

                if (hasPhysioSpecialties)
                {
                    foreach (var fee in obj.physiotherapy_specialties_fees)
                    {
                        bool hasClinicFee = fee.clinic_fee.HasValue && fee.clinic_fee.Value > 0;
                        bool hasOnlineFee = fee.home_fee.HasValue && fee.home_fee.Value > 0;

                        if (!hasClinicFee && !hasOnlineFee)
                            return new ResponseDTO(false, "Please provide at least one fee (Clinic or Online) for each Physiotherapy specialty");

                        if ((fee.clinic_fee.HasValue && fee.clinic_fee < 0) || (fee.home_fee.HasValue && fee.home_fee < 0))
                            return new ResponseDTO(false, "Fees cannot be negative");
                    }
                }

                query = DoctorReqDTO.doctors_check_Validation();
                DoctorReqDTO validation = (await _dp.SelectQuery<DoctorReqDTO>(query, obj, Ecom_db)).FirstOrDefault();
                if (validation != null)
                {
                    if (!string.IsNullOrWhiteSpace(obj.phone_no) && validation.phone_no == obj.phone_no)
                        return new ResponseDTO(false, ResponseMessage.Phone_no_already_used);

                    if (!string.IsNullOrWhiteSpace(obj.email_id) && validation.email_id == obj.email_id)
                        return new ResponseDTO(false, "Email Id already exists");
                }

                long doctor_id = obj.doctors_id;
                var base64String = obj.img_name;
                obj.img_name = (obj.img_name?.Contains("Resources") == true) ? obj.img_name : null;

                if (obj.doctors_id == 0)
                {
                    query = DoctorReqDTO.doctors_insert();
                    obj.doctors_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                    if (obj.doctors_id != 0)
                    {
                        changed = 1;

                        if (hasDoctorSpecialties)
                        {
                            await SaveDoctorSpecialtiesWithFees(obj.doctors_id, obj.doctor_specialties_fees, Ecom_db);
                        }
                        else if (hasPhysioSpecialties)
                        {
                            await SavePhysiotherapySpecialtiesWithFees(obj.doctors_id, obj.physiotherapy_specialties_fees, Ecom_db);
                        }
                        if (obj.languages != null && obj.languages.Any())
                            await SaveDoctorLanguages(obj.doctors_id, obj.languages);
                    }
                }
                else
                {
                    query = DoctorReqDTO.doctors_update();
                    changed = await _dp.Execute(query, obj, Ecom_db);

                    if (changed > 0)
                    {
                        if (hasDoctorSpecialties)
                        {
                            await HardDeletePhysiotherapySpecialties(obj.doctors_id, Ecom_db);
                            await SaveDoctorSpecialtiesWithFees(obj.doctors_id, obj.doctor_specialties_fees, Ecom_db);
                        }
                        else if (hasPhysioSpecialties)
                        {
                            await HardDeleteDoctorSpecialties(obj.doctors_id, Ecom_db);
                            await SavePhysiotherapySpecialtiesWithFees(obj.doctors_id, obj.physiotherapy_specialties_fees, Ecom_db);
                        }
                        else
                        {
                            await HardDeleteDoctorSpecialties(obj.doctors_id, Ecom_db);
                            await HardDeletePhysiotherapySpecialties(obj.doctors_id, Ecom_db);
                        }
                        if (obj.languages != null && obj.languages.Any())
                            await SaveDoctorLanguages(obj.doctors_id, obj.languages);
                    }
                }

                if (changed <= 0)
                    return new ResponseDTO(false, ResponseMessage.Failed);

                //if (changed > 0 && base64String.Contains("Resources") == false && !string.IsNullOrWhiteSpace(base64String))

                //{
                //    string mimeType = "image/jpeg"; 
                //    string fileExtension = ".jpg"; 

                //    var match = Regex.Match(base64String, @"^data:(image\/[a-zA-Z0-9.+-]+);base64,");
                //    if (match.Success)
                //    {
                //        mimeType = match.Groups[1].Value;
                //        base64String = base64String.Substring(match.Value.Length);
                //    }

                //    var mimeToExtensionMap = new Dictionary<string, string>
                //                {
                //                    { "image/png", ".png" },
                //                    { "image/jpeg", ".jpg" },
                //                    { "image/jpg", ".jpg" },
                //                    { "image/gif", ".gif" },
                //                    { "image/webp", ".webp" },
                //                    { "image/svg+xml", ".svg" }
                //                };

                //    if (mimeToExtensionMap.TryGetValue(mimeType, out string ext))
                //    {
                //        fileExtension = ext;
                //    }

                //    byte[] imageBytes;

                //    try
                //    {
                //        imageBytes = Convert.FromBase64String(base64String);
                //    }
                //    catch (FormatException ex)
                //    {
                //        CommonFunctions.ILoging(obj, ex.ToString());
                //        ErrorMessage = ResponseMessage.Please_Try_Again;
                //        return new ResponseDTO(false, "Image can't Upload");
                //    }

                //    var stream = new MemoryStream(imageBytes);

                //    IFormFile imageFile = new FormFile(stream, 0, imageBytes.Length, "file", $"ProductImage_{obj.doctors_id}_{1}{fileExtension}")
                //    {
                //        Headers = new HeaderDictionary(),
                //        ContentType = mimeType
                //    };

                //    UploadImgReqDTO uploadImgReqDTO = new UploadImgReqDTO
                //    {
                //        id = obj.doctors_id,
                //        img_file = imageFile
                //    };
                //    await UploadImgDoctor(uploadImgReqDTO);
                //}

                if (changed > 0 && base64String.Contains("Resources") == false && !string.IsNullOrWhiteSpace(base64String))
                {
                    string oldImgQuery = $"SELECT img_name FROM {Tbl.doctors} WHERE doctors_id = @doctors_id";
                    var oldData = await _dp.QuerySingle<DoctorReqDTO>(oldImgQuery, new { obj.doctors_id }, Ecom_db);
                    string oldImgPath = oldData?.img_name;

                    string mimeType = "image/jpeg";
                    string fileExtension = ".jpg";
                    var match = Regex.Match(base64String, @"^data:(image\/[a-zA-Z0-9.+-]+);base64,");
                    if (match.Success)
                    {
                        mimeType = match.Groups[1].Value;
                        base64String = base64String.Substring(match.Value.Length);
                    }

                    var mimeToExtensionMap = new Dictionary<string, string>
                    {
                        { "image/png",     ".png"  },
                        { "image/jpeg",    ".jpg"  },
                        { "image/jpg",     ".jpg"  },
                        { "image/gif",     ".gif"  },
                        { "image/webp",    ".webp" },
                        { "image/svg+xml", ".svg"  }
                    };

                    if (mimeToExtensionMap.TryGetValue(mimeType, out string ext))
                        fileExtension = ext;

                    byte[] imageBytes;
                    try
                    {
                        imageBytes = Convert.FromBase64String(base64String);
                    }
                    catch (FormatException ex)
                    {
                        CommonFunctions.ILoging(obj, ex.ToString());
                        ErrorMessage = ResponseMessage.Please_Try_Again;
                        return new ResponseDTO(false, "Image can't Upload");
                    }

                    var stream = new MemoryStream(imageBytes);
                    IFormFile imageFile = new FormFile(stream, 0, imageBytes.Length, "file", $"ProductImage_{obj.doctors_id}_{1}{fileExtension}")
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = mimeType
                    };

                    UploadImgReqDTO uploadImgReqDTO = new UploadImgReqDTO
                    {
                        id = obj.doctors_id,
                        img_file = imageFile
                    };

                    if (!string.IsNullOrEmpty(oldImgPath))
                        CommonFunctions.DeleteImage(CommonFunctions.FolderPath(oldImgPath));

                    await UploadImgDoctor(uploadImgReqDTO);
                }



                return new ResponseDTO(changed > 0, changed > 0 ? (doctor_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        private async Task HardDeleteDoctorSpecialties(long doctorId, string connectionString)
        {
            await _dp.Execute(
                DoctorSpecialtyTransDTO.HardDeleteDoctorSpecialtyTransQuery(),
                new { doctors_id = doctorId },
                connectionString);
        }
        private async Task HardDeletePhysiotherapySpecialties(long doctorId, string connectionString)
        {
            await _dp.Execute(
                PhysiotherapySpecialtyTransDTO.HardDeletePhysiotherapySpecialtiesQuery(),
                new { doctors_id = doctorId },
                connectionString);
        }


        private async Task SaveDoctorSpecialtiesWithFees(long doctorId, List<DoctorSpecialtyFeeDTO> specialtiesFees, string connectionString)
        {

            try
            {

                await _dp.Execute(
                    DoctorSpecialtyFeeDTO.DeleteDoctorSpecialtiesQuery(),
                    new { doctors_id = doctorId },
                    connectionString);

                if (specialtiesFees == null || !specialtiesFees.Any())
                    return;

                foreach (var fees in specialtiesFees)
                {
                    await _dp.Execute(
                        DoctorSpecialtyFeeDTO.InsertDoctorSpecialtyQuery(),
                        new
                        {
                            doctors_id = doctorId,
                            specialty_type_id = fees.specialty_type_id,
                            clinic_fee = fees.clinic_fee.HasValue && fees.clinic_fee.Value > 0 ? fees.clinic_fee.Value : 0,
                            online_fee = fees.online_fee.HasValue && fees.online_fee.Value > 0 ? fees.online_fee.Value : 0
                        },
                        connectionString);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());

            }
        }


        private async Task SavePhysiotherapySpecialtiesWithFees(long doctorId, List<PhysiotherapySpecialtyFeeDTO> specialtiesFees, string connectionString)
        {
            try
            {
                await _dp.Execute(
                    PhysiotherapySpecialtyFeeDTO.HardDeletePhyTransQuery(),
                    new { doctors_id = doctorId },
                    connectionString);

                if (specialtiesFees == null || !specialtiesFees.Any()) return;

                foreach (var fee in specialtiesFees)
                {
                    await _dp.Execute(
                        PhysiotherapySpecialtyFeeDTO.InsertPhyTransWithFeesQuery(),
                        new
                        {
                            doctors_id = doctorId,
                            physiotherapy_specialty_type_id = fee.physiotherapy_specialty_type_id,
                            clinic_fee = fee.clinic_fee.HasValue && fee.clinic_fee.Value > 0 ? fee.clinic_fee.Value : 0,
                            home_fee = fee.home_fee.HasValue && fee.home_fee.Value > 0 ? fee.home_fee.Value : 0
                        },
                        connectionString);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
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

                query = $@"select gu_id from tbl_doctors
                            where doctors_id = @doctors_id;";

                var data = (await _dp.SelectQuery<Guid>(query, new { doctors_id = obj.id }, Ecom_db)).FirstOrDefault();


                var extension = Path.GetExtension(obj.img_file.FileName).ToLowerInvariant();
                var newFileName = data + extension;
                var folderPath = CommonFunctions.FolderPath("Img\\Doctor\\Profile_Img");
                string path = await CommonFunctions.InsertImage(obj.img_file, folderPath, newFileName);
                if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = UploadImgReqDTO.doctors_insert();
                var parameters = new
                {
                    gu_id = data,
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


        public async Task<ResponseDTO> GetAvailableDoctorList(GetAvailableDoctorListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {

                query = GetAvailableDoctorListReqDTO.doctors_specialty_type_select();

                var (totalCount, data) = await _dp.SelectQueryWithCount<long, dynamic>(query, obj, Ecom_db);

                var response = new
                {
                    totalCount = totalCount,
                    items = data
                };

                return new ResponseDTO(response);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<ResponseDTO> EditGetDoctorDetails(long doctor_id)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        query = GetEditDoctorDetails.Edit_doctors_select();
        //        var data = (await _dp.SelectQuery<GetEditDoctorDetails>(query, new { doctor_id = doctor_id }, Ecom_db)).FirstOrDefault();
        //        return new ResponseDTO(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(doctor_id, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> EditGetDoctorDetails(long doctor_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetEditDoctorDetails.Edit_doctors_select();

                var result = await _dp.SelectQuery<GetEditDoctorDetails, DoctorSpecialtyFeeDTO, PhysiotherapySpecialtyFeeDTO>(
                 query, new { doctor_id }, Ecom_db);

                var data = result.Item1.FirstOrDefault();
                if (data != null)
                {
                    data.doctor_specialties_fees = result.Item2.ToList();
                    data.physiotherapy_specialties_fees = result.Item3.ToList();

                    query = doctor_languages_ReqDTO.Doctor_languages_select();
                    IEnumerable<doctor_languages_ReqDTO> langResult = await _dp.SelectQuery<doctor_languages_ReqDTO>(query, new { doctors_id = doctor_id }, Ecom_db);

                    data.languages = langResult.Select(x => x.languages_id).ToList();
                }
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(doctor_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> Change_Doctor_Account_Status(DoctorReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.doctors_id == 0) return new ResponseDTO(false, "Invalid Doctor Id");

                if (obj.is_active == null || obj.is_active == false) obj.deleted_datetime = DateTime.Now;
                else obj.deleted_datetime = null;

                query = $@"UPDATE {Tbl.doctors}
                           SET is_active = @is_active , deleted_datetime = @deleted_datetime
                           WHERE doctors_id = @doctors_id;";

                int changed = await _dp.Execute(query, obj, Ecom_db);
                return new ResponseDTO(changed > 0, changed > 0 ? (obj.is_active != null && obj.is_active == true ? "Account Activated" : "Account Deactivated") : ResponseMessage.Failed);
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
                if (obj.specialty_type_id == 0) obj.specialty_type_id = null;
                if (obj.physiotherapy_specialty_type_id == 0) obj.physiotherapy_specialty_type_id = null;

                string query = DoctorReqDTO.doctors_select();
                var data = (await _dp.SelectQuery<DoctorReqDTO>(query, obj, Ecom_db)).ToList();

                if (data == null || data.Count == 0)
                    return data;

                if (data != null && data.Count > 0)
                {
                    foreach (var d in data)
                    {
                        var reqObj = new DoctorAvailableReqDTO { doctors_id = d.doctors_id };
                        bool isDoctor = string.IsNullOrWhiteSpace(obj.User_Type) || obj.User_Type == "doctor";
                        bool isPhysio = string.IsNullOrWhiteSpace(obj.User_Type) || obj.User_Type == "physiotherapy";

                        var doctorAvailTask = isDoctor
                            ? GetDoctorAvailableDayArray(reqObj)
                            : Task.FromResult(new List<DoctorAvailableReqDTO>());

                        var physioAvailTask = isPhysio
                            ? GetPhysiotherapyAvailableDayArray(reqObj)
                            : Task.FromResult(new List<DoctorAvailableReqDTO>());

                        await Task.WhenAll(doctorAvailTask, physioAvailTask);

                        d.doctorAvailableList = doctorAvailTask.Result;
                        d.physiotherapyAvailableList = physioAvailTask.Result;

                        if (isDoctor && !string.IsNullOrWhiteSpace(d.specialty_type_ids_str))
                        {
                            d.specialty_type_ids = d.specialty_type_ids_str
                                .Split(',')
                                .Select(x => long.TryParse(x.Trim(), out var val) ? val : (long?)null)
                                .Where(x => x.HasValue)
                                .Select(x => x.Value)
                                .ToList();

                            d.doctor_specialties_fees = await GetDoctorSpecialtiesWithFees(d.doctors_id, Ecom_db);
                        }

                        if (isPhysio && !string.IsNullOrWhiteSpace(d.physiotherapy_specialty_type_ids_str))
                        {
                            d.physiotherapy_specialty_type_ids = d.physiotherapy_specialty_type_ids_str
                                .Split(',')
                                .Select(x => long.TryParse(x.Trim(), out var val) ? val : (long?)null)
                                .Where(x => x.HasValue)
                                .Select(x => x.Value)
                                .ToList();

                            d.physiotherapy_specialties_fees = await GetPhysiotherapySpecialtiesWithFees(d.doctors_id, Ecom_db);
                        }

                        if (!string.IsNullOrWhiteSpace(d.languages_ids))
                        {
                            d.languages = d.languages_ids
                                .Split(',')
                                .Where(x => int.TryParse(x.Trim(), out _))
                                .Select(x => int.Parse(x.Trim()))
                                .ToList();
                        }
                        else
                        {
                            d.languages = new List<int>();
                        }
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
        //public async Task<List<DoctorReqDTO>> GetDoctorArray(DoctorReqDTO obj)
        //{
        //    try
        //    {
        //        if (obj.specialty_type_id == 0) obj.specialty_type_id = null;
        //        if (obj.physiotherapy_specialty_type_id == 0) obj.physiotherapy_specialty_type_id = null;

        //        string query = DoctorReqDTO.doctors_select();
        //        var data = (await _dp.SelectQuery<DoctorReqDTO>(query, obj, Ecom_db)).ToList();

        //        if (data != null && data.Count() > 0)
        //        {

        //            foreach (var d in data)
        //            {
        //                var reqObj = new DoctorAvailableReqDTO { doctors_id = d.doctors_id };

        //                // Fetch both in parallel
        //                var doctorAvailTask = GetDoctorAvailableDayArray(reqObj);
        //                var physioAvailTask = GetPhysiotherapyAvailableDayArray(reqObj);

        //                await Task.WhenAll(doctorAvailTask, physioAvailTask);

        //                d.doctorAvailableList = doctorAvailTask.Result;
        //                d.physiotherapyAvailableList = physioAvailTask.Result;

        //                // Specialty fees
        //                if (!string.IsNullOrWhiteSpace(d.specialty_type_ids_str))
        //                {
        //                    d.specialty_type_ids = d.specialty_type_ids_str
        //                        .Split(',')
        //                        .Select(x => long.TryParse(x.Trim(), out var val) ? val : (long?)null)
        //                        .Where(x => x.HasValue)
        //                        .Select(x => x.Value)
        //                        .ToList();
        //                    d.doctor_specialties_fees = await GetDoctorSpecialtiesWithFees(d.doctors_id, Ecom_db);
        //                }

        //                if (!string.IsNullOrWhiteSpace(d.physiotherapy_specialty_type_ids_str))
        //                {
        //                    d.physiotherapy_specialty_type_ids = d.physiotherapy_specialty_type_ids_str
        //                        .Split(',')
        //                        .Select(x => long.TryParse(x.Trim(), out var val) ? val : (long?)null)
        //                        .Where(x => x.HasValue)
        //                        .Select(x => x.Value)
        //                        .ToList();
        //                    d.physiotherapy_specialties_fees = await GetPhysiotherapySpecialtiesWithFees(d.doctors_id, Ecom_db);
        //                }
        //            }


        //        }

        //        return data;
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        return new List<DoctorReqDTO>();
        //    }
        //}
        private async Task<List<DoctorSpecialtyFeeDTO>> GetDoctorSpecialtiesWithFees(long doctorId, string connectionString)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = DoctorSpecialtyFeeDTO.GetDoctorSpecialtiesWithFeesQuery();
                var data = await _dp.SelectQuery<DoctorSpecialtyFeeDTO>(query, new { doctors_id = doctorId }, connectionString);
                return data.ToList();
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(new { doctorId }, ex.ToString());
                return new List<DoctorSpecialtyFeeDTO>();
            }
        }
        private async Task<List<PhysiotherapySpecialtyFeeDTO>> GetPhysiotherapySpecialtiesWithFees(long doctorId, string connectionString)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = PhysiotherapySpecialtyFeeDTO.GetDoctorPhysiotherapySpecialtiesWithFeesQuery();
                var data = await _dp.SelectQuery<PhysiotherapySpecialtyFeeDTO>(query, new { doctors_id = doctorId }, connectionString);
                return data.ToList();
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(new { doctorId }, ex.ToString());
                return new List<PhysiotherapySpecialtyFeeDTO>();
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

        public async Task<List<DoctorAvailableReqDTO>> GetPhysiotherapyAvailableDayArray(DoctorAvailableReqDTO obj)
        {
            string query = DoctorAvailableReqDTO.physiotherapy_available_select();
            var data = (await _dp.SelectQuery<DoctorAvailableReqDTO>(query, obj, Ecom_db)).ToList();

            if (data.Count > 0)
            {
                foreach (var item in data)
                {
                    var requestObj = new DoctorDayTimeReqDTO
                    {
                        physiotherapy_available_id = item.physiotherapy_available_id
                    };
                    item.doctorDayTimeList = await GetPhysiotherapyAvailableDayTimeArray(requestObj);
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


        public async Task<List<DoctorDayTimeReqDTO>> GetPhysiotherapyAvailableDayTimeArray(DoctorDayTimeReqDTO obj)
        {
            string query = DoctorDayTimeReqDTO.physiotherapy_day_time_select();
            var data = (await _dp.SelectQuery<DoctorDayTimeReqDTO>(query, obj, Ecom_db)).ToList();
            return data;
        }

        //public async Task<ResponseDTO> GetDoctorCurrentAvailableList(GetDoctorCurrentAvailableListReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        query = GetDoctorCurrentAvailableListReqDTO.days_select();
        //        var data = (await _dp.SelectQuery<GetDoctorCurrentAvailableListResDTO>(query, obj, Ecom_db)).ToList();
        //        if (data.Count > 0)
        //        {

        //            foreach (var d in data)
        //            {
        //                obj.available_id = d.available_id;
        //                query = GetDoctorCurrentAvailableListReqDTO.consultation_timings_select();
        //                d.getDoctorTimingListResDTOs = (await _dp.SelectQuery<GetDoctorCurrentAvailableTimingListResDTO>(query, obj, Ecom_db)).ToList();
        //            }
        //        }
        //        return new ResponseDTO(data);
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}
        public async Task<ResponseDTO> GetDoctorCurrentAvailableList(GetDoctorCurrentAvailableListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.clinic_id == null || obj.clinic_id == 0)
                    obj.clinic_id = null;

                query = GetDoctorCurrentAvailableListReqDTO.days_select();
                var data = (await _dp.SelectQuery<GetDoctorCurrentAvailableListResDTO>(query, obj, Ecom_db)).ToList();

                if (data.Count > 0)
                {
                    foreach (var d in data)
                    {

                        query = GetDoctorCurrentAvailableListReqDTO.consultation_timings_select();
                        obj.available_id = d.available_id;
                        d.getDoctorTimingListResDTOs = (await _dp.SelectQuery<GetDoctorCurrentAvailableTimingListResDTO>(
                            query, obj, Ecom_db)).ToList();


                        query = GetDoctorCurrentAvailableListReqDTO.physiotherapy_timings_select();
                        obj.physiotherapy_available_id = d.physiotherapy_available_id;
                        d.getPhysiotherapyTimingListResDTOs = (await _dp.SelectQuery<GetPhysiotherapyTimingListResDTO>(
                            query, obj, Ecom_db)).ToList();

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
        public async Task<ResponseDTO> UpdateDoctorAvailableTime(UpdateDoctorAvailableTimeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            bool isPhysio = obj.IsPhysio;

            try
            {

                bool isNew = isPhysio
                    ? (obj.physiotherapy_available_id == null || obj.physiotherapy_available_id == 0)
                    : (obj.available_id == null || obj.available_id == 0);

                if (isNew)
                {
                    if (isPhysio)
                    {

                        query = UpdateDoctorAvailableTimeReqDTO.physio_available_select();
                        obj.physiotherapy_available_id = (await _dp.SelectQuery<long>(query, obj, Ecom_db)).FirstOrDefault();

                        if (obj.physiotherapy_available_id == 0)
                        {

                            query = UpdateDoctorAvailableTimeReqDTO.physio_available_insert();
                            obj.physiotherapy_available_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                        }
                        else
                        {

                            await _dp.Execute(UpdateDoctorAvailableTimeReqDTO.physio_available_update(), obj, Ecom_db);
                        }

                        if (obj.physiotherapy_available_id != null && obj.physiotherapy_available_id != 0)
                        {
                            query = UpdateDoctorAvailableTimeReqDTO.physio_day_time_update();
                            int changed = await _dp.Execute(query, obj, Ecom_db);
                            if (changed == 0)
                            {
                                if (obj.clinic_id == 0)
                                    obj.clinic_id = null;

                                query = UpdateDoctorAvailableTimeReqDTO.physio_day_time_insert();
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                        }
                    }
                    else
                    {

                        query = UpdateDoctorAvailableTimeReqDTO.doctor_available_select();
                        obj.available_id = (await _dp.SelectQuery<long>(query, obj, Ecom_db)).FirstOrDefault();

                        if (obj.available_id == 0)
                        {

                            query = UpdateDoctorAvailableTimeReqDTO.doctor_available_insert();
                            obj.available_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                        }
                        else
                        {

                            await _dp.Execute(UpdateDoctorAvailableTimeReqDTO.doctor_available_update(), obj, Ecom_db);
                        }

                        if (obj.available_id != null && obj.available_id != 0)
                        {
                            query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_update();
                            int changed = await _dp.Execute(query, obj, Ecom_db);
                            if (changed == 0)
                            {
                                if (obj.clinic_id == 0)
                                    obj.clinic_id = null;

                                query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_insert();
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                        }
                    }
                }

                else
                {
                    if (obj.is_active == false)
                    {
                        query = UpdateDoctorAvailableTimeReqDTO.days_select();
                        obj.day_type = (await _dp.SelectQuery<string>(query, obj, Ecom_db)).FirstOrDefault();

                        if (obj.day_type != null)
                        {
                            if (DateTime.Now.ToString("ddd") == obj.day_type)
                                obj.booking_datetime = DateTime.Now;
                            else if (DateTime.Today.AddDays(1).ToString("ddd") == obj.day_type)
                                obj.booking_datetime = DateTime.Today.AddDays(1);

                            if (obj.booking_datetime != null)
                            {
                                query = isPhysio
                                    ? UpdateDoctorAvailableTimeReqDTO.physio_booking_select()
                                    : UpdateDoctorAvailableTimeReqDTO.consultation_bookings_select();

                                int consult_type_id = (await _dp.SelectQuery<int>(query, obj, Ecom_db)).FirstOrDefault();

                                if (consult_type_id != 0)
                                {
                                    return consult_type_id switch
                                    {
                                        1 => new ResponseDTO(false, "You have an online appointment, so this slot cannot be revoked."),
                                        2 => new ResponseDTO(false, "You have a clinic appointment, so this slot cannot be revoked."),
                                        3 => new ResponseDTO(false, "You have a home visit appointment, so this slot cannot be revoked."),
                                        4 => new ResponseDTO(false, "You have a clinic appointment, so this slot cannot be revoked."),
                                        _ => new ResponseDTO(false, "You have an appointment, so this slot cannot be revoked.")
                                    };
                                }
                            }
                        }
                    }

                    if (isPhysio)
                    {
                        query = UpdateDoctorAvailableTimeReqDTO.physio_day_time_update();
                        int changed = await _dp.Execute(query, obj, Ecom_db);
                        if (changed == 0)
                        {

                            if (obj.clinic_id == 0)
                                obj.clinic_id = null;

                            query = UpdateDoctorAvailableTimeReqDTO.physio_day_time_insert();
                            await _dp.Execute(query, obj, Ecom_db);
                        }
                    }
                    else
                    {
                        query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_update();
                        int changed = await _dp.Execute(query, obj, Ecom_db);
                        if (changed == 0)
                        {

                            if (obj.clinic_id == 0)
                                obj.clinic_id = null;

                            query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_insert();
                            await _dp.Execute(query, obj, Ecom_db);
                        }
                    }
                }


                if (isPhysio)
                {
                    query = $@"SELECT b.clinic_id 
                FROM {Tbl.physiotheraphy_available} AS a
                LEFT JOIN {Tbl.physiotherapy_day_time} AS b
                    ON a.physiotherapy_available_id = b.physiotherapy_available_id 
                   AND b.is_active = 1
                WHERE a.doctors_id = @doctors_id
                  AND a.is_active = 1
                  AND b.clinic_id IS NOT NULL
                  AND b.clinic_id != 0
                GROUP BY b.clinic_id";

                    var data = (await _dp.SelectQuery<long?>(query, new { doctors_id = obj.doctors_id }, Ecom_db)).ToList();

                    if (data != null && data.Count > 0)
                    {
                        var clinic_id = string.Join(",", data);

                        query = $@"DELETE {Tbl.clinic_physiotherapy}
                    WHERE doctors_id = @doctors_id
                      AND clinic_id NOT IN (SELECT value FROM STRING_SPLIT(@clinic_id, ','))";
                        await _dp.Execute(query, new { doctors_id = obj.doctors_id, clinic_id }, Ecom_db);

                        foreach (var item_clinic_id in data)
                        {
                            if (item_clinic_id == null || item_clinic_id == 0) continue;
                            obj.clinic_id = item_clinic_id.Value;

                            query = $@"UPDATE {Tbl.clinic_physiotherapy}
                        SET is_active = 1
                        WHERE doctors_id = @doctors_id 
                          AND clinic_id = @clinic_id";
                            int updated = await _dp.Execute(query, obj, Ecom_db);

                            if (updated == 0)
                            {
                                query = $@"INSERT INTO {Tbl.clinic_physiotherapy} 
                               (clinic_id, doctors_id, is_active)
                           VALUES(@clinic_id, @doctors_id, 1)";
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                        }
                    }
                    else
                    {
                        query = $@"DELETE {Tbl.clinic_physiotherapy} WHERE doctors_id = @doctors_id";
                        await _dp.Execute(query, new { doctors_id = obj.doctors_id }, Ecom_db);
                    }
                }
                else
                {
                    query = $@"SELECT b.clinic_id 
                FROM {Tbl.doctor_available} AS a
                LEFT JOIN {Tbl.doctor_day_time} AS b
                    ON a.available_id = b.available_id 
                   AND b.is_active = 1
                WHERE a.doctors_id = @doctors_id
                  AND a.is_active = 1
                  AND b.clinic_id IS NOT NULL
                  AND b.clinic_id != 0
                GROUP BY b.clinic_id";

                    var data = (await _dp.SelectQuery<long?>(query, new { doctors_id = obj.doctors_id }, Ecom_db)).ToList();

                    if (data != null && data.Count > 0)
                    {
                        var clinic_id = string.Join(",", data);

                        query = $@"DELETE {Tbl.clinic_doctor}
                    WHERE doctors_id = @doctors_id
                      AND clinic_id NOT IN (SELECT value FROM STRING_SPLIT(@clinic_id, ','))";
                        await _dp.Execute(query, new { doctors_id = obj.doctors_id, clinic_id }, Ecom_db);

                        foreach (var item_clinic_id in data)
                        {
                            if (item_clinic_id == null || item_clinic_id == 0) continue;
                            obj.clinic_id = item_clinic_id.Value;

                            query = $@"UPDATE {Tbl.clinic_doctor}
                        SET is_active = 1
                        WHERE doctors_id = @doctors_id 
                          AND clinic_id = @clinic_id";
                            int updated = await _dp.Execute(query, obj, Ecom_db);

                            if (updated == 0)
                            {
                                query = $@"INSERT INTO {Tbl.clinic_doctor} 
                               (clinic_id, doctors_id, is_active)
                           VALUES(@clinic_id, @doctors_id, 1)";
                                await _dp.Execute(query, obj, Ecom_db);
                            }
                        }
                    }
                    else
                    {
                        query = $@"DELETE {Tbl.clinic_doctor} WHERE doctors_id = @doctors_id";
                        await _dp.Execute(query, new { doctors_id = obj.doctors_id }, Ecom_db);
                    }
                }

                return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        //public async Task<ResponseDTO> UpdateDoctorAvailableTime(UpdateDoctorAvailableTimeReqDTO obj)
        //{
        //    ErrorMessage = string.Empty;
        //    string query = string.Empty;
        //    try
        //    {
        //        if (obj.available_id == null)
        //        {
        //            query = UpdateDoctorAvailableTimeReqDTO.doctor_available_select();
        //            obj.available_id = (await _dp.SelectQuery<long>(query, obj, Ecom_db)).FirstOrDefault();


        //            if (obj.available_id == 0)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.doctor_available_insert();
        //                obj.available_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
        //            }
        //            else
        //            {
        //                await _dp.Execute(UpdateDoctorAvailableTimeReqDTO.doctor_available_update(), obj, Ecom_db);
        //            }

        //            if (obj.available_id != null)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_update();
        //                int changed = await _dp.Execute(query, obj, Ecom_db);
        //                if (changed == 0)
        //                {
        //                    query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_insert();
        //                    await _dp.Execute(query, obj, Ecom_db);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            //try to revoke the slot today and tommarrow
        //            if (obj.is_active == false)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.days_select();

        //                obj.day_type = (await _dp.SelectQuery<string>(query, obj, Ecom_db)).FirstOrDefault();
        //                if (obj.day_type != null)
        //                {
        //                    if (DateTime.Now.ToString("ddd") == obj.day_type)
        //                    {
        //                        obj.booking_datetime = DateTime.Now;
        //                    }
        //                    else if (DateTime.Today.AddDays(1).ToString("ddd") == obj.day_type)
        //                    {
        //                        obj.booking_datetime = DateTime.Today.AddDays(1);
        //                    }

        //                    if (obj.booking_datetime != null)
        //                    {
        //                        query = UpdateDoctorAvailableTimeReqDTO.consultation_bookings_select();
        //                        int consult_type_id = (await _dp.SelectQuery<int>(query, obj, Ecom_db)).FirstOrDefault();
        //                        if (consult_type_id != 0)
        //                        {
        //                            if (consult_type_id == 1)
        //                            {
        //                                return new ResponseDTO(false, "You have an online appointment, so this slot cannot be revoked.");
        //                            }
        //                            else if (consult_type_id == 2)
        //                            {
        //                                return new ResponseDTO(false, "You have a clinic appointment, so this slot cannot be revoked.");
        //                            }
        //                            else
        //                            {
        //                                return new ResponseDTO(false, "You have an appointment, so this slot cannot be revoked.");
        //                            }
        //                        }
        //                    }
        //                }
        //            }

        //            query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_update();
        //            int changed = await _dp.Execute(query, obj, Ecom_db);
        //            if (changed == 0)
        //            {
        //                query = UpdateDoctorAvailableTimeReqDTO.doctor_day_time_insert();
        //                await _dp.Execute(query, obj, Ecom_db);
        //            }
        //        }



        //        // Update and assign the clinic

        //        query = $@"SELECT clinic_id 
        //                    FROM {Tbl.doctor_available} as a
        //                    LEFT JOIN {Tbl.doctor_day_time} as b
        //                    ON a.available_id = b.available_id AND b.is_active = 1
        //                    WHERE a.doctors_id = @doctors_id
        //                    and a.consult_type_id = 2
        //                    and a.is_active = 1
        //                    GROUP BY clinic_id;";

        //        var data = (await _dp.SelectQuery<long?>(query, new { doctors_id = obj.doctors_id }, Ecom_db)).ToList();

        //        if (data != null && data.Count > 0)
        //        {
        //            query = $@"DELETE {Tbl.clinic_doctor}
        //                        WHERE doctors_id = @doctors_id 
        //                        AND clinic_id NOT IN (SELECT value FROM STRING_SPLIT(@clinic_id, ','));";

        //            var clinic_id = string.Join(",", data);
        //            await _dp.Execute(query, new { doctors_id = obj.doctors_id, clinic_id = clinic_id }, Ecom_db);

        //            foreach (var item_clinic_id in data)
        //            {
        //                if (item_clinic_id == null) continue;

        //                obj.clinic_id = item_clinic_id;
        //                query = $@"UPDATE {Tbl.clinic_doctor}
        //                            SET is_active = 1
        //                            WHERE doctors_id = @doctors_id
        //                            AND clinic_id = @clinic_id;";
        //                int updated = await _dp.Execute(query, obj, Ecom_db);
        //                if(updated == 0)
        //                {
        //                    query = $@"INSERT INTO {Tbl.clinic_doctor}
        //                            (clinic_id, doctors_id)
        //                            VALUES(@clinic_id, @doctors_id)";
        //                    await _dp.Execute(query, obj, Ecom_db);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            query = $@"DELETE tbl_clinic_doctor
        //                        WHERE doctors_id = @doctors_id;";

        //            await _dp.Execute(query, new { doctors_id = obj.doctors_id }, Ecom_db);
        //        }





        //            return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
        //    }
        //    catch (Exception ex)
        //    {
        //        CommonFunctions.ILoging(obj, ex.ToString());
        //        ErrorMessage = ResponseMessage.Please_Try_Again;
        //    }
        //    return new ResponseDTO(false, ErrorMessage);
        //}

        public async Task<ResponseDTO> DoctorLogin(DoctorLoginReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (!Validation.IsPhone(obj.phone_no) && !Validation.IsEmail(obj.phone_no)) return new ResponseDTO(false, ResponseMessage.Invalid_phone_no);

                query = DoctorLoginReqDTO.doctors_select();
                var data = (await _dp.SelectQuery<DoctorLoginResDTO>(query, obj, Ecom_db)).FirstOrDefault();
                if (data == null) return new ResponseDTO(false, ResponseMessage.Access_Denied);

                if (obj.otp == null || obj.otp == 0)
                {
                    obj.otp = CommonFunctions.GenerateOtp(6);
                    //For the Playstore console Demo Login purpuse we use common number
                    if (obj.phone_no == "8056661324") obj.otp = 123456;

                    #region send Otp to sms and email
                    if (obj.phone_no != "8056661324")
                    {
                        ChcOtpForLoggingReqDTO otpObj = new ChcOtpForLoggingReqDTO();
                        otpObj.phone_no = obj.phone_no;
                        otpObj.otp = obj.otp;

                        await _qikberrychatService.Chc_Otp_For_Logging(otpObj);
                    }
                    #endregion

                    query = DoctorLoginReqDTO.doctors_insert();
                    int a = await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.OTP_sended : ResponseMessage.Failed);
                }
                else
                {
                    if (obj.otp != data.otp) return new ResponseDTO(false, ResponseMessage.Invalid_OTP);
                    else
                    {
                        if (data.expiry_datetime < DateTime.Now)
                        {
                            return new ResponseDTO(false, ResponseMessage.OTP_is_Expiry);
                        }
                        else
                        {
                            return new ResponseDTO(data);
                        }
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

        public async Task<ResponseDTO> TapToOnlineOffline(TapToOnlineOfflineReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.location_latitude == null || obj.location_longitude == null || obj.location_latitude == "" || obj.location_longitude == "")
                {
                    return new ResponseDTO(false, "Please Turn On location");
                }

                if (obj.doctors_id == 0) return new ResponseDTO(false, "Invalid Doctor Id");

                if (!(await _dp.SelectQuery<dynamic>(TapToOnlineOfflineReqDTO.doctors_select(), obj, Ecom_db)).Any())
                {
                    return new ResponseDTO(false, "Access Denied");
                }

                query = TapToOnlineOfflineReqDTO.doctors_update();
                await _dp.Execute(query, obj, Ecom_db);

                query = TapToOnlineOfflineReqDTO.doctors_available_tranc_insert();
                await _dp.Execute(query, obj, Ecom_db);

                return new ResponseDTO(true, "");

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetUpComingAppointmentList(GetUpComingAppointmentListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetUpComingAppointmentListReqDTO.consultation_bookings_select();
                var data = (await _dp.SelectQuery<GetUpComingAppointmentListReqDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> GetPastAppointmentList(GetPastAppointmentListReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetPastAppointmentListReqDTO.consultation_bookings_select();
                var data = (await _dp.SelectQuery<GetPastAppointmentListResDTO>(query, obj, Ecom_db)).ToList();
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
