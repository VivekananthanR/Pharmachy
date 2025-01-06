using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IToken;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Consultation_manager
{
    public class ConsultationService : IConsultationService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");

        public ConsultationService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            EMR_db = CommonFunctions.GetConnectionString("emr");
        }


        public async Task<ResponseDTO> AddDays(AddDaysReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.day_id == 0) query = AddDaysReqDTO.tbl_days_insert(obj);
                else query = AddDaysReqDTO.tbl_days_update(obj);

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

        public async Task<ResponseDTO> GetDaysList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddDaysReqDTO.tbl_days_select();
                var data = await _dp.SelectQuery<dynamic>(query, connectionString: _config[App.Conn]);
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> RemoveDays(AddDaysReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddDaysReqDTO.tbl_days_delete(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Updated_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdateTime(AddandUpdateTimeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.consultation_timings_id == 0) query = AddandUpdateTimeReqDTO.consultation_timings_insert(obj);
                else query = AddandUpdateTimeReqDTO.consultation_timings_update(obj);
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

        public async Task<ResponseDTO> GetTimeList()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
              
                var data = await GetTimes();
                return new ResponseDTO(data);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<AddandUpdateTimeReqDTO>>GetTimes()
        {
            string query = AddandUpdateTimeReqDTO.consultation_timings_select();
            var data = (await _dp.SelectQuery<AddandUpdateTimeReqDTO>(query, connectionString: _config[App.Conn])).ToList();
            return data;
        }

        public async Task<ResponseDTO> RemoveTime(AddandUpdateTimeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddandUpdateTimeReqDTO.consultation_timings_delete(obj);
                int c = await _dp.Execute(query, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Updated_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> AddandUpdateConsultType(AddandUpdateConsultTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.consult_type_id == 0) query = AddandUpdateConsultTypeReqDTO.consult_type_insert();
                else query = AddandUpdateConsultTypeReqDTO.consult_type_update();

                var parameters = new
                {
                    Consult_type_id = obj.consult_type_id,
                    Constult_type = obj.constult_type
                };

                int c = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Saved_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<ResponseDTO> GetConsultType()
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await GetConsultTypeArray());
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging("", ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<List<AddandUpdateConsultTypeReqDTO>> GetConsultTypeArray()
        {
            string query = AddandUpdateConsultTypeReqDTO.consult_type_select();
            var data = (await _dp.SelectQuery<AddandUpdateConsultTypeReqDTO>(query, connectionString: _config[App.Conn])).ToList();
            return data;
        }

        public async Task<ResponseDTO> RemoveConsultType(AddandUpdateConsultTypeReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = AddandUpdateConsultTypeReqDTO.consult_type_delete();

                var parameters = new
                {
                    Consult_type_id = obj.consult_type_id,
                    Is_active = (obj.is_active ? 1 : 0)
                };

                int c = await _dp.Execute(query, parameters, connectionString: _config[App.Conn]);
                return c > 0 ? new ResponseDTO(true, ResponseMessage.Remove_Successfully) : new ResponseDTO(false, ResponseMessage.Failed);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }



        #region ERM

        public async Task<ResponseDTO> ERMBookAppointment(Book_appointmentReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.appointment_id == 0) query = Book_appointmentReqDTO.EMR_book_appointment_insert();
                else query = Book_appointmentReqDTO.EMR_book_appointment_update();
                int c = 0;
                if (obj.appointment_id == 0) c = await _dp.ExecuteAndGetId(query, obj, EMR_db);
                else c = await _dp.Execute(query, obj, EMR_db);

                if (c > 0)
                {
                    if (obj.appointment_id == 0 && obj.appointmentDate.Count > 0)
                    {
                        if (obj.appointmentDate[0].appointment_date != null)
                        {
                            obj.appointmentDate[0].appointment_id = c;
                            await ReschedualAppointment(obj.appointmentDate[0]);
                        }
                    }

                    return new ResponseDTO(true, (obj.appointment_id == 0 ? ResponseMessage.Saved_Successfully : ResponseMessage.Updated_Successfully));
                }
                else
                {
                    return new ResponseDTO(false, ResponseMessage.Failed);
                }

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> ERMReschedulAppointment(AppointmentDateReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (await ReschedualAppointment(obj) > 0)
                {
                    return new ResponseDTO(true, ResponseMessage.Updated_Successfully);
                }
                else
                {
                    return new ResponseDTO(false, ResponseMessage.Failed);
                }
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }
            return new ResponseDTO(false, ErrorMessage);
        }

        public async Task<int> ReschedualAppointment(AppointmentDateReqDTO obj)
        {
            string query = AppointmentDateReqDTO.EMR_appointment_date_insert();
            return await _dp.Execute(query, obj, EMR_db);
        }


        #endregion
    }
}
