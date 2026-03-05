using chc_pharma_API.Common;
using DocumentFormat.OpenXml.Presentation;
using DocumentFormat.OpenXml.Vml;
using Microsoft.AspNetCore.Http.HttpResults;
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
                ORDER BY m.lab_test_mast_id DESC
                OFFSET (@pageNumber - 1) * @pageSize ROWS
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
               duration_type, start_date, end_date, created_by, created_datetime)
              VALUES 
              (@lab_package_name, @description, @mrp, @discount_mrp,
               @duration_type, @start_date, @end_date, @created_by, GETDATE());";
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
                    m.duration_type,
                    m.start_date,
                    m.end_date,
                    m.is_active,
                    m.created_datetime,
                    (SELECT TOP 1 i.img_file 
                     FROM {Tbl.lab_package_img} i 
                     WHERE i.lab_package_mast_id = m.lab_package_mast_id 
                     ORDER BY i.priority ASC) AS img_file
                FROM {Tbl.lab_package_mast} m
                WHERE (NULLIF(@search,'') IS NULL OR m.lab_package_name LIKE '%' + @search + '%')
                  AND m.deleted_datetime IS NULL
                ORDER BY m.lab_package_mast_id DESC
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
              ORDER BY i.priority ASC;";
        }
        #endregion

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
        public string duration_type { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public bool is_active { get; set; }
        public string img_file { get; set; }
        public List<Lab_Package_Img_ReqDTO> images { get; set; }
        public List<long> lab_test_mast_ids { get; set; }
        //public List<Lab_Test_Mast_ResDTO> lab_tests { get; set; }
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
};