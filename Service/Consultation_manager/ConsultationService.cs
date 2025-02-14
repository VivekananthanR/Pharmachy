using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IPayment_manager;
using chc_pharma_API.IService.IToken;
using System.IO;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Consultation_manager
{
    public class ConsultationService : IConsultationService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        public string ErrorMessage = string.Empty;
        private readonly IPaymentService _paymentService;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public ConsultationService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IPaymentService paymentService)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _paymentService = paymentService;

            EMR_db = CommonFunctions.GetConnectionString("emr");
            Ecom_db = CommonFunctions.GetConnectionString("ecom");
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

        public async Task<List<AddandUpdateTimeReqDTO>> GetTimes()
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




        public async Task<ResponseDTO> BookConsultation(ConsultationBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                int changed = 0;
                if (obj.consultation_bookings_id == 0)
                {
                    query = ConsultationBookingReqDTO.consultation_bookings_insert();
                    obj.consultation_bookings_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                    changed = obj.consultation_bookings_id > 0 ? 1:0;
                }
                else
                {
                    query = ConsultationBookingReqDTO.consultation_bookings_update();
                    changed = await _dp.Execute(query, obj, Ecom_db);
                }

                if (obj.transaction_id != null && obj.transaction_id != "")
                {
                    //var data = await _paymentService.GetPaymentDetailsFromRazorpay(obj.transaction_id);
                    //obj.payment_method = data?.Method;

                    PaymentReqDTO paymentReqDTO = new PaymentReqDTO();
                    paymentReqDTO.consultation_bookings_id = obj.consultation_bookings_id;
                    paymentReqDTO.doctors_id = obj.doctors_id;
                    paymentReqDTO.patient_id = obj.patient_id;
                    paymentReqDTO.payment_method = obj.payment_method;
                    paymentReqDTO.payment_datetime = obj.payment_datetime;
                    paymentReqDTO.payment_status = obj.payment_status;
                    paymentReqDTO.transaction_id = obj.transaction_id;
                    paymentReqDTO.amount = obj.amount;

                    await _paymentService.UpdatePayment(paymentReqDTO);
                    
                }

                return new ResponseDTO(changed > 0, changed > 0 ? ResponseMessage.Booked: ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> BookConsultationList(ConsultationBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO(await BookConsultationArray(obj));
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<List<ConsultationBookingReqDTO>> BookConsultationArray(ConsultationBookingReqDTO obj)
        {
            string query = ConsultationBookingReqDTO.consultation_bookings_select();
            var data = (await _dp.SelectQuery<ConsultationBookingReqDTO>(query, obj, Ecom_db)).ToList();
            return data;
        }

        public async Task<ResponseDTO> BookConsultationObj(ConsultationBookingReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                return new ResponseDTO((await BookConsultationArray(obj)).FirstOrDefault());
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }


        public async Task<ResponseDTO> UploadPrescriptions(PatientPrescriptionReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_prescription_id == 0)
                {
                    query = PatientPrescriptionReqDTO.patient_prescription_insert();
                    obj.patient_prescription_id = await _dp.Execute(query, obj, Ecom_db);
                }
                else
                {
                    query = PatientPrescriptionReqDTO.patient_prescription_update();
                    await _dp.Execute(query, obj, Ecom_db);
                }

                if (obj.patient_prescription_id != 0)
                {
                    if (obj.fileList == null || obj.fileList.Count() == 0)
                    {
                        return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);
                    }

                    foreach (var item in obj.fileList)
                    {
                        item.patient_prescription_id = obj.patient_prescription_id;
                        query = PrescriptionImgReqDTO.prescription_img_insert();
                        item.prescription_img_id = await _dp.Execute(query, obj, Ecom_db);

                        if (Validation.FileValidation(item.file) != null)
                        {
                            return new ResponseDTO(false, Validation.FileValidation(item.file));
                        }

                        var extension = Path.GetExtension(item.file.FileName).ToLowerInvariant();
                        var newFileName = obj.patient_prescription_id + "_" + item.prescription_img_id + extension;
                        var folderPath = CommonFunctions.FolderPath("file\\Prescription");
                        item.presciption_file = await CommonFunctions.InsertImage(item.file, folderPath, newFileName);

                        if (item.presciption_file == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                        query = PrescriptionImgReqDTO.file_update();
                        await _dp.Execute(query, item, Ecom_db);
                        return new ResponseDTO(true, ResponseMessage.File_Uploaded);
                    }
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

        public async Task<ResponseDTO> UploadPrescription(PatientPrescription obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                if (obj.patient_prescription_id == 0)
                {
                    query = PatientPrescriptionReqDTO.patient_prescription_insert();
                    obj.patient_prescription_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);
                }
                else
                {
                    query = PatientPrescriptionReqDTO.patient_prescription_update();
                    await _dp.Execute(query, obj, Ecom_db);
                }

                if (obj.patient_prescription_id != 0)
                {
                    query = PrescriptionImgReqDTO.prescription_img_insert();
                    obj.prescription_img_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                    if (Validation.FileValidation(obj.file) != null)
                    {
                        return new ResponseDTO(false, Validation.FileValidation(obj.file));
                    }

                    var extension = Path.GetExtension(obj.file.FileName).ToLowerInvariant();
                    var newFileName = obj.patient_prescription_id + "_" + obj.prescription_img_id + extension;
                    var folderPath = CommonFunctions.FolderPath("file\\Prescription");


                    var path = await CommonFunctions.InsertImage(obj.file, folderPath, newFileName);
                    obj.presciption_file = path.Replace(Directory.GetCurrentDirectory() + "\\", "");

                    if (obj.presciption_file == "Image not Uploaded") return new ResponseDTO(false, ResponseMessage.File_Not_Uploaded);

                    query = PrescriptionImgReqDTO.file_update();
                    await _dp.Execute(query, obj, Ecom_db);
                    return new ResponseDTO(true, ResponseMessage.File_Uploaded);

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

        public async Task<ResponseDTO> UploadPrescriptionsList(PatientPrescriptionReqDTO obj)
        {
            ErrorMessage = string.Empty;
            string query = string.Empty;
            try
            {
                query = PatientPrescriptionReqDTO.patient_prescription_select();
                var data = (await _dp.SelectQuery<PatientPrescriptionReqDTO>(query, obj, Ecom_db));
                if (data != null && data.Count() > 0)
                {
                    foreach (var item in data)
                    {
                        var parameter = new
                        {
                            patient_prescription_id = item.patient_prescription_id,
                            prescription_img_id = 0
                        };
                        query = PrescriptionImgReqDTO.prescription_img_select();
                        item.fileList = (await _dp.SelectQuery<PrescriptionImgReqDTO>(query, parameter, Ecom_db)).ToList();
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
                if (obj.appointment_id == 0)
                {
                    c = await _dp.ExecuteAndGetId(query, obj, EMR_db);
                }
                else c = await _dp.Execute(query, obj, EMR_db);

                if (c > 0)
                {
                    if (obj.appointment_id == 0 && obj.appointmentDate.Count > 0)
                    {
                        if (obj.appointmentDate[0].appointment_date != null)
                        {
                            obj.appointmentDate[0].appointment_id = c;
                            obj.appointment_id = c;
                            await ReschedualAppointment(obj.appointmentDate[0]);


                            if(obj.payed_amount == obj.total_amount)
                            {
                                await _dp.Execute(Book_appointmentReqDTO.EMR_appointment_date_UpdatePayementStatus(), obj, EMR_db);
                            }
                        }
                    }

                    return new ResponseDTO(true, ResponseMessage.Booked);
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
