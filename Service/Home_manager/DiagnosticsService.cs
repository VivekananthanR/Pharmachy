using chc_pharma_API.Common;
using chc_pharma_API.DTO.ReqDTO;
using chc_pharma_API.DTO.ResDTO;
using chc_pharma_API.IService.IConsultation_manager;
using chc_pharma_API.IService.IDapper;
using chc_pharma_API.IService.IHome_manager;
using chc_pharma_API.IService.IToken;
using System.Net;
using System.Net.Mail;
using App = chc_pharma_API.Common.AppSettingConstantVariables;

namespace chc_pharma_API.Service.Home_manager
{
    public class DiagnosticsService : IDiagnosticsService
    {
        private readonly IDapperSqlService _dp;
        private readonly IConfiguration _config;
        private readonly ITokenService _tokenService;
        private readonly IConsultationService _consultationService;
        private readonly IHttpClientFactory _httpClientFactory;
        public string ErrorMessage = string.Empty;
        public string EMR_db = CommonFunctions.GetConnectionString("emr");
        public string Ecom_db = CommonFunctions.GetConnectionString("ecom");

        public DiagnosticsService(IDapperSqlService dp, IConfiguration config, ITokenService tokenService, IConsultationService consultationService, IHttpClientFactory httpClientFactory)
        {
            _dp = dp;
            _config = config;
            _tokenService = tokenService;
            _consultationService = consultationService;
            _httpClientFactory = httpClientFactory;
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
                        var newFileName = item.img_name + extension;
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

                long diagnostics_id = await _dp.ExecuteAndGetId(query, obj, Ecom_db);

                if (diagnostics_id >= 0)
                {
                    query = DiagnosticsBookingReqDTO.select_diagnostics_booking_details();
                    var bookingDetails = (await _dp.SelectQuery<DiagnosticsBookingResDTO>(query, new { diagnostics_booking_id = diagnostics_id }, Ecom_db)).FirstOrDefault();

                    if (bookingDetails != null)
                    {
                        _ = SendHomeDiagnosticsBookingNotifications(bookingDetails);
                    }
                }

                return new ResponseDTO(diagnostics_id > 0, diagnostics_id > 0 ? (obj.diagnostics_booking_id == 0 ? ResponseMessage.Booked : ResponseMessage.Updated_Successfully) : ResponseMessage.Failed);

            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
                ErrorMessage = ResponseMessage.Please_Try_Again;
            }

            return new ResponseDTO(false, ErrorMessage);
        }

        private async Task SendHomeDiagnosticsBookingNotifications(DiagnosticsBookingResDTO obj)
        {
            try
            {
                var smtpHost = _config["CareersEmailSettings:Host"];
                var smtpPort = int.Parse(_config["CareersEmailSettings:Port"]);
                var smtpUser = _config["CareersEmailSettings:Username"];
                var smtpPass = _config["CareersEmailSettings:Password"];
                var smtpManager = _config["PHPDiagnosticsAPI:ManagerEmail"];
                var smtpCCMails = _config.GetSection("PHPDiagnosticsAPI:CCEmails").Get<string[]>();

                using var smtpClient = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUser, smtpPass),
                    EnableSsl = true
                };
                var managerMail = new MailMessage
                {
                    From = new MailAddress(smtpUser, "CHC Pharmacy - Home Diagnostics Booking"),
                    Subject = $"New Home Diagnostics Booking - {obj.title} | {obj.patient_name} | {obj.city}",
                    IsBodyHtml = true,
                    Body = BuildManagerEmailBody(obj)
                };

                managerMail.To.Add(smtpManager);

                if (smtpCCMails != null)
                {
                    foreach (var mail in smtpCCMails)
                    {
                        managerMail.CC.Add(mail);
                    }
                }


                await smtpClient.SendMailAsync(managerMail);

                using var client = _httpClientFactory.CreateClient();

                using var formData = new MultipartFormDataContent
                    {
                        {new StringContent(obj.patient_phone_no),"mobile" },
                        {new StringContent(obj.patient_name),"var1" },
                        {new StringContent(obj.title),"var2" },
                        {new StringContent($"{obj.title} Brochure"), "var3"},
                        {new StringContent("https://www.youtube.com/watch?v=74x1CC-6vng"), "var4" },
                        {new StringContent("Thank You!"), "var5" },
                    };

                var response = await client.PostAsync(_config["PHPDiagnosticsAPI:WhatsappAPI"], formData);

                await response.Content.ReadAsStringAsync();
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(obj, ex.ToString());
            }
        }

        private string BuildManagerEmailBody(DiagnosticsBookingResDTO obj)
        {
            return $@"<!DOCTYPE html>
                        <html lang=""en"">
                        <head>
                            <meta charset=""UTF-8"">
                            <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
                            <title>Home Diagnostics Booking</title>
                        </head>
                        <body style=""margin:0;padding:0;font-family:Arial,Helvetica,sans-serif;background-color:#f4f4f4;"">
                            <table width=""100%"" cellpadding=""0"" cellspacing=""0"" style=""background-color:#f4f4f4;padding:20px 0;"">
                                <tr>
                                    <td align=""center"">
                                        <table width=""600"" cellpadding=""0"" cellspacing=""0"" style=""background:#ffffff;border-radius:8px;"">

                                            <tr>
                                                <td style=""padding:30px;text-align:center;border-bottom:3px solid #2c7da0;"">
                                                    <img src=""https://chcpharmacy.com/assets/images/logos/Pharmacy_logo.svg"" width=""180"" />
                                                    <h2 style=""color:#2c7da0;"">New Home Diagnostics Booking</h2>
                                                    <p>A new home diagnostics booking has been received.</p>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td style=""padding:30px;"">
                                                    <table width=""100%"" cellpadding=""8"" cellspacing=""0"">

                                                        <tr>
                                                            <td width=""35%"" style=""border-bottom:1px solid #eee;"">
                                                                <strong>Patient Name</strong>
                                                            </td>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                {obj.patient_name}
                                                            </td>
                                                        </tr>

                                                         <tr>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                <strong>Test Name</strong>
                                                            </td>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                {obj.title}
                                                            </td>
                                                        </tr>
                                                       <tr>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                <strong>Consultation Date & Time</strong>
                                                            </td>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                {obj.booking_datetime.ToString("dd-MM-yyyy")} {DateTime.Today.Add(obj.consultation_time).ToString("hh:mm tt")}
                                                            </td>
                                                        </tr>
                                                        <tr>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                <strong>Phone Number</strong>
                                                            </td>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                {obj.patient_phone_no}
                                                            </td>
                                                        </tr>

                                                        <tr>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                <strong>City</strong>
                                                            </td>
                                                            <td style=""border-bottom:1px solid #eee;"">
                                                                {obj.city}
                                                            </td>
                                                        </tr>


                                                    </table>
                                                </td>
                                            </tr>

                                            <tr>
                                                <td style=""padding:20px;background:#2c7da0;color:#fff;text-align:center;font-size:13px;"">
                                                    CHC Pharmacy - Home Diagnostics Booking Notification
                                                </td>
                                            </tr>

                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </body>
                        </html>";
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
                    foreach (var item in data)
                    {
                        item.consultdation_time = (await _consultationService.GetTimes()).Where(x => x.consultation_timings_id == item.consultation_timings_id).Select(x => x.consultation_time).FirstOrDefault();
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
