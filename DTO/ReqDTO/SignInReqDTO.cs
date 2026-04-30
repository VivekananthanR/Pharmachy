using chc_pharma_API.Common;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Reflection;
using static System.Net.WebRequestMethods;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class SignUpReqDTO
    {
        public long patient_id { get; set; }
        public long? CustomerCode { get; set; }
        public string patient_name { get; set; }
        public string email_id { get; set; }
        public string phone_no { get; set; }
        public char gender { get; set; }
        public DateTime? date_of_birth { get; set; }
        public int otp { get; set; }

        #region Query
        internal static string tbl_patients_insert()
        {
            string query = $@"INSERT INTO {Tbl.patients} (CustomerCode,patient_name,email_id,phone_no,gender,date_of_birth,notifications,created_datetime,is_active) 
                            VALUES (@CustomerCode,@patient_name,@email_id,@phone_no,@gender,@date_of_birth,1,GETDATE(),1);";
            return query;

        }

        internal static string patients_update()
        {
            return $@"UPDATE {Tbl.patients}
                    SET CustomerCode = @CustomerCode
                    WHERE  phone_no= @phone_no AND is_active =1;";
        }

        #endregion
    }


    public class DeleteAccountReqDTO
    {
        public long patient_id {  get; set; }
        public string? phone_no {  get; set; }
        public int otp { get; set; }


        internal static string patients_delete()
        {
            return $@"Update {Tbl.patients}
                    SET is_active = 0,  deleted_datetime = GETDATE()
                    WHERE patient_id = @patient_id 
                    AND phone_no = @phone_no";
        }

    }


    public class VerifyOtpReqDTO
    {
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public int otp { get; set; }

        #region Query

        internal static string check_no_select(SignUpReqDTO obj)
        {
            string query = $@"SELECT phone_no,email_id,CustomerCode FROM {Tbl.patients} WHERE  (phone_no='{obj.phone_no}' OR email_id='{obj.email_id}') AND is_active =1;";
            return query;
        }
        internal static string Send_otp_insert(SignUpReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.otp_verification} (phone_no,email_id,otp,expiry_datetime,created_datetime)
                            VALUES('{obj.phone_no}','{obj.email_id}',{obj.otp},DATEADD(MINUTE, 10, GETDATE()),GETDATE())";
            return query;
        }

        internal static string verify_otp_select(SignUpReqDTO obj)
        {
            string query = $@"SELECT verify_id,otp,expiry_datetime FROM {Tbl.otp_verification} WHERE phone_no='{obj.phone_no}' AND email_id='{obj.email_id}' AND otp={obj.otp};";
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
            string query = $@"SELECT patient_id,CustomerCode,patient_name,profile_img,phone_no,gu_id,email_id,gender,date_of_birth,notifications,created_datetime,expiry_datetime,total_coins
                            FROM {Tbl.patients} WHERE (phone_no='{obj.phone_no}' OR email_id='{obj.phone_no}') AND is_active=1";
            if(obj.otp != 0)
            {
                query += $" AND otp={obj.otp}";
            }
            return query;
        }

        internal static string Send_otp_insert(PatientLoginReqDTO obj)
        {            
            string query = $@"UPDATE {Tbl.patients} SET otp={obj.otp},expiry_datetime=DATEADD(MINUTE, 10, GETDATE())
                WHERE (phone_no='{obj.phone_no}' OR email_id='{obj.phone_no}') AND is_active=1;";
            return query;
        }

        internal static string patients_update()
        {
            return $@"Update {Tbl.patients}
                    set phone_no= @newphone_no
                    where phone_no= @phone_no AND is_active=1";
        }

        #endregion
    }

    public class MasterEmployeeLoginReqDTO
    {

        public string phone_no { get; set; }
        public string password {  get; set; }
        public bool login_with_otp {  get; set; }
        public int otp { get; set; }
        
        #region Query
        internal static string employee_master_select()
        {
            return $@"SELECT emp_id,
                    clinic_id,
                    emp_code,
                    gu_id,
                    a.emp_type_id,
                    b.emp_type,
                    emp_name,
                    password,
                    otp,
                    date_of_birth,
                    phone_no,
                    email_id,
                    expiry_datetime,
                    a.is_active
                    FROM {Tbl.employee_master} AS a
                    LEFT JOIN {Tbl.employee_type} AS b
                    ON a.emp_type_id = b.emp_type_id
                    WHERE (email_id = @phone_no OR phone_no = @phone_no)
                    AND a.is_active = 1";

        }

        internal static string Send_otp_insert()
        {
            return $@"UPDATE {Tbl.employee_master}
                    SET otp= @otp,expiry_datetime=DATEADD(MINUTE, 10, GETDATE())
                    WHERE (phone_no = @phone_no OR email_id = @phone_no ) AND is_active = 1";
        }

        internal static string clinic_master_select()
        {
            return $@"SELECT clinic_id, gu_id, clinic_name, gst_no, cin, dl_no, fssai_no, incharge_emp_id, location_latitude, location_longitude,
                    phone_no, alt_phone_no, email_id, house_no_and_name, street_name, area_name, city, state_id, country_id, postal_code, main_city_id,
                    direction_link, google_review_link, clinic_type 
                    FROM {Tbl.clinic_master}
                    WHERE is_active = 1 
                    AND (@clinic_id IS NULL OR clinic_id = @clinic_id)";
        }

        #endregion
    }
    public class MasterEmployeeLoginResDTO
    {
        public long emp_id { get; set; }
        public long clinic_id { get; set; }
        public string emp_code { get; set; }
        public Guid? gu_id { get; set; }
        public int emp_type_id { get; set; }
        public string emp_type { get; set; }
        public string emp_name { get; set; }
        public string password { get; set; }
        public int otp { get; set; }
        public ClinicReqDTO clinicRes { get; set; }
        public DateTime? date_of_birth { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public DateTime? expiry_datetime { get; set; }
        public bool is_active { get; set; }
        public string token { get; set; }
        public int expiryTime { get; set; }

    }


    public class EditPatientReqDTO
    {
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public int otp { get; set; }

        #region Query
        internal static string patients_update_name()
        {
            return $@"UPDATE {Tbl.patients}
                    SET patient_name=@patient_name
                    WHERE patient_id=@patient_id;";
        }
        
        internal static string patients_update_email()
        {
            return $@"UPDATE {Tbl.patients}
                    SET email_id=@email_id
                        WHERE patient_id=@patient_id;";
        }
        #endregion

    }

    public class EditPatientProfileImgReqDTO
    {
        public Guid? gu_id { get; set; }
        public IFormFile file { get; set; }
        public long? patient_id { get; set; }

        internal static string patients_update()
        {
            return $@"UPDATE {Tbl.patients}
                SET profile_img=@profile_img
                WHERE patient_id=@patient_id ;";
        }
    }

    public class AddressTypeReqDTO
    {
        public int address_type_id { get; set; }
        public string address_type { get; set; }        

        #region Query
        internal static string tbl_address_type_select()
        {
            string query = $"SELECT address_type_id,address_type FROM {Tbl.address_type} WHERE is_active=1;";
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
            string query = $"INSERT INTO {Tbl.country} VALUES('{obj.country_name}','{obj.country_code}',DEFAULT);";
            return query;
        }
         internal static string tbl_country_update(int country_id)
        {
            string query = $"UPDATE {Tbl.country} SET is_active=0 WHERE country_id={country_id};";
            return query;
        }
        
        internal static string tbl_country_select(string country_name)
        {
            string query = $"SELECT country_id,country_name,code FROM {Tbl.country} WHERE is_active=1";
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
            string query = $"INSERT INTO {Tbl.state} VALUES({obj.country_id},'{obj.state}','',DEFAULT);";
            return query;
        }

        internal static string tbl_state_select(string state_name)
        {
            string query = $"SELECT * FROM {Tbl.state} WHERE is_active=1";
            if(state_name != null && state_name != "")
            {
                query += $"  and state_name like'%{state_name}%'";
            }
            return query;
        }

        #endregion
    }

    public class AddandUpdateAddressReqDTO
    {
        public long address_id { get; set; }
        public long patient_id { get; set; }
        public string address_name { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public int state_id { get; set; }
        public string state_name { get; set; }
        public int country_id { get; set; }
        public string country_name { get; set; }
        public string postal_code { get; set; }
        public int address_type_id { get; set; }
        public string address_type { get; set; }
        public string location_latitude {  get; set; }
        public string location_longitude {  get; set; }
        public bool is_primary { get; set; }
        public bool is_active { get; set; }
        public bool address_status { get; set; }

        #region Query 
        internal static string address_insert()
        {
            string query = $@"INSERT INTO {Tbl.address} (patient_id, house_no_and_name, street_name, area_name, city, state_id, country_id, postal_code, address_type_id, is_primary, created_datetime, is_active,address_name,
                                location_latitude, location_longitude)
                        VALUES(@patient_id, @house_no_and_name, @street_name, @area_name, @city, @state_id, @country_id, @postal_code, @address_type_id, @is_primary, GETDATE(), @is_active,@address_name,
                                @location_latitude, @location_longitude);";
            return query;
        }
         internal static string address_update()
        {
            string query = $@"UPDATE {Tbl.address}
                            SET patient_id = @patient_id, house_no_and_name = @house_no_and_name, street_name = @street_name, 
                            area_name = @area_name, city = @city, state_id = @state_id, country_id = @country_id,
                            postal_code = @postal_code, address_type_id = @address_type_id, is_primary = @is_primary,
                            modified_datetime = GETDATE(), is_active = @is_active, address_status = @address_status, address_name = @address_name,
                            location_latitude = @location_latitude, location_longitude = @location_longitude
                            WHERE address_id = @address_id;";
            return query;
        }

        internal static string address_select(long patient_id)
        {
            string query = $@"select address_id,address_name, patient_id, house_no_and_name, street_name, area_name, city, a.state_id,c.state_name, a.country_id, d.country_name, postal_code,
                                a.address_type_id,b.address_type, is_primary, created_datetime, modified_datetime, a.is_active,a.address_status, a.location_latitude, a.location_longitude
                                from {Tbl.address} as a
								left join {Tbl.address_type} as b
								on a.address_type_id = b.address_type_id
                                left join {Tbl.state} as c 
								on a.state_id = c.state_id
								left join {Tbl.country} as d
								on a.country_id = d.country_id
                                where a.patient_id={patient_id};";
            return query;
        }
        internal static string address_select()
        {
            string query = $@"select address_id,address_name, patient_id, house_no_and_name, street_name, area_name, city, a.state_id,c.state_name, a.country_id, d.country_name, postal_code,
                                a.address_type_id,b.address_type, is_primary, created_datetime, modified_datetime, a.is_active,a.address_status, a.location_latitude, a.location_longitude
                                from {Tbl.address} as a
								left join {Tbl.address_type} as b
								on a.address_type_id = b.address_type_id
                                left join {Tbl.state} as c 
								on a.state_id = c.state_id
								left join {Tbl.country} as d
								on a.country_id = d.country_id
                                where a.is_active=1 
                                AND a.patient_id= @patient_id 
                                AND address_id = @address_id;";
            return query;
        }

      
        #endregion
    }

    public class DeleteAddressReqDTO
    {
        public long patient_id { get; set; }
        public long address_id { get; set; }

        #region Query
        internal static string address_update(DeleteAddressReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.address} SET is_active=0,deleted_datetime=GETDATE() 
                            WHERE patient_id={obj.patient_id} AND address_id={obj.address_id};";
            return query;
        }

        internal static string address_primary(DeleteAddressReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.address} SET is_primary=0 WHERE patient_id={obj.patient_id};
                            UPDATE {Tbl.address} SET is_primary=1 WHERE address_id={obj.address_id} and patient_id={obj.patient_id};";
            return query;
        }

        #endregion
    }

    public class OnOffNotificationReqDTO
    {
        public long patient_id { get; set; }
        public bool notification {  get; set; }

        #region Query
        internal static string patients_update(OnOffNotificationReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.patients} SET notifications={(obj.notification?1:0)} WHERE patient_id={obj.patient_id};";
            return query;
        }

        #endregion
    }


    public class userReqDTO
    {
        public long user_id { get; set; }
        public long clinic_id { get; set; }
        public Guid gu_id { get; set; }
        public int user_type_id { get; set; }
        public string user_name { get; set; }
        public string user_img { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public string password { get; set; }  
        public ClinicReqDTO clinicRes { get; set; }
        public long created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public long modified_by { get; set; }
        public DateTime modified_datetime { get; set; }
        public bool is_active { get; set; }
        public string token {  get; set; }
        public int expiryTime {  get; set; }

        #region query
        internal static string user_master_login()
        {
            return $@"SELECT user_id,clinic_id,gu_id,user_type_id,user_name,user_img,phone_no,email_id,password,created_by,created_datetime,modified_by,modified_datetime,is_active 
                    FROM {Tbl.EMR_user_master}
                    WHERE (phone_no=@phone_no OR email_id=@phone_no OR user_name = @phone_no) AND password=@password;";
        }


        internal static string EMR_clinic_master_select()
        {
            return $@"SELECT clinic_id, gu_id, clinic_name, gst_no, cin, dl_no, fssai_no, incharge_emp_id, location_latitude, location_longitude,
                    phone_no, alt_phone_no, email_id, house_no_and_name, street_name, area_name, city, state_id, country_id, postal_code, main_city_id,
                    direction_link, google_review_link, clinic_type 
                    FROM {Tbl.EMR_clinic_master}
                    WHERE is_active = 1 
                    AND (@clinic_id = 0 OR clinic_id = @clinic_id)";
        }

        #endregion
    }
    public class EMRPatientReqDTO
    {
        public long patient_id { get; set; }
        public Guid gu_id { get; set; }
        public string patient_name { get; set; }
        public string profile_img { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public char gender { get; set; }
        public DateTime? date_of_birth { get; set; }
        public int? age { get; set; }
        public string address { get; set; }
        public long? country_id { get; set; }
        public long? state_id { get; set; }
        public long? city_id { get; set; }
        public string postal_code { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? modified_by { get; set; }
        public DateTime? modified_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active {  get; set; }

        internal static string EMR_patients_insert()
        {
            return $@"INSERT INTO {Tbl.EMR_patients}
(patient_name, phone_no, email_id, gender, date_of_birth, age, address, country_id, state_id, city_id, postal_code, created_by)
VALUES(@patient_name, @phone_no, @email_id, @gender, @date_of_birth, @age, @address, @country_id, @state_id, @city_id,@postal_code, @created_by)";
        }

        internal static string EMR_patients_update()
        {
            return $@"UPDATE {Tbl.EMR_patients}
SET patient_name = @patient_name, phone_no = @phone_no, email_id = @email_id, gender = @gender,
date_of_birth = @date_of_birth, age = @age, address = @address, country_id = @country_id, state_id = @state_id, city_id= @city_id,
postal_code = @postal_code, modified_by = @modified_by, modified_datetime = getdate()
WHERE patient_id = @patient_id;";
        }

        internal static string EMR_patients_select(EMRPatientReqDTO obj)
        {
            string query = $@"SELECT patient_id, gu_id, patient_name, profile_img, phone_no, email_id, gender, date_of_birth, age, address, country_id, state_id, city_id, postal_code, created_by, created_datetime, modified_by, modified_datetime, deleted_datetime, is_active 
                            FROM {Tbl.EMR_patients}
                            where (@patient_id = 0 OR patient_id = @patient_id)
                            AND  (@phone_no IS NULL OR phone_no LIKE '%'+@phone_no+'%')";
            return query;

        }

        internal static string EMR_patients_Select()
        {
            return $@"select * from {Tbl.EMR_patients} 
                        where phone_no= @phone_no
                        AND (@patient_id = 0 OR patient_id = @patient_id)
                        AND is_active = 1;";
        }
    }

    public class AddUpdateDiscountReqDTO
    {
        public long? discount_id { get; set; }
        public string discount_name { get; set; }
        public string discount_type { get; set; }
        public string departmentName { get; set; }
        public double? min_price { get; set; }
        public double? max_price { get; set; }
        public double? discount_percentage { get; set; }
        public double? coin_percentage { get; set; }
        public long? created_by { get;set; }


        #region Query

        internal static string check_already_exists()
        {
            return $@"SELECT discount_id
                        FROM {Tbl.discount_mast}
                        WHERE 
                            (
                            discount_type = @discount_type and departmentName = @departmentName and 
                                NOT (
                                    max_price < @min_price OR  
                                    min_price > @max_price     
                                )
                            ) and is_active = 1;
                            ;";
        }

        internal static string discount_mast_insert()
        {
            return $@"INSERT INTO  {Tbl.discount_mast}
                    (discount_name, discount_type, departmentName, min_price, max_price, discount_percentage, coin_percentage)
                    values (@discount_name, @discount_type, @departmentName, @min_price, @max_price, @discount_percentage, @coin_percentage);";
        }

        internal static string discount_mast_history_insert()
        {
            return $@"INSERT INTO  {Tbl.discount_mast_history}
                    (discount_id, discount_name, discount_type, departmentName, min_price, max_price, discount_percentage, coin_percentage, created_by, affected_datetime)
                    values(@discount_id, @discount_name, @discount_type, @departmentName, @min_price, @max_price, @discount_percentage, @coin_percentage, @created_by, GETDATE());";
        }




        #endregion


    }

    public class Coins_Credit_DebitReqDTO
    {
        public long? coin_trans_id { get; set; }
        public long? patient_id { get; set; }
        public decimal credited_coins { get; set; }
        public decimal debited_coins { get;set; }
        public decimal? total_coins { get; set; }

        #region Query

        internal static string coins_trans_select()
        {
            return $@"select  credited_coins, debited_coins 
                    from {Tbl.coins_trans}
                    where patient_id = @patient_id and is_active = 1;";
        }

        internal static string coins_trans_insert()
        {
            return $@"INSERT INTO {Tbl.coins_trans}
                    (patient_id, credited_coins, debited_coins, total_coins)
                    VALUES(@patient_id, @credited_coins, @debited_coins, @total_coins);";
        }

        internal static string patients_update()
        {
            return $@"update {Tbl.patients}
                    set total_coins = @total_coins
                    where patient_id = @patient_id;";
        }

        #endregion
    }

    public class AddUpdateCombinationReqDTO
    {
        public long? combination_id { get; set; }
        public string combination_name { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        #region Query

        internal static string combination_insert()
        {
            return $@"INSERT INTO {Tbl.combination}
                    (combination_name, created_by)
                    VALUES(@combination_name, @created_by);";
        }

        internal static string combination_update()
        {
            return $@"UPDATE {Tbl.combination}
                    SET combination_name= @combination_name, is_active = @is_active,
                    deleted_by = @deleted_by, deleted_datetime = @deleted_datetime
                    WHERE combination_id = @combination_id";
        }

        internal static string combination_select()
        {
            return $@"SELECT combination_id, combination_name, created_by, created_datetime, deleted_by, deleted_datetime, is_active
                    FROM {Tbl.combination}
                    WHERE (@combination_name IS NULL OR  @combination_name = '')OR
                    combination_name  LIKE '%'+@combination_name+'%';";
        }


        internal static string Validate_combination_select()
        {
            return $@"SELECT combination_id
                    FROM {Tbl.combination}
                    WHERE combination_name = @combination_name
                    AND (@combination_id IS NULL OR combination_id <> @combination_id);";
        }


        #endregion
    }

    public class PinCodeResponseDTO
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public List<PostOfficeDTO> PostOffice { get; set; }
    }

    public class PostOfficeDTO  
    {
        public string Pincode { get; set; }
        public string District { get; set; }
        public string State { get; set; }   
    }

}
