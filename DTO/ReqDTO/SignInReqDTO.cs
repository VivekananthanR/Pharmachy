namespace chc_pharma_API.DTO.ReqDTO
{
    public class SignInReqDTO
    {
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string email_id { get; set; }
        public string phone_no { get; set; }
        public char gender { get; set; }
        public DateTime date_of_birth { get; set; }
        public string location_latitude {  get; set; }
        public string location_longitude { get; set; }

        #region Query
        internal static string tbl_patients_insert(SignInReqDTO obj)
        {
            string query = $@"INSERT INTO tbl_patients(patient_name,email_id,phone_no,gender,date_of_birth,location_latitude,location_longitude,notifications,created_datetime,is_active) 
                            VALUES('{obj.patient_name}','{obj.email_id}','{obj.phone_no}','{obj.gender}','{obj.date_of_birth}','{obj.location_latitude}','{obj.location_longitude}',1,GETDATE(),1);";
            return query;

        }
        #endregion
    }

    public class VerifyOtpReqDTO
    {
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public int otp { get; set; }

        #region Query

        internal static string check_no_select(VerifyOtpReqDTO obj)
        {
            string query = $@"SELECT phone_no,email_id FROM tbl_patients WHERE phone_no='{obj.phone_no}' OR email_id='{obj.email_id}';";
            return query;
        }
        internal static string Send_otp_insert(VerifyOtpReqDTO obj)
        {
            string query = $@"INSERT INTO tbl_otp_verification (phone_no,email_id,otp,expiry_datetime,created_datetime)
                            VALUES('{obj.phone_no}','{obj.email_id}',{obj.otp},DATEADD(MINUTE, 3, GETDATE()),GETDATE())";
            return query;
        }

        internal static string verify_otp_select(VerifyOtpReqDTO obj)
        {
            string query = $@"SELECT verify_id,otp,expiry_datetime FROM tbl_otp_verification WHERE phone_no='{obj.phone_no}' AND email_id='{obj.email_id}' AND otp={obj.otp};";
            return query;
        }

        #endregion
    }

    public class PatientLoginReqDTO
    {
        public string phone_no { get; set; }
        public int otp {  get; set; }

        #region   Query
        internal static string tbl_patients_select(PatientLoginReqDTO obj)
        {
            string query = $@"SELECT patient_id,patient_name,profile_img,phone_no,email_id,gender,date_of_birth,notifications,created_datetime,expiry_datetime
                            FROM tbl_patients WHERE (phone_no='{obj.phone_no}' OR email_id='{obj.phone_no}') AND is_active=1";
            if(obj.otp != 0)
            {
                query += $" AND otp={obj.otp}";
            }
            return query;
        }

        internal static string Send_otp_insert(PatientLoginReqDTO obj)
        {            
            string query = $@"UPDATE tbl_patients SET otp={obj.otp},expiry_datetime=DATEADD(MINUTE, 3, GETDATE())
                WHERE phone_no='{obj.phone_no}' OR email_id='{obj.phone_no}';";
            return query;
        }
        #endregion
    }

    public class AddressTypeReqDTO
    {
        public int address_type_id { get; set; }
        public string address_type { get; set; }        

        #region Query
        internal static string tbl_address_type_select()
        {
            string query = "SELECT address_type_id,address_type FROM tbl_address_type WHERE is_active=1;";
            return query;
        }

        #endregion


    }

    public class AddCountryReqDTO
    {
        public int country_id { get; set; }
        public string country_code { get; set; }
        public string country_name { get; set; }

        #region query
        internal static string tbl_country_insert(AddCountryReqDTO obj)
        {
            string query = $"INSERT INTO tbl_country VALUES('{obj.country_name}','{obj.country_code}',DEFAULT);";
            return query;
        }
         internal static string tbl_country_update(int country_id)
        {
            string query = $"UPDATE tbl_country SET is_active=0 WHERE country_id={country_id};";
            return query;
        }
        
        internal static string tbl_country_select(string country_name)
        {
            string query = "SELECT country_id,country_name,code FROM tbl_country WHERE is_active=1";
            if(country_name != null && country_name != "")
            {
                query += $" and country_name like'%{country_name}%'";
            }
            return query;
        }

        #endregion

    }

    public class AddStateReqDTO
    {
        public long state_id { get; set; }

        public int country_id { get; set; }
        public string state { get; set; }

        #region Query
        internal static string tbl_state_insert(AddStateReqDTO obj)
        {
            string query = $"INSERT INTO tbl_state VALUES({obj.country_id},'{obj.state}','',DEFAULT);";
            return query;
        }

        internal static string tbl_state_select(string state_name)
        {
            string query = $"SELECT * FROM tbl_state WHERE is_active=1";
            if(state_name != null && state_name != "")
            {
                query += $"  and state_name like'%{state_name}%'";
            }
            return query;
        }

        #endregion
    }
}
