using chc_pharma_API.Common;
using FirebaseAdmin.Messaging;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class PhysiotheraphyReqDTO
    {
    }


    public class AddUpdate_Physiotheraphy_specialty_typeReqDTO 
    {
        public long? physiotherapy_specialty_type_id { get; set; }

        public Guid gu_id { get; set; }

        public string specialty_type { get; set; }

        public long? priority { get; set; }

        public long? created_by { get; set; }

        public DateTime? created_datetime { get; set; }

        public long? deleted_by { get; set; }

        public DateTime? deleted_datetime { get; set; }

        public bool? is_active { get; set; } = true;

        public IFormFile? img_name { get; set; }


        #region  Query  

        public static string tbl_physiotherapy_specialty_type_mast_insert()
        {

            //return $@"
            //    SET NOCOUNT ON;
            //    SET XACT_ABORT ON;

            //    BEGIN TRAN;

            //    DECLARE @nextPriority BIGINT;

            //    SELECT @nextPriority = ISNULL(MAX(priority),0) + 1
            //    FROM {Tbl.physiotherapy_specialty_type_mast} WITH (UPDLOCK, HOLDLOCK)
            //    WHERE is_active = 1 AND deleted_datetime IS NULL;

            //    INSERT INTO {Tbl.physiotherapy_specialty_type_mast}
            //    (
            //        gu_id,
            //        specialty_type,
            //        is_active,
            //        created_datetime,
            //        created_by,
            //        priority
            //    )
            //    VALUES
            //    (
            //        @gu_id,
            //        @specialty_type,
            //        @is_active,
            //        GETDATE(),
            //        @created_by,
            //        @nextPriority
            //    );

            //    COMMIT;

            //    SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";

           return $@" INSERT INTO { Tbl.physiotherapy_specialty_type_mast}
            (
                gu_id,
                specialty_type,
                is_active,
                created_datetime,
                created_by,
                priority
            )
                    VALUES
                    (
                        @gu_id,
                        @specialty_type,
                        @is_active,
                        GETDATE(),
                        @created_by,
                        ISNULL((SELECT MAX(priority) + 1 FROM { Tbl.physiotherapy_specialty_type_mast}), 1)
                    );

            SELECT CAST(SCOPE_IDENTITY() AS BIGINT); ";
        }


        public static string tbl_physiotherapy_specialty_type_mast_update()
        {
            return $@"
                    UPDATE {Tbl.physiotherapy_specialty_type_mast}
                    SET
                        specialty_type = @specialty_type,
                        is_active = @is_active
                    WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }

        public static string physiotherapy_specialty_type_img_insert()
        {
            return $@"UPDATE {Tbl.physiotherapy_specialty_type_mast}
                    SET img_name = @File_path
                    WHERE  physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }

        public static string physiotherapy_specialty_type_get_guid()
        {
            return $@"
                    SELECT gu_id
                    FROM {Tbl.physiotherapy_specialty_type_mast}
                    WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id";
        }


        internal static string tbl_physiotherapy_specialty_mast_select(string specialty_type)
        {
            string query = $@"SELECT 
                            physiotherapy_specialty_type_id,
                            gu_id,
                            specialty_type,
                            img_name,
                            priority,
                            is_active
                        FROM {Tbl.physiotherapy_specialty_type_mast}
                        WHERE is_active = 1";

            if (!string.IsNullOrWhiteSpace(specialty_type))
            {
                query += $" AND specialty_type LIKE '%{specialty_type}%'";
            }

            query += " ORDER BY priority ASC;";

            return query;
        }


        #endregion
    }


    public class GetPhysiotheraphySpecialityType_SPReqDTO
    {
        public long physiotherapy_specialty_type_id { get; set; }
        public Guid? gu_id { get; set; }
        public string specialty_type { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }

        // Calculate the offset based on page number and size
        public int offset => (pageNumber - 1) * pageSize;


        #region Query

        // SQL Query to fetch physiotherapy specialty type data
        internal static string physiotherapy_specialty_type_select(GetPhysiotheraphySpecialityType_SPReqDTO obj)
        {
            string condition = "(@physiotherapy_specialty_type_id = 0 OR physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id)\r\n   AND (@gu_id IS NULL OR gu_id = @gu_id)\r\n   AND (@specialty_type IS NULL OR specialty_type LIKE '%' + @specialty_type + '%')";

            string query = $@"SELECT COUNT(1)  as totalRecord 
                                FROM {Tbl.physiotherapy_specialty_type_mast} 
                                WHERE {condition};

                                SELECT physiotherapy_specialty_type_id, gu_id, specialty_type, img_name, priority
                                    FROM {Tbl.physiotherapy_specialty_type_mast}
                                    WHERE {condition}
                                ORDER BY physiotherapy_specialty_type_id";


            return query += (obj.pageSize == 0) ? "" : " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY" + ";";
        }

        #endregion
    }


    public class UpdatePhysiotherapySpecialtyTypePriorityReqDTO
    {
        public List<PhysiotherapyPriorityItem> items { get; set; }
        public long? created_by { get; set; }

        public class PhysiotherapyPriorityItem
        {
            public long physiotherapy_specialty_type_id { get; set; }
            public long priority { get; set; }
        }


        #region Query

        // temp set to avoid unique clash (optional but safest)
        internal static string temp_priority_reset()
        {
            return $@"
            UPDATE {Tbl.physiotherapy_specialty_type_mast}
            SET priority = priority + 30
            WHERE is_active = 1;";
        }

        internal static string priority_update()
        {
            return $@"
            UPDATE {Tbl.physiotherapy_specialty_type_mast}
            SET priority = @priority,
                created_by = ISNULL(@created_by, created_by),
                created_datetime = GETDATE()
            WHERE physiotherapy_specialty_type_id = @physiotherapy_specialty_type_id
              AND is_active = 1;";
        }

        #endregion

    }

    //Master physiotheraphy doctor lis DTO
    public class GetAvailableDoctorPhysiotheraphyReqDTO
    {
        public long doctors_id { get; set; }
        public long physiotherapy_specialty_type_id { get; set; }   
        public string doctor_name { get; set; }
        public string specialty_type { get; set; }
        public bool? is_available_at_clinic { get; set; }
        public string phone_no { get; set; }
        public long main_city_id { get; set; }
        public string main_city { get; set; }
        public bool? is_available_on_call { get; set; } 
        public bool? is_active { get; set; }


        #region Query
        internal static string physiotherapy_doctors_specialty_type_select()
        {
            return $@"
                    SELECT DISTINCT
                        d.doctors_id,
                        d.doctor_name,
                        pst.specialty_type,
                        d.is_available_at_clinic,
                        d.is_available_on_call,
                        d.phone_no,
                        d.city AS main_city,
                        d.is_active
                    FROM {Tbl.doctors} d
                    INNER JOIN {Tbl.doctor_physiotheraphy_trans} t
                        ON d.doctors_id = t.doctors_id
                    INNER JOIN {Tbl.physiotherapy_specialty_type_mast} pst
                        ON t.physiotherapy_specialty_type_id = pst.physiotherapy_specialty_type_id";
        }
        #endregion
    }

    public class GetAvailableDoctorPhysiotheraphyResDTO
    {
        public long doctors_id { get; set; }    
        public string doctor_name { get; set; }
        public bool is_available_at_clinic { get; set; }
        public bool is_available_on_call { get; set; }
        public bool is_active { get; set; }
    }


    public class AddandUpdatePhysiotheraphyConsultTypeReqDTO
    {   
        public int physiotheraphy_consult_type_id { get; set; }
        public string physiotheraphy_consult_type { get; set; }
        public bool is_active { get; set; }

        #region Query

        internal static string physiotherapy_consult_type_insert()
        {
            return $@"insert into {Tbl.physiotheraphy_consult_type_mast}(physiotheraphy_consult_type)
                        values (@physiotheraphy_consult_type)";
        }
        internal static string physiotherapy_cosult_type_update()
        {
            return $@"update {Tbl.physiotheraphy_consult_type_mast}
                      set physiotheraphy_consult_type = @physiotheraphy_consult_type
                       where physiotheraphy_consult_type_id = @physiotheraphy_consult_type_id";
        }

        internal static string physiotheraphy_consult_type_select()
        {
            return $@"select physiotheraphy_consult_type_id,physiotheraphy_consult_type,is_active
                        from {Tbl.physiotheraphy_consult_type_mast}";
        }

        internal static string physiotheraphy_consult_type_delete()
        {
            return $@"update {Tbl.physiotheraphy_consult_type_mast}
                        set is_active = @is_active
                        where physiotheraphy_consult_type_id = @physiotheraphy_consult_type_id";
        }
        #endregion

    }


    public class PhysiotheraphyBookingReqDTO
    {
        public long physiotheraphy_bookings_id { get; set; }
        public Guid gu_id { get; set; }
        public long doctors_id { get; set; }
        public string? doctor_name { get; set; }
        public string img_name { get; set; }
        public long patient_id { get; set; }
        public int physiotheraphy_consult_type_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public DateTime? booking_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }
        public string booking_status { get; set; }
        public string? payment_status { get; set; }
        public double amount { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }
        public string? payment_method { get; set; }
        public DateTime? payment_datetime { get; set; }
        public string? transaction_id { get; set; }
        public long? clinic_id { get; set; }


        #region Query

        internal static string physiotheraphy_bookings_insert()
        {
            return $@"INSERT INTO {Tbl.physiotheraphy_booking_mast}
                    (doctors_id, patient_id, physiotheraphy_consult_type_id, consultation_timings_id,
                    booking_datetime,booking_status, payment_status, amount, clinic_id)
                    VALUES(@doctors_id, @patient_id, @physiotheraphy_consult_type_id, @consultation_timings_id, 
                    @booking_datetime, @booking_status, @payment_status, @amount, @clinic_id);";
        }

        internal static string physiotheraphy_bookings_update()
        {
            return $@"UPDATE {Tbl.physiotheraphy_booking_mast}
                    SET doctors_id = @doctors_id, patient_id = @patient_id, physiotheraphy_consult_type_id = @physiotheraphy_consult_type_id,
                    consultation_timings_id = @consultation_timings_id,	booking_datetime = @booking_datetime,
                    completed_datetime = @completed_datetime, cancel_datetime = @cancel_datetime, booking_status = @booking_status,	
                    payment_status = @payment_status, amount = @amount, clinic_id = @clinic_id
                    WHERE physiotheraphy_bookings_id = @physiotheraphy_bookings_id;";
        }



        #endregion
    }

}
