using chc_pharma_API.Common;
using System.ComponentModel.DataAnnotations;
using static Dapper.SqlMapper;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class LapTestReqDTO
    {
    }


    public class Lab_Test_Mast_ReqDTO
    {
        public long? lab_test_mast_id { get; set; }
        public Guid gu_id { get; set; }
        public string lab_test_name { get; set; }
        public double mrp { get; set; }   // double — table decimal(10,2)
        public long? created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public DateTime deleted_datetime { get; set; }
        public bool is_active { get; set; }

        public List<IFormFile> lab_test_mast_Imgs { get; set; }

        public string? search { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;



        #region Query

        internal static string lab_test_mast_Insert()
        {
            return $@"INSERT INTO {Tbl.lab_test_mast}
                (lab_test_name, mrp, created_by, created_datetime)
              VALUES
                (@lab_test_name, @mrp, @created_by, GETDATE());";
        }

        internal static string lab_test_mast_Update()
        {
            return $@"UPDATE {Tbl.lab_test_mast}
                    SET
                    lab_test_name = @lab_test_name,
                    mrp           = @mrp,
                    is_active     = @is_active
                  WHERE lab_test_mast_id = @lab_test_mast_id;";
        }

        internal static string lab_test_mast_get_current_mrp()
        {
            return $@"SELECT mrp FROM {Tbl.lab_test_mast}
                  WHERE lab_test_mast_id = @lab_test_mast_id
                    AND deleted_datetime  IS NULL;";
        }

        internal static string lab_test_mast_Select()
        {
            return $@"
                SELECT COUNT(*)
                FROM {Tbl.lab_test_mast} m
                WHERE (NULLIF(@search,'') IS NULL OR m.lab_test_name LIKE '%' + @search + '%')
                  AND m.deleted_datetime IS NULL;

                SELECT
                    m.lab_test_mast_id,
                    m.gu_id,
                    m.lab_test_name,
                    m.mrp,
                    m.is_active,
                    m.created_datetime,
                    (SELECT TOP 1 i.img_file 
                     FROM {Tbl.lab_test_mast_img} i 
                     WHERE i.lab_test_mast_id = m.lab_test_mast_id 
                     ORDER BY i.priority ASC) AS img_file
                FROM {Tbl.lab_test_mast} m
                WHERE (NULLIF(@search,'') IS NULL OR m.lab_test_name LIKE '%' + @search + '%')
                  AND m.deleted_datetime IS NULL
                ORDER BY m.mrp asc
                OFFSET (@pageNumber - 1) * @pageSize ROWS
                FETCH NEXT @pageSize ROWS ONLY;";
        }
        internal static string lab_test_select_list(Lab_Test_Mast_ReqDTO obj)
        {
            return $@"
                SELECT COUNT(1)
                FROM {Tbl.lab_test_mast} m
                WHERE (NULLIF(@search,'') IS NULL OR m.lab_test_name LIKE '%' + @search + '%')
                  AND m.deleted_datetime IS NULL and m.is_active =1;

                SELECT
                    m.lab_test_mast_id,
                    m.gu_id,
                    m.lab_test_name,
                    m.mrp,
                    m.is_active,
                    m.created_datetime,
                    (SELECT TOP 1 i.img_file 
                     FROM {Tbl.lab_test_mast_img} i 
                     WHERE i.lab_test_mast_id = m.lab_test_mast_id 
                     ORDER BY i.priority ASC) AS img_file
                FROM {Tbl.lab_test_mast} m
                WHERE (NULLIF(@search,'') IS NULL OR m.lab_test_name LIKE '%' + @search + '%')
                  AND m.deleted_datetime IS NULL and m.is_active = 1
                ORDER BY m.mrp asc
                OFFSET @offset ROWS
                FETCH NEXT @pageSize ROWS ONLY;";
        }
        internal static string lab_test_mast_Select_ById()
        {
            return $@"SELECT
                m.lab_test_mast_id,
                m.gu_id,
                m.lab_test_name,
                m.mrp,
                m.is_active
              FROM {Tbl.lab_test_mast} m
              WHERE m.lab_test_mast_id = @lab_test_mast_id
                AND m.deleted_datetime IS NULL;

              SELECT
                i.lab_test_img_id,
                i.lab_test_mast_id,
                i.img_file,
                i.priority
              FROM {Tbl.lab_test_mast_img} i
              WHERE i.lab_test_mast_id = @lab_test_mast_id
              ORDER BY i.priority ASC;";
        }

        internal static string lab_test_mast_get_guid()
        {
            return $@"SELECT gu_id FROM {Tbl.lab_test_mast}
              WHERE lab_test_mast_id = @lab_test_mast_id";
        }

        internal static string lab_test_mast_DuplicateCheck()
        {
            return $@"
        SELECT CAST(CASE WHEN EXISTS (
            SELECT 1 FROM {Tbl.lab_test_mast}
            WHERE lab_test_name = @lab_test_name
              AND deleted_datetime IS NULL
        ) THEN 1 ELSE 0 END AS BIT);";
        }

        internal static string lab_test_mast_DuplicateCheckForUpdate()
        {
            return $@"
        SELECT CAST(CASE WHEN EXISTS (
            SELECT 1 FROM {Tbl.lab_test_mast}
            WHERE lab_test_name = @lab_test_name
              AND deleted_datetime IS NULL
              AND lab_test_mast_id != @lab_test_mast_id
        ) THEN 1 ELSE 0 END AS BIT);";
        }
        internal static string lab_package_Select_Test_ById_ForBooking()
        {
            return $@"SELECT mrp FROM {Tbl.lab_test_mast} 
                      WHERE lab_test_mast_id = @lab_test_mast_id 
                      AND deleted_datetime IS NULL
                      AND is_active = 1";
        }

        internal static string lab_test_booking_packages_test_soft_delete()
        {
            return $@"UPDATE {Tbl.lab_test_booking_individual_test}
                      SET is_active = 0,
                      deleted_datetime = GETDATE()
                     WHERE lab_test_booking_individual_test_id = @lab_test_booking_individual_test_id;";
        }
        #endregion
    }
    public class Lab_Test_Mast_ResDTO
    {
        public long lab_test_mast_id { get; set; }
        public Guid gu_id { get; set; }
        public string lab_test_name { get; set; }
        public double mrp { get; set; }
        public bool is_active { get; set; }
        public string img_file { get; set; }
        public List<Lab_Test_Mast_Img_ReqDTO> images { get; set; }
    }
    public class Lab_Test_Mast_Img_ReqDTO
    {
        public long lab_test_img_id { get; set; }
        public long lab_test_mast_id { get; set; }
        public string img_file { get; set; }
        public int priority { get; set; }

        #region Query

        internal static string lab_test_img_Insert()
        {
            return $@"INSERT INTO {Tbl.lab_test_mast_img}
                    (lab_test_mast_id, img_file, priority, created_datetime)
                  VALUES
                    (@lab_test_mast_id, @img_file, @priority, GETDATE());";
        }

        internal static string lab_test_img_Select_ByMastId()
        {
            return $@"SELECT
                lab_test_img_id,
                lab_test_mast_id,
                img_file,
                priority
              FROM {Tbl.lab_test_mast_img}
              WHERE lab_test_mast_id = @lab_test_mast_id
              ORDER BY priority ASC;";
        }
        #endregion
    }
    public class Lab_Test_Mrp_History_ReqDTO
    {
        public long mrp_history_id { get; set; }
        public long lab_test_mast_id { get; set; }
        public double old_mrp { get; set; }
        public double new_mrp { get; set; }
        public long? changed_by { get; set; }

        #region Query

        internal static string mrp_history_Insert()
        {
            return $@"INSERT INTO {Tbl.lab_test_mrp_history}
                    (lab_test_mast_id, old_mrp, new_mrp, changed_by, changed_datetime)
                  VALUES
                    (@lab_test_mast_id, @old_mrp, @new_mrp, @changed_by, GETDATE());";
        }

        #endregion
    }


    public class Lab_Package_Mast_ReqDTO
    {
        public long? lab_package_mast_id { get; set; }
        public Guid gu_id { get; set; }
        public string lab_package_name { get; set; }
        public string description { get; set; }
        public long priority { get; set; }
        public decimal mrp { get; set; }
        public decimal discount_mrp { get; set; }
        public string duration_type { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }

        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }

        public bool is_active { get; set; }

        public List<IFormFile> lab_package_img { get; set; }
        public List<long> lab_test_mast_ids { get; set; }

        public string? search { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;

        #region Query

        internal static string lab_package_Insert()
        {
            return $@"INSERT INTO {Tbl.lab_package_mast}
              (lab_package_name, description, mrp, discount_mrp, 
               duration_type, start_date, end_date, created_by, created_datetime,priority)
              VALUES 
              (@lab_package_name, @description, @mrp, @discount_mrp,
               @duration_type, @start_date, @end_date, @created_by, GETDATE(),
                (select is null(max(priority),0) + 1 from {Tbl.lab_package_mast} where is_active = 1 ));";
        }

        internal static string lab_package_Update()
        {
            return $@"UPDATE {Tbl.lab_package_mast}
            SET
                lab_package_name = @lab_package_name,
                description      = @description,
                mrp              = @mrp,
                discount_mrp     = @discount_mrp,
                duration_type    = @duration_type,
                start_date       = @start_date,
                end_date         = @end_date,
                is_active        = @is_active
            WHERE lab_package_mast_id = @lab_package_mast_id;";
        }

        internal static string lab_package_select_list()
        {
            return $@"SELECT 
                a.lab_package_mast_id,
                a.lab_package_name,
                a.mrp,
                a.discount_mrp,
                a.is_active,    
                a.priority,
                MIN(img.img_file) AS lab_package_img,  
                STRING_AGG(CAST(t.lab_test_mast_id AS NVARCHAR), '|') AS lab_test_ids_str,
                STRING_AGG(b.lab_test_name, '|') AS lab_test_names_str
            FROM {Tbl.lab_package_mast} a
            LEFT JOIN {Tbl.lab_package_test_trans} t
                ON t.lab_package_mast_id = a.lab_package_mast_id
            LEFT JOIN {Tbl.lab_test_mast} b
                ON b.lab_test_mast_id = t.lab_test_mast_id
            LEFT JOIN {Tbl.lab_package_img} AS img
                ON img.lab_package_mast_id = a.lab_package_mast_id
            WHERE (NULLIF(@lab_package_name,'') IS NULL 
                    OR a.lab_package_name LIKE '%' + @lab_package_name + '%')
                AND a.is_active = 1
                AND a.deleted_datetime IS NULL
            GROUP BY 
                a.lab_package_mast_id,
                a.lab_package_name,
                a.mrp,
                a.discount_mrp,
                a.is_active,
                a.priority
            ORDER BY a.priority ASC;";
        }
        internal static string lab_package_calculate_mrp()
        {
            return $@"SELECT ISNULL(SUM(mrp), 0)    
              FROM {Tbl.lab_test_mast}
              WHERE lab_test_mast_id IN @ids
                AND deleted_datetime IS NULL";
        }

        internal static string lab_package_test_trans_Insert()
        {
            return $@"INSERT INTO {Tbl.lab_package_test_trans}  
                    (lab_package_mast_id, lab_test_mast_id)
                  VALUES
                    (@lab_package_mast_id, @lab_test_mast_id);";
        }

        internal static string lab_package_test_trans_Delete()
        {
            return $@"DELETE FROM {Tbl.lab_package_test_trans}
                    WHERE lab_package_mast_id = @lab_package_mast_id;";
        }

        internal static string lab_package_get_guid()
        {
            return $@"SELECT gu_id FROM {Tbl.lab_package_mast}
              WHERE lab_package_mast_id = @lab_package_mast_id";
        }

        public static string lab_package_Select()
        {
            return $@"
                SELECT COUNT(*)
                FROM {Tbl.lab_package_mast} m
                WHERE (NULLIF(@search,'') IS NULL OR m.lab_package_name LIKE '%' + @search + '%')
                  AND m.deleted_datetime IS NULL;

                SELECT
                    m.lab_package_mast_id,
                    m.gu_id,
                    m.lab_package_name,
                    m.description,
                    m.mrp,
                    m.discount_mrp,
                    m.duration_type,
                    m.start_date,
                    m.end_date,
                    m.is_active,
                    m.priority,
                    m.created_datetime,
                    (SELECT TOP 1 i.img_file 
                     FROM {Tbl.lab_package_img} i 
                     WHERE i.lab_package_mast_id = m.lab_package_mast_id 
                     ORDER BY i.priority ASC) AS img_file
                FROM {Tbl.lab_package_mast} m
                WHERE (NULLIF(@search,'') IS NULL OR m.lab_package_name LIKE '%' + @search + '%')
                  AND m.deleted_datetime IS NULL
                ORDER BY m.priority asc
                OFFSET (@pageNumber - 1) * @pageSize ROWS
                FETCH NEXT @pageSize ROWS ONLY;";
        }

        internal static string lab_package_Select_ById()
        {
            return $@"SELECT
                m.lab_package_mast_id,
                m.gu_id,
                m.lab_package_name,
                m.description,
                m.mrp,
                m.discount_mrp,
                m.duration_type,
                m.start_date,
                m.end_date,
                m.is_active
              FROM {Tbl.lab_package_mast} m
              WHERE m.lab_package_mast_id = @lab_package_mast_id
                AND m.deleted_datetime IS NULL;

              SELECT
                i.lab_package_img_id,
                i.lab_package_mast_id,
                i.img_file,
                i.priority
              FROM {Tbl.lab_package_img} i
              WHERE i.lab_package_mast_id = @lab_package_mast_id
              ORDER BY i.priority ASC;

               SELECT t.lab_test_mast_id
              FROM {Tbl.lab_package_test_trans} t
              WHERE t.lab_package_mast_id = @lab_package_mast_id;";
        }

        internal static string lab_package_Select_ById_ForBooking()
        {
            return $@"SELECT mrp, discount_mrp 
              FROM {Tbl.lab_package_mast} 
              WHERE lab_package_mast_id = @lab_package_mast_id
                AND deleted_datetime IS NULL
                AND is_active = 1";
        }
        #endregion

    }


    public class Update_Priority_LabPackage_Mast_ReqDTO
    {
        public long lab_package_mast_id { get; set; }
        public long? created_by { get; set; }

        public List<Update_Priority_Item> priority_items { get; set; }

        #region Query

        internal static string lab_package_priority_reset()
        {
            return $@"Update {Tbl.lab_package_mast}
                        Set priority = priority + 1
                        Where is_active = 1";
        }
        internal static string lab_package_priority_update()
        {
            return $@"Update {Tbl.lab_package_mast}
                        Set priority = @priority,
                        created_by = @created_by,   
                        created_datetime = GETDATE()
                        Where lab_package_mast_id = @lab_package_mast_id and is_active = 1";
        }
        #endregion
    }

    public class Update_Priority_Item
    {
        public long lab_package_mast_id { get; set; }
        public long priority { get; set; }
    }

    public class Lab_Package_Mrp_History_ReqDTO
    {
        public long package_mrp_history_id { get; set; }
        public long lab_package_mast_id { get; set; }
        public decimal old_mrp { get; set; }
        public decimal new_mrp { get; set; }
        public long? changed_by { get; set; }

        internal static string mrp_history_Insert()
        {
            return $@"INSERT INTO {Tbl.lab_package_mrp_history}
                    (lab_package_mast_id, old_mrp, new_mrp, changed_by, changed_datetime)
                  VALUES
                    (@lab_package_mast_id, @old_mrp, @new_mrp, @changed_by, GETDATE());";
        }

        internal static string discount_mrp_get_current()
        {
            return $@"SELECT discount_mrp FROM {Tbl.lab_package_mast}
                  WHERE lab_package_mast_id = @lab_package_mast_id
                    AND deleted_datetime IS NULL;";
        }
    }


    public class Lab_Package_Mast_ResDTO
    {
        public long lab_package_mast_id { get; set; }
        public Guid gu_id { get; set; }
        public string lab_package_name { get; set; }
        public string description { get; set; }
        public decimal mrp { get; set; }
        public decimal discount_mrp { get; set; }
        public string duration_type { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public bool is_active { get; set; }
        public string img_file { get; set; }
        public List<Lab_Package_Img_ReqDTO> images { get; set; }

        public List<long> lab_test_mast_ids { get; set; }
        public List<Lab_Test_Mast_ResDTO> lab_tests { get; set; }
    }
    public class Lab_Package_Select_ResDTO
    {
        public long lab_package_mast_id { get; set; }
        public string lab_package_name { get; set; }
        public decimal mrp { get; set; }
        public decimal discount_mrp { get; set; }
        public string lab_package_img { get; set; }
        public bool is_active { get; set; }
        public string lab_test_ids_str { get; set; }
        public string lab_test_names_str { get; set; }

        public List<long> lab_test_mast_ids =>
            string.IsNullOrEmpty(lab_test_ids_str)
                ? new List<long>()
                : lab_test_ids_str.Split('|').Select(long.Parse).ToList();

        public List<Lab_Test_Mast_ResDTO> lab_tests =>
            string.IsNullOrEmpty(lab_test_ids_str)
                ? new List<Lab_Test_Mast_ResDTO>()
                : lab_test_ids_str.Split('|')
                    .Zip(lab_test_names_str.Split('|'), (id, name) => new Lab_Test_Mast_ResDTO
                    {
                        lab_test_mast_id = long.Parse(id),
                        lab_test_name = name
                    }).ToList();
    }
    public class Lab_Package_Img_ReqDTO
    {
        public long lab_package_img_id { get; set; }
        public long lab_package_mast_id { get; set; }
        public string img_file { get; set; }
        public int priority { get; set; }

        #region Query
        internal static string lab_package_img_Insert()
        {
            return $@"INSERT INTO {Tbl.lab_package_img}
                (lab_package_mast_id, img_file, priority, created_datetime)
                VALUES
                (@lab_package_mast_id, @img_file, @priority, GETDATE());";
        }

        internal static string lab_package_img_Select_ByPackageId()
        {
            return $@"SELECT lab_package_img_id, lab_package_mast_id, img_file, priority
                  FROM {Tbl.lab_package_img}
                  WHERE lab_package_mast_id = @lab_package_mast_id
                  ORDER BY priority ASC;";
        }
        #endregion

    }

    public class Lab_Package_Test_TransDTO
    {
        public long lab_package_test_trans_id { get; set; }
        public long lab_package_mast_id { get; set; }
        public long lab_test_mast_id { get; set; }
    }


    public class Lab_Test_Booking_ReqDTO
    {
        bool isSlotBooked { get; set; }

        public long? lab_test_booking_id { get; set; }
        public long? lab_test_booking_individual_test_id { get; set; }

        public Guid gu_id { get; set; }
        public long patient_id { get; set; }
        public int consult_type_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_timing { get; set; }
        public List<Lab_Test_Booking_Package_ReqDTO> lab_Test_Booking_Packages { get; set; }
        public List<lab_test_booking_individual_test_ReqDTO> lab_test_booking_individual_tests { get; set; }

        public DateTime? booking_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }

        public string booking_status { get; set; }
        public double total_amount { get; set; }

        public long? clinic_id { get; set; }
        public long? address_id { get; set; }

        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }

        public string? cancelled_user_type { get; set; }
        public long? cancelled_by { get; set; }
        public string? cancelled_reason { get; set; }
        public string? remarks { get; set; }

        public string? booking_payment_status { get; set; }
        public string? payment_method { get; set; }
        public DateTime? payment_datetime { get; set; }
        public string? payment_detail_status { get; set; }
        public string? transaction_id { get; set; }


        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }
        public string? order_from { get; set; }




        #region Query

        internal static string lab_test_bookings_insert()
        {
            return $@"INSERT INTO {Tbl.lab_test_booking}
                       (
                           patient_id,
                           consult_type_id,
                           consultation_timings_id,
                           booking_datetime,      
                           booking_status,
                           payment_status,
                           total_amount,
                           clinic_id,
                           address_id,
                           created_datetime,
                           order_from
                       )
                       VALUES
                       (
                           @patient_id,
                           @consult_type_id,
                           @consultation_timings_id,
                           @booking_datetime,   
                           @booking_status,
                           @booking_payment_status,
                           @total_amount,
                           @clinic_id,
                           @address_id,
                           GETDATE() ,
                           @order_from
                       )";
        }

        internal static string lab_test_bookings_update()
        {
            return $@"UPDATE {Tbl.lab_test_booking}
                    SET patient_id = @patient_id,
                        consult_type_id = @consult_type_id,
                        consultation_timings_id = @consultation_timings_id,
                        booking_datetime = @booking_datetime,  
                        completed_datetime = @completed_datetime,
                        cancel_datetime = @cancel_datetime,
                        booking_status = @booking_status,
                        payment_status = @booking_payment_status,
                        total_amount = @total_amount,
                        clinic_id = @clinic_id,
                        address_id = @address_id,
                        cancelled_user_type = @cancelled_user_type,
                        cancelled_by = @cancelled_by,
                        cancelled_reason = @cancelled_reason,
                        remarks = @remarks
                    WHERE lab_test_booking_id = @lab_test_booking_id";
        }
        internal static string lab_test_slot_exists_check()
        {
            return $@"
                    SELECT TOP 1 1
                    FROM {Tbl.lab_test_booking} lb
                    WHERE lb.consultation_timings_id = @consultation_timings_id
                      AND lb.consult_type_id = @consult_type_id
                      AND lb.booking_status = 'booking'
                      AND lb.cancel_datetime IS NULL
                      AND CAST(lb.booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
                      AND (
                            (@consult_type_id IN (1,3) AND lb.clinic_id IS NULL)
                            OR
                            (@consult_type_id IN (2,4) AND lb.clinic_id = @clinic_id)
                          )
                      AND (
                            @lab_test_booking_id IS NULL
                            OR @lab_test_booking_id = 0
                            OR lb.lab_test_booking_id <> @lab_test_booking_id
                          );";
        }
        internal static string lab_test_bookings_select()
        {
            return $@"SELECT 
                        a.lab_test_booking_id,
                        a.gu_id,
                        a.patient_id,
                        a.consult_type_id,
                        a.consultation_timings_id,
                        a.booking_datetime,
                        a.completed_datetime,
                        a.cancel_datetime,
                        a.booking_status,
                        a.order_from,
                        a.payment_status AS booking_payment_status,
                        a.total_amount,
                        a.clinic_id,
                        a.address_id,
                        a.created_datetime,
                        a.cancelled_user_type,
                        a.cancelled_by,
                        a.cancelled_reason,
                        a.remarks,
                        a.is_active,
                        b.payment_method,
                        b.payment_datetime,
                        b.payment_status AS payment_detail_status,
                        b.transaction_id,
                        c.consultation_time AS consultation_timing,

                        COALESCE(NULLIF(LTRIM(RTRIM(d.house_no_and_name)), ''), NULLIF(LTRIM(RTRIM(cm.house_no_and_name)), '')) AS house_no_and_name,
                        COALESCE(NULLIF(LTRIM(RTRIM(d.street_name)), ''), NULLIF(LTRIM(RTRIM(cm.street_name)), '')) AS street_name,
                        COALESCE(NULLIF(LTRIM(RTRIM(d.area_name)), ''), NULLIF(LTRIM(RTRIM(cm.area_name)), '')) AS area_name,
                        COALESCE(NULLIF(LTRIM(RTRIM(d.city)), ''), NULLIF(LTRIM(RTRIM(cm.city)), '')) AS city,
                        COALESCE(NULLIF(LTRIM(RTRIM(d.postal_code)), ''), NULLIF(LTRIM(RTRIM(cm.postal_code)), '')) AS postal_code

                    FROM {Tbl.lab_test_booking} AS a

                    LEFT JOIN {Tbl.payment_details} AS b
                        ON a.lab_test_booking_id = b.lab_test_booking_id

                    LEFT JOIN {Tbl.consultation_timings} AS c
                        ON a.consultation_timings_id = c.consultation_timings_id

                    LEFT JOIN {Tbl.address} AS d
                        ON a.address_id = d.address_id AND a.address_id <> 0

                    LEFT JOIN {Tbl.clinic_master} AS cm
                        ON a.clinic_id = cm.clinic_id

                    WHERE (@lab_test_booking_id = 0 OR a.lab_test_booking_id = @lab_test_booking_id)
                      AND (@patient_id = 0 OR a.patient_id = @patient_id)
                      AND (@booking_status IS NULL OR @booking_status = '' OR a.booking_status = @booking_status)

                    ORDER BY a.lab_test_booking_id DESC;";
        }

        internal static string lab_test_booking_package_insert()
        {
            return $@" Insert Into {Tbl.lab_test_booking_package} (lab_test_booking_id, lab_package_mast_id, lab_package_amount, created_datetime)
                        Values (@lab_test_booking_id,@lab_package_mast_id,@lab_package_amount,getdate())";
        }

        internal static string lab_test_booking_package_test_insert()
        {
            return $@" Insert Into {Tbl.lab_test_booking_individual_test} (lab_test_booking_id, lab_test_mast_id, lab_test_amount, created_datetime)
                        Values (@lab_test_booking_id,@lab_test_mast_id,@lab_test_amount,getdate())";
        }
        internal static string lab_test_booking_packages_soft_delete()
        {
            return $@"UPDATE {Tbl.lab_test_booking_package}
                      SET is_active = 0,
                      deleted_datetime = GETDATE()
                     WHERE lab_test_booking_id = @lab_test_booking_id;";
        }


        internal static string lab_test_booking_packages_select()
        {
            return $@"
                    SELECT
                        a.lab_test_booking_package_id,
                        a.lab_test_booking_id,
                        a.lab_package_mast_id,
                        b.lab_package_name,
                        img.img_file,
                        a.lab_package_amount,
                        a.created_datetime,
                        a.deleted_datetime,
                        a.is_active
                    FROM {Tbl.lab_test_booking_package} a
                    INNER JOIN {Tbl.lab_package_mast} b
                        ON a.lab_package_mast_id = b.lab_package_mast_id
                    OUTER APPLY
                    (
                        SELECT TOP 1 lpi.img_file
                        FROM {Tbl.lab_package_img} lpi
                        WHERE lpi.lab_package_mast_id = b.lab_package_mast_id
                        ORDER BY lpi.priority ASC, lpi.lab_package_img_id ASC
                    ) img
                    WHERE a.lab_test_booking_id = @lab_test_booking_id
                      AND a.is_active = 1
                      AND b.is_active = 1;";
        }

        #endregion


    }

    public class Lab_Test_Booking_Package_ReqDTO
    {
        public long? lab_test_booking_package_id { get; set; }
        public long? lab_test_booking_id { get; set; }
        public long lab_package_mast_id { get; set; }
        public decimal lab_package_amount { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }


        public string? lab_package_name { get; set; }
        public string? img_file { get; set; }
    }
    public class lab_test_booking_individual_test_ReqDTO
    {
        public long? lab_test_booking_individual_test_id { get; set; }
        public long? lab_test_booking_id { get; set; }
        public long lab_test_mast_id { get; set; }
        public decimal lab_test_amount { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }


        public string? lab_test_name { get; set; }
        public string? img_file { get; set; }
    }

    public class Lab_Test_Booking_ResDTO
    {
        public long lab_test_booking_id { get; set; }
        public long patient_id { get; set; }
        public string? patient_name { get; set; }
        public string? phone_no { get; set; }
        public Guid? patient_gu_id { get; set; }
        public DateTime? booking_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public string? package_names { get; set; }
        public long? clinic_id { get; set; }
        public string? clinic_name { get; set; }
        public string? wp_number { get; set; }
        public string? direction_link { get; set; }
        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }


        #region Query 
        internal static string lab_test_booking_trigger_message()
        {
            return $@"
        SELECT
            a.lab_test_booking_id,
            a.patient_id,
            b.patient_name,
            b.phone_no,
            b.gu_id AS patient_gu_id,
            a.booking_datetime,
            a.completed_datetime,
            a.cancel_datetime,
            g.consultation_time,
            f.clinic_name,
            f.wp_number,
            f.direction_link,
            COALESCE(h.house_no_and_name, f.house_no_and_name) AS house_no_and_name,
            COALESCE(h.street_name, f.street_name) AS street_name,
            COALESCE(h.area_name, f.area_name) AS area_name,
            COALESCE(h.city, f.city) AS city,
            COALESCE(h.postal_code, f.postal_code) AS postal_code,
            
            STUFF((
                SELECT ', ' + ItemName
                FROM
                (
                    -- Package Names
                    SELECT lp.lab_package_name AS ItemName
                    FROM {Tbl.lab_test_booking_package} bp
                    INNER JOIN {Tbl.lab_package_mast} lp
                        ON bp.lab_package_mast_id = lp.lab_package_mast_id
                    WHERE bp.lab_test_booking_id = a.lab_test_booking_id
                      AND bp.is_active = 1

                    UNION

                    -- Individual Test Names
                    SELECT lt.lab_test_name AS ItemName
                    FROM {Tbl.lab_test_booking_individual_test} bt
                    INNER JOIN {Tbl.lab_test_mast} lt
                        ON bt.lab_test_mast_id = lt.lab_test_mast_id
                    WHERE bt.lab_test_booking_id = a.lab_test_booking_id
                      AND bt.is_active = 1

                ) AS CombinedItems
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS package_names

        FROM {Tbl.lab_test_booking} a
        LEFT JOIN {Tbl.patients} b ON b.patient_id = a.patient_id
        LEFT JOIN {Tbl.consultation_timings} g ON g.consultation_timings_id = a.consultation_timings_id
        LEFT JOIN {Tbl.clinic_master} f ON f.clinic_id = a.clinic_id
        LEFT JOIN {Tbl.address} h ON h.address_id = NULLIF(a.address_id, 0)
        WHERE a.lab_test_booking_id = @lab_test_booking_id;";
        }

        #endregion
    }

    public class CancelLabTestReqDTO
    {
        public long? lab_test_booking_id { get; set; }
        public string cancelled_user_type { get; set; }        // ('patient','pharmacy')
        public long cancelled_by { get; set; }                 // patient_id or employee_id
        public string? cancelled_reason { get; set; }

        public long BookingId => lab_test_booking_id ?? 0;
        #region
        internal static string lab_test_booking_cancel_select()
        {
            return $@"SELECT
                a.booking_datetime,
                a.consult_type_id,
                b.patient_name,
                b.phone_no      AS patient_phone_no,
                b.gu_id         AS patient_gu_id,
                e.constult_type,
                f.consultation_time,
                STUFF((
                    SELECT ', ' + lp.lab_package_name
                    FROM   {Tbl.lab_test_booking_package} bp
                    JOIN   {Tbl.lab_package_mast} lp
                        ON bp.lab_package_mast_id = lp.lab_package_mast_id
                    WHERE  bp.lab_test_booking_id = a.lab_test_booking_id
                      AND  bp.is_active = 1
                    FOR XML PATH(''), TYPE).value('.','NVARCHAR(MAX)'), 1, 2, ''
                ) AS package_names
            FROM {Tbl.lab_test_booking} AS a
            LEFT JOIN {Tbl.patients}             AS b ON b.patient_id              = a.patient_id
            LEFT JOIN {Tbl.consult_type}         AS e ON e.consult_type_id         = a.consult_type_id
            LEFT JOIN {Tbl.consultation_timings} AS f ON f.consultation_timings_id = a.consultation_timings_id
            WHERE a.lab_test_booking_id = @lab_test_booking_id;";
        }

        internal static string lab_test_booking_cancel_update()
        {
            return $@"UPDATE {Tbl.lab_test_booking}
            SET cancel_datetime     = GETDATE(),
                booking_status      = 'cancelled',
                cancelled_user_type = @cancelled_user_type,
                cancelled_by        = @cancelled_by,
                cancelled_reason    = @cancelled_reason
            WHERE lab_test_booking_id = @lab_test_booking_id;";
        }
        #endregion
    }
    public class CancelLabTestResDTO
    {
        public DateTime? booking_datetime { get; set; }
        public int consult_type_id { get; set; }
        public string? patient_name { get; set; }
        public string? patient_phone_no { get; set; }
        public Guid? patient_gu_id { get; set; }
        public string? constult_type { get; set; }
        public TimeSpan consultation_time { get; set; }
        public string? package_names { get; set; }
    }

    public class RescheduleLabTestReqDTO
    {
        public long? lab_test_booking_id { get; set; }
        public DateTime? booking_datetime { get; set; }
        public long consultation_timings_id { get; set; }

        #region Query
        internal static string lab_test_booking_reschedule_update()
        {
            return $@"UPDATE {Tbl.lab_test_booking}
          SET booking_datetime = @booking_datetime,
              consultation_timings_id = @consultation_timings_id
          WHERE lab_test_booking_id = @lab_test_booking_id;";
        }
        #endregion
    }

    public class GetLabTestAvailableTimingListReqDTO
    {
        public DateTime? booking_datetime { get; set; }
        public long? clinic_id { get; set; }
        public string? area_name { get; set; }
        public string? main_city { get; set; }

        [Required]
        public int consult_type_id { get; set; }

        #region Query
        internal static string lab_test_timings_select()
        {
            return $@"
            ;WITH ClinicData AS
            (
                SELECT
                    cm.clinic_id,
                    cm.clinic_name,
                    cm.area_name,
                    cm.city
                FROM {Tbl.clinic_master} cm
                WHERE cm.is_active = 1
                  AND @consult_type_id IN (2,4)
                  AND (@clinic_id IS NULL OR cm.clinic_id = @clinic_id)
                  AND (@area_name IS NULL OR @area_name = '' OR cm.area_name LIKE '%' + @area_name + '%')
                  AND (@main_city IS NULL OR @main_city = '' OR cm.city LIKE '%' + @main_city + '%')

                UNION ALL

                SELECT
                    NULL AS clinic_id,
                    NULL AS clinic_name,
                    NULL AS area_name,
                    NULL AS city
                WHERE @consult_type_id IN (1,3)
            )
            SELECT
                a.consultation_timings_id,
                CONVERT(VARCHAR(8), a.consultation_time) AS consultation_time,
                cd.clinic_id,
                cd.clinic_name,
                cd.area_name,
                cd.city,
                'Available' AS is_available
            FROM {Tbl.consultation_timings} a
            CROSS JOIN ClinicData cd
            WHERE a.is_active = 1
              AND a.priority_for_doctor_consulting IS NOT NULL
            ORDER BY cd.clinic_name;";
        }

        //internal static string lab_test_timings_select()
        //{
        //    return $@"
        //            ;WITH ClinicData AS
        //            (
        //                SELECT
        //                    cm.clinic_id,
        //                    cm.clinic_name,
        //                    cm.area_name,
        //                    cm.city
        //                FROM {Tbl.clinic_master} cm
        //                WHERE cm.is_active = 1
        //                  AND @consult_type_id IN (2,4)
        //                  AND (@clinic_id IS NULL OR cm.clinic_id = @clinic_id)
        //                  AND (@area_name IS NULL OR @area_name = '' OR cm.area_name LIKE '%' + @area_name + '%')
        //                  AND (@main_city IS NULL OR @main_city = '' OR cm.city LIKE '%' + @main_city + '%')

        //                UNION ALL

        //                SELECT
        //                    NULL AS clinic_id,
        //                    NULL AS clinic_name,
        //                    NULL AS area_name,
        //                    NULL AS city
        //                WHERE @consult_type_id IN (1,3)
        //            ),
        //            BookedSlots AS
        //            (
        //                SELECT DISTINCT
        //                    lb.consultation_timings_id,
        //                    lb.clinic_id
        //                FROM {Tbl.lab_test_booking} lb
        //                WHERE CAST(lb.booking_datetime AS DATE) = CAST(@booking_datetime AS DATE)
        //                  AND lb.consult_type_id = @consult_type_id
        //                  AND lb.is_active = 1
        //                  AND lb.cancel_datetime IS NULL
        //            )
        //            SELECT
        //                a.consultation_timings_id,
        //                CONVERT(VARCHAR(8), a.consultation_time) AS consultation_time,
        //                cd.clinic_id,
        //                cd.clinic_name,
        //                cd.area_name,
        //                cd.city,
        //                CASE
        //                    WHEN EXISTS (
        //                        SELECT 1 FROM BookedSlots bs
        //                        WHERE bs.consultation_timings_id = a.consultation_timings_id
        //                          AND (
        //                                (cd.clinic_id IS NULL AND bs.clinic_id IS NULL)
        //                             OR (cd.clinic_id IS NOT NULL AND bs.clinic_id = cd.clinic_id)
        //                          )
        //                    )
        //                    THEN 'Not Available'
        //                    ELSE 'Available'
        //                END AS is_available
        //            FROM {Tbl.consultation_timings} a
        //            CROSS JOIN ClinicData cd
        //            WHERE a.is_active = 1
        //              AND a.priority_for_doctor_consulting IS NOT NULL
        //            ORDER BY cd.clinic_name;";
        //}
        #endregion
    }
    public class GetLabTestAvailableTimingListResDTO
    {
        public long consultation_timings_id { get; set; }
        public string consultation_time { get; set; }
        public long? clinic_id { get; set; }
        public string? clinic_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public string is_available { get; set; }
    }


    public class LabBookingDetailsReqDTO
    {
        public long lab_test_booking_id { get; set; }
        public string booking_type { get; set; }
        public long clinic_id { get; set; }
        public string patient_name { get; set; }
        public string order_status { get; set; }
        public string payment_status { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        internal static string lab_test_booking_select(LabBookingDetailsReqDTO obj)
        {
            string sortColumn = (obj.sortColumn ?? "").Trim().ToLower() switch
            {
                "lab_test_booking_id" => "a.lab_test_booking_id",
                "booking_datetime" => "a.booking_datetime",
                "booking_status" => "a.booking_status",
                "payment_status" => "a.payment_status",
                "total_amount" => "a.total_amount",
                "patient_name" => "b.patient_name",
                "clinic_name" => "f.clinic_name",
                _ => "a.lab_test_booking_id"
            };

            string orderBy = (obj.orderBy ?? "").Trim().ToUpper() == "ASC" ? "ASC" : "DESC";

            string condition = @"
                        a.is_active = 1
                        AND (@lab_test_booking_id = 0 OR a.lab_test_booking_id = @lab_test_booking_id)
                        AND (@patient_name IS NULL OR @patient_name = '' OR b.patient_name LIKE '%' + @patient_name + '%')
                        AND (@order_status IS NULL OR @order_status = '' OR @order_status = 'ALL' OR a.booking_status = @order_status)
                        AND (@payment_status IS NULL OR @payment_status = '' OR @payment_status = 'ALL' OR a.payment_status = @payment_status)

                        AND (
                            @booking_type IS NULL OR @booking_type = '' OR @booking_type = 'ALL'
                            OR (@booking_type = 'home' AND ISNULL(a.address_id, 0) > 0)
                            OR (@booking_type = 'clinic' AND ISNULL(a.clinic_id, 0) > 0)
                        )

                        AND (
                            @clinic_id = 0
                            OR (
                                (@booking_type = 'clinic' OR @booking_type IS NULL OR @booking_type = '' OR @booking_type = 'ALL')
                                AND ISNULL(a.clinic_id, 0) = @clinic_id
                            )
                        )

                        AND (
                            @from_date IS NULL OR @to_date IS NULL
                            OR (
                                a.booking_datetime BETWEEN CAST(@from_date AS DATETIME)
                                AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME)))
                            )
                        )";

            return $@"
                                    SELECT COUNT(1) AS totalRecord
                                    FROM {Tbl.lab_test_booking} AS a
                                    LEFT JOIN {Tbl.patients} AS b
                                        ON a.patient_id = b.patient_id
                                    LEFT JOIN {Tbl.consultation_timings} AS c
                                        ON a.consultation_timings_id = c.consultation_timings_id
                                    LEFT JOIN {Tbl.clinic_master} AS f
                                        ON a.clinic_id = f.clinic_id
                                    LEFT JOIN {Tbl.address} AS h
                                        ON h.address_id = NULLIF(a.address_id, 0)
                                    LEFT JOIN {Tbl.payment_details} AS p
                                        ON p.lab_test_booking_id = a.lab_test_booking_id
                                    WHERE {condition};

                                        SELECT
                                            a.lab_test_booking_id,
                                            a.booking_datetime,
                                            a.booking_status,
                                            a.payment_status,
                                            a.total_amount,
                                            b.patient_name,
                                            b.phone_no,
                                            c.consultation_time,

                                            CASE
                                                WHEN ISNULL(a.address_id, 0) > 0 THEN 'home'
                                                WHEN ISNULL(a.clinic_id, 0) > 0 THEN 'clinic'
                                                ELSE ''
                                            END AS booking_type,

                                            a.clinic_id,
                                            f.clinic_name,
                                            f.direction_link,
                                            p.payment_method,
                                            p.transaction_id,

                                            COALESCE(h.house_no_and_name, f.house_no_and_name) AS house_no_and_name,
                                            COALESCE(h.street_name, f.street_name) AS street_name,
                                            COALESCE(h.area_name, f.area_name) AS area_name,
                                            COALESCE(h.city, f.city) AS city,
                                            COALESCE(h.postal_code, f.postal_code) AS postal_code

                                        FROM {Tbl.lab_test_booking} AS a
                                        LEFT JOIN {Tbl.patients} AS b
                                            ON a.patient_id = b.patient_id
                                        LEFT JOIN {Tbl.consultation_timings} AS c
                                            ON a.consultation_timings_id = c.consultation_timings_id
                                        LEFT JOIN {Tbl.clinic_master} AS f
                                            ON a.clinic_id = f.clinic_id
                                        LEFT JOIN {Tbl.address} AS h
                                            ON h.address_id = NULLIF(a.address_id, 0)
                                        LEFT JOIN {Tbl.payment_details} AS p
                                            ON p.lab_test_booking_id = a.lab_test_booking_id
                                        WHERE {condition}
                                        ORDER BY {sortColumn} {orderBy}
                                        OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }
        internal static string lab_booking_select()
        {
            return $@"
            SELECT 
                a.lab_test_booking_id,
                a.gu_id,
                a.patient_id,
                p.patient_name,
                p.phone_no,

                a.consult_type_id,
                a.consultation_timings_id,
                ct.consultation_time,

                a.booking_datetime,
                a.completed_datetime,
                a.cancel_datetime,

                a.booking_status,
                a.payment_status,

                CAST(a.total_amount AS DECIMAL(18,2)) AS total_amount,

                CAST(
                    ISNULL(SUM(ISNULL(lpm.discount_mrp, 0)), 0)
                    AS DECIMAL(18,2)
                ) AS spl_amount,

                CAST(
                    ISNULL(SUM(ISNULL(lpm.mrp, 0) - ISNULL(lpm.discount_mrp, 0)), 0)
                    AS DECIMAL(18,2)
                ) AS saved_amount,

                a.clinic_id,
                cm.clinic_name,

                a.address_id,
                COALESCE(ad.address_name, cm.clinic_name) AS address_name,
                COALESCE(ad.house_no_and_name, cm.house_no_and_name) AS house_no_and_name,
                COALESCE(ad.street_name, cm.street_name) AS street_name,
                COALESCE(ad.area_name, cm.area_name) AS area_name,
                COALESCE(ad.city, cm.city) AS city,
                COALESCE(ad.postal_code, cm.postal_code) AS postal_code,

                a.created_datetime,
                a.cancelled_user_type,
                a.cancelled_by,
                a.cancelled_reason,
                a.remarks,
                a.img_file,
                a.is_active

            FROM {Tbl.lab_test_booking} AS a

            LEFT JOIN {Tbl.patients} AS p
                ON a.patient_id = p.patient_id

            LEFT JOIN {Tbl.consultation_timings} AS ct
                ON a.consultation_timings_id = ct.consultation_timings_id

            LEFT JOIN {Tbl.lab_test_booking_package} AS bp
                ON a.lab_test_booking_id = bp.lab_test_booking_id
                AND bp.is_active = 1

            LEFT JOIN {Tbl.lab_package_mast} AS lpm
                ON bp.lab_package_mast_id = lpm.lab_package_mast_id

            LEFT JOIN {Tbl.clinic_master} AS cm
                ON a.clinic_id = cm.clinic_id

            LEFT JOIN {Tbl.address} AS ad
                ON a.address_id = ad.address_id

            WHERE a.is_active = 1
              AND a.lab_test_booking_id = @lab_test_booking_id

            GROUP BY
                a.lab_test_booking_id,
                a.gu_id,
                a.patient_id,
                p.patient_name,
                p.phone_no,
                a.consult_type_id,
                a.consultation_timings_id,
                ct.consultation_time,
                a.booking_datetime,
                a.completed_datetime,
                a.cancel_datetime,
                a.booking_status,
                a.payment_status,
                a.total_amount,
                a.clinic_id,
                cm.clinic_name,
                cm.house_no_and_name,
                cm.street_name,
                cm.area_name,
                cm.city,
                cm.postal_code,
                a.address_id,
                ad.address_name,
                ad.house_no_and_name,
                ad.street_name,
                ad.area_name,
                ad.city,
                ad.postal_code,
                a.created_datetime,
                a.cancelled_user_type,
                a.cancelled_by,
                a.cancelled_reason,
                a.remarks,
                a.img_file,
                a.is_active";
        }
        internal static string lab_booking_packages_select()
        {
            return $@"SELECT 
                a.lab_test_booking_package_id,
                a.lab_test_booking_id,
                a.lab_package_mast_id,
                b.lab_package_name,
                a.lab_package_amount
            FROM {Tbl.lab_test_booking_package} AS a
            LEFT JOIN {Tbl.lab_package_mast} AS b
                ON a.lab_package_mast_id = b.lab_package_mast_id
            WHERE a.is_active = 1
              AND a.lab_test_booking_id = @lab_test_booking_id";
        }
    }

    public class LabBookingDetailsResDTO
    {
        public long lab_test_booking_id { get; set; }
        public DateTime? booking_datetime { get; set; }
        public string booking_status { get; set; }
        public string payment_status { get; set; }
        public decimal? total_amount { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public string? payment_method { get; set; }
        public string? transaction_id { get; set; }
        public string? clinic_name { get; set; }
        public string? direction_link { get; set; }
        public string? house_no_and_name { get; set; }
        public string? street_name { get; set; }
        public string? area_name { get; set; }
        public string? city { get; set; }
        public string? postal_code { get; set; }
    }
    public class LabBookingDetailsResDTO2
    {
        public long lab_test_booking_id { get; set; }
        public Guid? gu_id { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }

        public long consult_type_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan? consultation_time { get; set; }

        public DateTime? booking_datetime { get; set; }
        public DateTime? completed_datetime { get; set; }
        public DateTime? cancel_datetime { get; set; }

        public string booking_status { get; set; }
        public string payment_status { get; set; }

        public decimal? total_amount { get; set; }   // Packages total amount
        public decimal? spl_amount { get; set; }     // Discount amount

        public long? clinic_id { get; set; }
        public string clinic_name { get; set; }

        public long? address_id { get; set; }
        public string address_name { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string postal_code { get; set; }

        public DateTime? created_datetime { get; set; }
        public string cancelled_user_type { get; set; }
        public long? cancelled_by { get; set; }
        public string cancelled_reason { get; set; }
        public string remarks { get; set; }
        public string img_file { get; set; }
        public bool is_active { get; set; }

        public List<LabBookingPackageDetailsDTO> packageDetails { get; set; }
    }
    public class LabBookingPackageDetailsDTO
    {
        public long lab_test_booking_package_id { get; set; }
        public long lab_test_booking_id { get; set; }
        public long lab_package_mast_id { get; set; }
        public string lab_package_name { get; set; }
        public decimal? lab_package_amount { get; set; }
    }

    public class UpdateLabBookingDetailsReqDTO
    {
        public long lab_test_booking_id { get; set; }
        public long? emp_id { get; set; }
        public string booking_status { get; set; }
        public string booking_payment_status { get; set; }
        public string cancelled_reason { get; set; }
        public string cancelled_user_type { get; set; }
        public long? cancelled_by { get; set; }
        public string remarks { get; set; }
        public string img_base64 { get; set; }

        internal static string lab_test_booking_update_booking()
        {
            return $@"UPDATE {Tbl.lab_test_booking}
              SET booking_status = 'booking',
                  payment_status = @booking_payment_status,
                  remarks = @remarks
              WHERE lab_test_booking_id = @lab_test_booking_id";
        }

        internal static string lab_test_booking_update_completed()
        {
            return $@"UPDATE {Tbl.lab_test_booking}
              SET booking_status = 'completed',
                  completed_datetime = GETDATE(),
                  payment_status = @booking_payment_status,
                  img_file = @img_base64,
                  remarks = @remarks
              WHERE lab_test_booking_id = @lab_test_booking_id";
        }

        internal static string lab_test_booking_update_canceled()
        {
            return $@"UPDATE {Tbl.lab_test_booking}
              SET booking_status = 'cancelled',
                  cancel_datetime = GETDATE(),
                  payment_status = @booking_payment_status,
                  cancelled_user_type = @cancelled_user_type,
                  cancelled_by = @cancelled_by,
                  cancelled_reason = @cancelled_reason,
                  remarks = @remarks
              WHERE lab_test_booking_id = @lab_test_booking_id";
        }

        internal static string lab_test_booking_update_remarks()
        {
            return $@"UPDATE {Tbl.lab_test_booking}
              SET payment_status = @booking_payment_status,
                  remarks = @remarks
              WHERE lab_test_booking_id = @lab_test_booking_id";
        }
    }
    public class EmployeeTypeCheckDTO
    {
        public long emp_id { get; set; }
        public long emp_type_id { get; set; }
    }
    public class LabBookingDetailsMessageDTO
    {
        public long lab_test_booking_id { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public string booking_status { get; set; }
        public string payment_status { get; set; }
        public DateTime? booking_datetime { get; set; }
        public TimeSpan? consultation_time { get; set; }
        public string package_names { get; set; }
        public Guid? patient_gu_id { get; set; }

        internal static string lab_booking_message_select()
        {
            return $@"
            SELECT 
                a.lab_test_booking_id,
                a.patient_id,
                p.patient_name,
                p.phone_no,
                a.booking_status,
                a.payment_status,
                a.booking_datetime,
                ct.consultation_time,
                p.gu_id AS patient_gu_id,
                STUFF((
                    SELECT ', ' + lpm.lab_package_name
                    FROM {Tbl.lab_test_booking_package} lbp
                    INNER JOIN {Tbl.lab_package_mast} lpm
                        ON lbp.lab_package_mast_id = lpm.lab_package_mast_id
                    WHERE lbp.lab_test_booking_id = a.lab_test_booking_id
                      AND lbp.is_active = 1
                    FOR XML PATH(''), TYPE
                ).value('.', 'NVARCHAR(MAX)'), 1, 2, '') AS package_names
            FROM {Tbl.lab_test_booking} a
            LEFT JOIN {Tbl.patients} p
                ON a.patient_id = p.patient_id
            LEFT JOIN {Tbl.consultation_timings} ct
                ON a.consultation_timings_id = ct.consultation_timings_id
            WHERE a.lab_test_booking_id = @lab_test_booking_id
              AND a.is_active = 1";
        }
    }
};