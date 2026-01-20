using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class PhysiotheraphyReqDTO
    {
    }


    public class AddUpdate_Physiotheraphy_specialty_typeReqDTO
    {
        public long physiotherapy_specialty_type_id { get; set; }

        public Guid? gu_id { get; set; }

        public string specialty_type { get; set; }

        public long priority { get; set; }

        public long? created_by { get; set; }

        public DateTime? created_datetime { get; set; }

        public long? deleted_by { get; set; }

        public DateTime? deleted_datetime { get; set; }

        public bool is_active { get; set; } = true;


        #region  Query

        internal static string tbl_physiotherapy_specialty_type_mast_insert(AddUpdate_Physiotheraphy_specialty_typeReqDTO obj)
        {
            return $@"INSERT INTO {Tbl.physiotherapy_specialty_type_mast} 
                             (specialty_type,priority,created_by,created_datetime,is_active)
                      VALUES ('{obj.specialty_type}',{obj.priority},{obj.created_by},GETDATE(),DEFAULT)";
        }

        internal static string tbl_physiotherapy_specialty_type_mast_update(AddUpdate_Physiotheraphy_specialty_typeReqDTO obj)
        {
            return $@"Update {Tbl.physiotherapy_specialty_type_mast}
                      Set specialty_type = '{obj.specialty_type}',
                           priority = {obj.priority},
                           created_by = {obj.created_by},
                     Where physiotherapy_specialty_type_id = {obj.physiotherapy_specialty_type_id}";
        }

        internal static string tbl_physiotherapy_specialty_mast_select(string specialty_type)
        {
            string query = $"SELECT physiotherapy_specialty_type_id,gu_id,specialty_type,img_name,priority FROM {Tbl.physiotherapy_specialty_type_mast} where is_active=1";
            if (specialty_type != null && specialty_type != "")
            {
                query += $" and specialty_type like'%{specialty_type}%';";
            }
            return query;

        }

        internal static string tbl_physiotherapy_specialty_mast_delete(long physiotherapy_specialty_type_id)
        {
            string query = $@"UPDATE {Tbl.physiotherapy_specialty_type_mast} SET is_active=0,deleted_datetime=GETDATE()
                            WHERE physiotherapy_specialty_type_id={physiotherapy_specialty_type_id};";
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

}
