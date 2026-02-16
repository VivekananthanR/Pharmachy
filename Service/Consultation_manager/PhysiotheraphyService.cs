using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
using DocumentFormat.OpenXml.Spreadsheet;
using FirebaseAdmin.Messaging;
using System.Runtime.Intrinsics.Arm;
using System.Text.RegularExpressions;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Consultation_manager
{
    public class PhysiotheraphyService : IPhysiotheraphyService
    {
            
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        private readonly IQikberrychatService _qikberrychatService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public PhysiotheraphyService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IQikberrychatService qikberrychatService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _qikberrychatService = qikberrychatService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
        }


        public async Task<ResponseDTO> AddUpdate_Physiotheraphy_specialty_type(AddUpdate_Physiotheraphy_specialty_typeReqDTO obj)
        {
            string query = string.Empty;
            ErrorMessage = string.Empty;
            try
            {

                if (obj == null)
                    return new ResponseDTO(false, "Invalid request");

                long specialtyId;

                if (string.IsNullOrWhiteSpace(obj.specialty_type))
                    return new ResponseDTO(false, "Specialty type is required");

                if (obj.physiotherapy_specialty_type_id == null || obj.physiotherapy_specialty_type_id == 0)
                {

                    obj.gu_id = Guid.NewGuid();

                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_mast_insert();
                    specialtyId = await _dp.ExecuteAndGetId(
                        query,
                        obj,
                        Ecom_db);

                    if (specialtyId <= 0)
                        return new ResponseDTO(false, ResponseMessage.Failed);

                    obj.physiotherapy_specialty_type_id = specialtyId;
                    ErrorMessage = ResponseMessage.Saved_Successfully;
                }
                else
                {
                    specialtyId = obj.physiotherapy_specialty_type_id.Value;

                    var guidList = await _dp.SelectQuery<Guid>(
                        AddUpdate_Physiotheraphy_specialty_typeReqDTO.physiotherapy_specialty_type_get_guid(),
                        new { physiotherapy_specialty_type_id = specialtyId },
                        Ecom_db);

                    if (!guidList.Any())
                        return new ResponseDTO(false, "GUID not found");

                    obj.gu_id = guidList.First();

                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_mast_update();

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

                    var folderPath = CommonFunctions.FolderPath("Img\\Physiotherapy\\SpecialityType");
                    Directory.CreateDirectory(folderPath);

                    string path = await CommonFunctions.InsertImage(
                        obj.img_name,
                        folderPath,
                        fileName
                    );
                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.physiotherapy_specialty_type_img_insert();
                    int rows = await _dp.Execute(
                         query,
                         new
                         {
                             physiotherapy_specialty_type_id = specialtyId,
                             File_path = path.Replace(
                                 Directory.GetCurrentDirectory() + "\\", "")
                         },
                         Ecom_db
                     );

                    if (rows == 0)
                        return new ResponseDTO(false, "Image path not updated in DB");
                }

                return new ResponseDTO(true, ErrorMessage);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetPhysiotheraphySpecialityType(string specialty_type)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_mast_select(specialty_type);
                var data = (await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn])).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> UpdatePhysiotherapySpecialtyTypePriority(UpdatePhysiotherapySpecialtyTypePriorityReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj?.items == null || obj.items.Count == 0)
                    return new ResponseDTO(false, "Invalid request");

                // 1) Duplicate priority validation (request level)
                if (obj.items.Select(x => x.priority).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Priority duplicate not allowed");

                // 2) Duplicate ID validation (request level)
                if (obj.items.Select(x => x.physiotherapy_specialty_type_id).Distinct().Count() != obj.items.Count)
                    return new ResponseDTO(false, "Duplicate specialty type id not allowed");

                 query = UpdatePhysiotherapySpecialtyTypePriorityReqDTO.temp_priority_reset();
                string updateQuery = UpdatePhysiotherapySpecialtyTypePriorityReqDTO.priority_update();

                // If your _dp has Transaction methods, use Version B below.
                // If not, this will still work but is not fully atomic.

                // (Optional) temp shift to avoid unique index clash
                await _dp.Execute(query, null, Ecom_db);

                foreach (var item in obj.items)
                {
                    await _dp.Execute(updateQuery, new
                    {
                        physiotherapy_specialty_type_id = item.physiotherapy_specialty_type_id,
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
        
        public async Task<ResponseDTO> GetPhysiotheraphySpecialityType_SP(GetPhysiotheraphySpecialityType_SPReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetPhysiotheraphySpecialityType_SPReqDTO.physiotherapy_specialty_type_select(obj);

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


        //Master GetAvailableDoctorPhysiotheraphyList
        public async Task<ResponseDTO> GetAvailableDoctorPhysiotheraphyList(GetAvailableDoctorPhysiotheraphyReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = GetAvailableDoctorPhysiotheraphyReqDTO.physiotherapy_doctors_specialty_type_select();
                var data = (await _dp.SelectQuery<GetAvailableDoctorPhysiotheraphyResDTO>(query, obj, Ecom_db)).ToList();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdatePhysiotheraphyConsultType(AddandUpdatePhysiotheraphyConsultTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.physiotheraphy_consult_type_id == 0)
                    query = AddandUpdatePhysiotheraphyConsultTypeReqDTO.physiotherapy_consult_type_insert();
                else query = AddandUpdatePhysiotheraphyConsultTypeReqDTO.physiotherapy_cosult_type_update();
                var parameter = new
                {
                    physiotheraphy_consult_type_id = obj.physiotheraphy_consult_type_id,
                    physiotheraphy_consult_type = obj.physiotheraphy_consult_type
                };
                int c = await _dp.Execute(query, parameter,  Ecom_db);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Saved_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch(Exception ex) 
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;    
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetPhysiotherapyCounsultType()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;

            try
            {
                return new ResponseDTO(await GetPhysiotherapyCounsultTypeArray());

            }
            catch(Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<AddandUpdatePhysiotheraphyConsultTypeReqDTO>> GetPhysiotherapyCounsultTypeArray()
        {
            string query = AddandUpdatePhysiotheraphyConsultTypeReqDTO.physiotheraphy_consult_type_select();
            var data = (await _dp.SelectQuery<AddandUpdatePhysiotheraphyConsultTypeReqDTO>(query, connectionString: Ecom_db)).ToList();
            return data;
        }

        public async Task<ResponseDTO> RemovePhysiotherapyCounsultType(AddandUpdatePhysiotheraphyConsultTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;    
            try
            {
                 query = AddandUpdatePhysiotheraphyConsultTypeReqDTO.physiotheraphy_consult_type_delete();
                var parameter = new
                {
                    physiotheraphy_consult_type_id = obj.physiotheraphy_consult_type_id,
                    is_active =( obj.is_active ? 1 : 0)
                };
                int c = await _dp.Execute(query, parameter, Ecom_db);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Remove_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch(Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }
    }
}
