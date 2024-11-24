using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class DoctorReqDTO
    {
    }

    public class AddSpecialityTypeReqDTO
    {
        public long specialty_type_id {  get; set; }
        public Guid gu_id {  get; set; }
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
            if (speciality_type != null && speciality_type != "") {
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
