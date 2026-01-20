using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.ICommon_manager;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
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
            string ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.physiotherapy_specialty_type_id == 0)
                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_mast_insert(obj);
                else
                    query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_type_mast_update(obj);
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

        public async Task<ResponseDTO> PhysiotheraphyUploadImgSpecialityType(UploadImgReqDTO obj)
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
                var folderPath = CommonFunctions.FolderPath("Img\\Physiotherapy\\SpecialityType");
                string path = await CommonFunctions.InsertImage(obj.img_file, folderPath, newFileName);
                if (path == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                query = UploadImgReqDTO.physiotherapy_specialty_type_insert();
                var parameters = new
                {
                    physiotherapy_specialty_type_id  = obj.id,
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


        public async Task<ResponseDTO> RemovePhysiotheraphySpecialityType(long physiotherapy_specialty_type_id)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddUpdate_Physiotheraphy_specialty_typeReqDTO.tbl_physiotherapy_specialty_mast_delete(physiotherapy_specialty_type_id);
                int a = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(a > 0, a > 0 ? ResponseMessage.Remove_Successfully : ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(physiotherapy_specialty_type_id, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


    }
}
