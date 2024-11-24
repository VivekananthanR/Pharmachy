using chc_pharma_API.Common;
using Microsoft.AspNetCore.Components.Web;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class ConsultationReqDTO
    {
    }

    public class AddDaysReqDTO
    {
        public int day_id { get; set; }
        public string day_type { get; set; }
        public bool is_active { get; set; }

        #region Query 
        internal static string tbl_days_insert(AddDaysReqDTO obj)
        {
            string query = $"INSERT INTO {Tbl.days} VALUES('{obj.day_type}',DEFAULT);";
            return query;
        }
         internal static string tbl_days_update(AddDaysReqDTO obj)
        {
            string query = $"UPDATE {Tbl.days} SET day_type='{obj.day_type}' WHERE day_id={obj.day_id};";
            return query;
        }

        internal static string tbl_days_select()
        {
            string query = $"SELECT day_id,day_type,is_active FROM {Tbl.days}";
            return query;
        }

        internal static string tbl_days_delete(AddDaysReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $"UPDATE {Tbl.days} SET is_active={active} WHERE day_id={obj.day_id};";
            return query;
        }

        #endregion
    }

    public class AddandUpdateTimeReqDTO
    {
        public long consultation_timings_id { get; set; }
        public TimeOnly consultation_time { get; set; }
        public bool is_active{get;set;}

        #region Query
        internal static string consultation_timings_insert(AddandUpdateTimeReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.consultation_timings} (consultation_time,is_active)
                            VALUES ('{obj.consultation_time}',DEFAULT);";
            return query;
        }

        internal static string consultation_timings_update(AddandUpdateTimeReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.consultation_timings} SET consultation_time='{obj.consultation_time}' 
                            WHERE consultation_timings_id={obj.consultation_timings_id};";
            return query;
        }
        internal static string consultation_timings_select()
        {
            string query = $@"SELECT consultation_timings_id,consultation_time,is_active FROM {Tbl.consultation_timings};";
            return query;
        }
        internal static string consultation_timings_delete(AddandUpdateTimeReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $@"UPDATE {Tbl.consultation_timings} SET is_active={active} WHERE consultation_timings_id={obj.consultation_timings_id};";
            return query;
        }
        #endregion
    }

    public class AddandUpdateConsultTypeReqDTO
    {
        public int consult_type_id { get; set; }
        public string constult_type { get; set; }
        public bool is_active { get; set; }

        internal static string consult_type_insert()
        {
            string query = $@"INSERT INTO {Tbl.consult_type} (constult_type)
                            VALUES(@Constult_type);";
            return query;
        }

        internal static string consult_type_update()
        {
            string query = $@"UPDATE {Tbl.consult_type}
                            SET constult_type= @Constult_type
                            WHERE consult_type_id= @Consult_type_id;";
            return query;
        }

        internal static string consult_type_select()
        {
            string query = $@"SELECT consult_type_id,constult_type,is_active 
                            FROM {Tbl.consult_type};";
            return query;   
        }

        internal static string consult_type_delete()
        {
            string query = $@"UPDATE {Tbl.consult_type}
                            SET is_active= @Is_active
                            WHERE consult_type_id= @Consult_type_id;";
            return query;
        }

    }


}
