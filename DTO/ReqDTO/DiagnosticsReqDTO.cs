using chc_pharma_API.Common;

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
        public bool is_active { get; set; }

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
        public IFormFile img_file { get; set; }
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

    public class DiagnosticsBookingReqDTO
    {
        public long diagnostics_booking_id { get; set; }
        public long home_diagnostics_id { get; set; }
        public long patient_id { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan consultdation_time { get; set; }
        public string booking_status { get; set; }
        public DateTime? booking_datetime { get; set; }
        public DateTime? canceled_datetime { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }


        #region Query

        internal static string home_diagnostics_booking_select()
        {
            return $@"SELECT 
                    diagnostics_booking_id,
                    home_diagnostics_id,
                    patient_id,
                    consultation_timings_id,
                    booking_status,
                    booking_datetime,
                    canceled_datetime,
                    created_datetime,
                    is_active
                    FROM {Tbl.home_diagnostics_booking}
                    WHERE (@diagnostics_booking_id = 0 OR diagnostics_booking_id = @diagnostics_booking_id)
                    AND (@home_diagnostics_id = 0 OR home_diagnostics_id = @home_diagnostics_id)
                    AND (@patient_id = 0 OR patient_id = @patient_id)
                    AND (@booking_status IS NULL OR booking_status = @booking_status);";
        }

        internal static string home_diagnostics_booking_insert()
        {
            return $@"INSERT INTO {Tbl.home_diagnostics_booking}
                    (home_diagnostics_id, patient_id, consultation_timings_id, booking_status, booking_datetime)
                    VALUES(@home_diagnostics_id, @patient_id, @consultation_timings_id, @booking_status, @booking_datetime);";
        }

        internal static string home_diagnostics_booking_update()
        {
            return $@"UPDATE {Tbl.home_diagnostics_booking}
                    SET home_diagnostics_id = @home_diagnostics_id, patient_id = @patient_id, consultation_timings_id = @consultation_timings_id,
                    booking_status = @booking_status, booking_datetime = @booking_datetime
                    WHERE diagnostics_booking_id = @diagnostics_booking_id;";
        }

        internal static string select_diagnostics_booking_details()
        {
            return $@"
                    select a.diagnostics_booking_id , a.home_diagnostics_id,a.patient_id,a.consultation_timings_id,a.booking_datetime ,
                    b.title,c.patient_name,c.phone_no as patient_phone_no,d.city,e.consultation_time,a.booking_datetime
                    from {Tbl.home_diagnostics_booking} as a
                    left join {Tbl.home_diagnostics} as b
                    on a.home_diagnostics_id = b.home_diagnostics_id
                    left join {Tbl.patients} as c
                    on c.patient_id = a.patient_id
                    left join {Tbl.address} as d
                    on d.patient_id  = c.patient_id
                    left join {Tbl.consultation_timings} as e
                    on e.consultation_timings_id = a.consultation_timings_id
                    left join {Tbl.address_type} as f
                    on f.address_type_id = d.address_type_id
                    where a.diagnostics_booking_id = @diagnostics_booking_id and d.is_primary = 1";
        }

        #endregion
    }

    public class DiagnosticsBookingResDTO
    {
        public long diagnostics_booking_id { get; set; }
        public long home_diagnostics_id { get; set; }
        public string title { get; set; }
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string patient_phone_no { get; set; }
        public long address_id { get; set; }
        public string city { get; set; }
        public long consultation_timings_id { get; set; }
        public TimeSpan consultation_time { get; set; }
        public DateTime booking_datetime { get; set; }


    }
    public class DiagnosticsBookingNotificationDTO
    {
        public string mobile { get; set; }
        public string fullName { get; set; }
        public string option { get; set; }


    }

}
