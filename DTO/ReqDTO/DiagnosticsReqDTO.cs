using chc_pharma_API.Common;
using System;
using System.Diagnostics.CodeAnalysis;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class DiagnosticsReqDTO
    {
    }

    public class AddandUpdateDiagnosticsReqDTO
    {
        public long home_diagnostics_id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public int priority { get; set; }
        public bool is_active {  get; set; }

        #region Query 
        internal static string home_diagnostics_insert(AddandUpdateDiagnosticsReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.home_diagnostics} (title,description,priority,created_datetime,is_active)
                            VALUES('{obj.title}','{obj.description}',{obj.priority},GETDATE(),DEFAULT)";
            return query;
        }
        
        internal static string home_diagnostics_update(AddandUpdateDiagnosticsReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $@"UPDATE {Tbl.home_diagnostics} 
                            SET title='{obj.title}',description='{obj.description}',priority={obj.priority},is_active={active} 
                            WHERE home_diagnostics_id={obj.home_diagnostics_id}";
            return query;
        } 
        internal static string home_diagnostics_select()
        {
            string query = $@"SELECT home_diagnostics_id,gu_id, title, description, priority,is_active  FROM {Tbl.home_diagnostics};";
            return query;
        }
        internal static string home_diagnostics_delete(AddandUpdateDiagnosticsReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $@"UPDATE {Tbl.home_diagnostics} 
                            SET is_active={active} 
                            WHERE home_diagnostics_id={obj.home_diagnostics_id}";
            return query;
        }

        #endregion
    }

    public class AddandUpdateDiagnosticsNotesReqDTO
    {
        public long notes_id { get; set; }
        public long home_diagnostics_id { get; set; }
        public string notes { get; set; }
        public int priority { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string diagnostics_notes_insert(AddandUpdateDiagnosticsNotesReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.diagnostics_notes} (home_diagnostics_id,notes,priority,created_datetime,is_active)
                            VALUES({obj.home_diagnostics_id},'{obj.notes}',{obj.priority},GETDATE(),DEFAULT);";
            return query;
        }
         internal static string diagnostics_notes_update(AddandUpdateDiagnosticsNotesReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $@"UPDATE {Tbl.diagnostics_notes}
                            SET home_diagnostics_id={obj.home_diagnostics_id},notes='{obj.notes}',priority={obj.priority},is_active={active} 
                            WHERE notes_id={obj.notes_id};";
            return query;
        }

        internal static string diagnostics_notes_select(long home_diagnostics_id)
        {
            string query = $@"SELECT notes_id, home_diagnostics_id, notes, priority, created_datetime, is_active 
                            FROM {Tbl.diagnostics_notes} 
                            WHERE home_diagnostics_id={home_diagnostics_id}";
            return query;
        }

        internal static string diagnostics_notes_delete(AddandUpdateDiagnosticsNotesReqDTO obj)
        {
            int active = obj.is_active ? 1 : 0;
            string query = $@"UPDATE {Tbl.diagnostics_notes}
                            SET is_active={active} 
                            WHERE notes_id={obj.notes_id};";
            return query;
        }

        #endregion
    }


    public class DiagnosticsImgReqDTO
    {
        public long diagnostics_img_id { get; set; }
        public long home_diagnostics_id { get; set; }
        public IFormFile img_file {  get; set; }
        public string img_name { get; set; }
        public int priority { get; set; }
        public bool is_active { get; set; }

        #region query
        internal static string diagnostics_img_select()
        {
            return $@"SELECT diagnostics_img_id,home_diagnostics_id,img_name,priority,is_active 
                    FROM {Tbl.diagnostics_img}
                    WHERE home_diagnostics_id=@home_diagnostics_id;";
        }

        #endregion
    }
}
