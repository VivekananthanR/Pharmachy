using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class ClinicReqDTO
    {
        public long clinic_id { get; set; }
        public Guid gu_id { get; set; }
        public string clinic_name { get; set; }
        public string gst_no { get; set; }
        public string incharge_emp_id { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public string phone_no { get; set; }
        public string alt_phone_no { get; set; }
        public string email_id { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string state_id { get; set; }
        public string country_id { get; set; }
        public string postal_code { get; set; }
        public string created_datetime { get; set; }
        public string is_active {  get; set; }

        #region Query

        internal static string clinic_master_select()
        {
            return $@"SELECT 
                    clinic_id,
                    gu_id,
                    clinic_name,
                    gst_no,
                    incharge_emp_id,
                    location_latitude,
                    location_longitude,
                    phone_no,
                    alt_phone_no,
                    email_id,
                    house_no_and_name,
                    street_name,
                    area_name,
                    city,
                    state_id,
                    country_id,
                    postal_code,
                    created_datetime,
                    is_active
                    FROM {Tbl.clinic_master}
                    WHERE (@clinic_id = 0 OR clinic_id = @clinic_id);";
        }

        #endregion
    }


}
