using chc_pharma_API.Common;
using Microsoft.OpenApi.Writers;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class DoctorReqDTO
    {
        public long doctors_id { get; set; }
        public long specialty_type_id { get; set; }
        public string specialty_type { get; set; }
        public Guid gu_id { get; set; }
        public string doctor_name { get; set; }
        public string img_name { get; set; }
        public DateTime? date_of_birth { get; set; }
        public char gender { get; set; }
        public double experience { get; set; }
        public string license_number { get; set; }
        public string qulification { get; set; }
        public bool is_available { get; set; }
        public string email_id { get; set; }
        public string phone_no { get; set; }
        public bool emerceny_avail { get; set; }
        public int consult_type_id { get; set; }
        public string consult_type { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public long state_id { get; set; }
        public int country_id { get; set; }
        public string postal_code { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public double fees { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }
        public List<DoctorAvailableReqDTO> doctorAvailableList { get; set; }

        #region Query
        internal static string doctors_insert()
        {
            return $@"INSERT INTO {Tbl.doctors}
                    (specialty_type_id, doctor_name, img_name, date_of_birth, gender, experience, license_number, qulification, is_available, email_id,
                    phone_no, emerceny_avail, consult_type_id, house_no_and_name, street_name, area_name, city, state_id, country_id, postal_code, 
                    location_latitude, location_longitude, fees)
                    VALUES(@specialty_type_id, @doctor_name, @img_name, @date_of_birth, @gender, @experience, @license_number, @qulification, @is_available, @email_id,
                    @phone_no, @emerceny_avail, @consult_type_id, @house_no_and_name, @street_name, @area_name, @city, @state_id, @country_id, @postal_code, 
                    @location_latitude, @location_longitude, @fees)";
        }

        internal static string doctors_update()
        {
            return $@"UPDATE {Tbl.doctors}
                    SET specialty_type_id = @specialty_type_id, doctor_name = @doctor_name, img_name = @img_name, date_of_birth = @date_of_birth,
                    gender = @gender, experience = @experience, license_number = @license_number, qulification = @qulification, is_available = @is_available, email_id = @email_id,
                    phone_no = @phone_no, emerceny_avail = @emerceny_avail, consult_type_id = @consult_type_id, house_no_and_name = @house_no_and_name,
                    street_name = @street_name, area_name = @area_name, city = @city, state_id = @state_id, country_id = @country_id, postal_code = @postal_code, 
                    location_latitude = @location_latitude, location_longitude = @location_longitude, fees = @fees
                    WHERE doctors_id =@doctors_id;";
        }
        internal static string doctors_select()
        {
            return $@"SELECT 
            doctors_id,
            a.specialty_type_id,
            b.specialty_type,
            a.gu_id,
            doctor_name,
            a.img_name,
            date_of_birth,
            gender,
            experience,
            license_number,
            qulification,
            is_available,
            email_id,
            phone_no,
            emerceny_avail,
            consult_type_id,
            house_no_and_name,
            street_name,
            area_name,
            city,
            state_id,
            country_id,
            postal_code,
            location_latitude,
            location_longitude,
            fees,
            a.created_datetime,
            a.deleted_datetime,
            a.is_active
        FROM {Tbl.doctors} AS a
        LEFT JOIN {Tbl.doctors_specialty_type} AS b
            ON a.specialty_type_id = b.specialty_type_id
        WHERE (@doctors_id = 0 OR doctors_id = @doctors_id)
            AND (@specialty_type_id = 0 OR a.specialty_type_id = @specialty_type_id)
            AND ((@doctor_name IS NULL OR doctor_name LIKE '%' + @doctor_name + '%') OR (@specialty_type IS NULL OR b.specialty_type LIKE '%'+ @specialty_type +'%'))

            AND (@is_available IS NULL OR is_available = @is_available)
            AND (@phone_no IS NULL OR phone_no LIKE '%' + @phone_no + '%')";
        }

        #endregion
    }

    public class DoctorAvailableReqDTO
    {
        public long available_id { get; set; }
        public long doctors_id { get; set; }
        public int day_id { get; set; }
        public string day_type { get; set; }
        public bool is_active { get; set; }
        public List<DoctorDayTimeReqDTO> doctorDayTimeList { get; set; }

        #region Query
        internal static string doctor_available_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_available}
                    (doctors_id, day_id)
                    VALUES(@doctors_id, @day_id);";
        }

        internal static string doctor_available_update()
        {
            return $@"UPDATE {Tbl.doctor_available}
                    SET doctors_id = @doctors_id, day_id = @day_id, is_active = @is_active
                    WHERE available_id = @available_id;";
        }

        internal static string doctor_available_select()
        {
            return $@"SELECT available_id,
                    doctors_id,
                     a.day_id,
					b.day_type,
                    a.is_active
                    FROM {Tbl.doctor_available} AS a
					LEFT JOIN {Tbl.days} AS b
					ON a.day_id = b.day_id
                    WHERE (@available_id = 0 OR available_id = @available_id)
                    AND (@doctors_id = 0 OR doctors_id = @doctors_id)
                    AND (@day_id = 0 OR a.day_id = @day_id);";
        }

        #endregion
    }

    public class DoctorDayTimeReqDTO
    {
        public long day_time_id { get; set; }
        public long available_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string doctor_day_time_insert()
        {
            return $@"INSERT INTO {Tbl.doctor_day_time}
                    (available_id, consultation_timings_id)
                    VALUES(@available_id, @consultation_timings_id)";
        }

        internal static string doctor_day_time_update()
        {
            return $@"UPDATE {Tbl.doctor_day_time}
                    SET available_id = @available_id, consultation_timings_id = @consultation_timings_id , is_active = @is_active
                    WHERE day_time_id = @day_time_id;";
        }

        internal static string doctor_day_time_select()
        {
            return $@"SELECT day_time_id,
                    available_id,
                    a.consultation_timings_id,consultation_time,
                    a.is_active
                    FROM {Tbl.doctor_day_time} AS a
					LEFT JOIN {Tbl.consultation_timings} AS b
					ON a.consultation_timings_id=b.consultation_timings_id
                    WHERE @available_id = 0 OR available_id = @available_id;";
        }

        #endregion
    }

    public class AddSpecialityTypeReqDTO
        {
            public long specialty_type_id { get; set; }
            public Guid gu_id { get; set; }
            public string speciality_type { get; set; }
            public long prority { get; set; }

            #region Query
            internal static string tbl_doctors_specialty_type_insert(AddSpecialityTypeReqDTO obj)
            {
                string query = $@"INSERT INTO {Tbl.doctors_specialty_type} (specialty_type,priority,created_datetime,is_active)
                            VALUES('{obj.speciality_type}',{obj.prority},GETDATE(),DEFAULT);";
                return query;
            }

            internal static string tbl_doctors_specialty_type_Update(AddSpecialityTypeReqDTO obj)
            {
                string query = $@"UPDATE {Tbl.doctors_specialty_type} SET specialty_type = '{obj.speciality_type}', priority={obj.prority} 
                                WHERE specialty_type_id={obj.specialty_type_id};";
                return query;
            }

            internal static string tbl_doctors_specialty_type_select(string speciality_type)
            {
                string query = $"SELECT specialty_type_id,gu_id,specialty_type,img_name,priority FROM {Tbl.doctors_specialty_type} where is_active=1";
                if (speciality_type != null && speciality_type != "")
                {
                    query += $" and specialty_type like'%{speciality_type}%';";
                }
                return query;
            }
            internal static string tbl_doctors_specialty_type_delete(long speciality_type_id)
            {
                string query = $@"UPDATE {Tbl.doctors_specialty_type} SET is_active=0,deleted_datetime=GETDATE()
                            WHERE specialty_type_id={speciality_type_id};";
                return query;
            }

            #endregion

        }
    }
