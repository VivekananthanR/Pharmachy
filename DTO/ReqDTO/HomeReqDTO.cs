using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class HomeReqDTO
    {
    }

    public class TokenValidationReqDTO
    {
        public long patient_id {  get; set; }
        public string phone_no { get; set; }
        public Guid gu_id { get; set; }

        internal static string patients_select()
        {
            return $@"SELECT patient_id FROM {Tbl.patients} WHERE patient_id= @patient_id AND phone_no= @phone_no";
        }
    }

    public class CategoryReqDTO
    {
        public long category_id { get; set; }
        public Guid gu_id { get; set; }
        public string label_name { get; set; }
        public string img_name { get; set; }
        public string description { get; set; }
        public string routerLink { get; set; }
        public long priority { get; set; }
        public DateTime created_datetime { get; set; }
        public DateTime deleted_datetime { get; set; }
        public bool is_active { get; set; }
        public List<SubCategoryTitleReqDTO> sub_title { get; set; }

        #region Query
        internal static string category_menu_insert(CategoryReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.category_menu} (label_name,description,routerLink,priority,created_datetime)
                            VALUES('{obj.label_name}','{obj.description}','{obj.routerLink}',{obj.priority},GETDATE());";
            return query;
        }
        internal static string category_menu_update(CategoryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.category_menu} 
                            SET label_name='{obj.label_name}',description='{obj.description}',routerLink='{obj.routerLink}',
                            priority={obj.priority}
                            WHERE category_id={obj.category_id};";
            return query;
        }

        internal static string category_menu_select()
        {
            string query = $@"SELECT category_id,gu_id,label_name,img_name,description,routerLink,priority,created_datetime,deleted_datetime,is_active 
                            FROM {Tbl.category_menu};";
            return query;
        }

        internal static string category_menu_delete(CategoryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.category_menu}
                                SET is_active={(obj.is_active ? 1 : 0)}
                                WHERE category_id={obj.category_id}";
            return query;
        }
        #endregion
    }

    public class UploadImgReqDTO
    {
        public long id { get; set; }
        public string gu_id { get; set; }
        public IFormFile img_file { get; set; }

        #region Query 

        internal static string category_insert()
        {
            string query = $@"UPDATE {Tbl.category_menu}
                            SET img_name= @File_path 
                            WHERE category_id= @Category_id;";
            return query;
        }

        internal static string subcategory_insert()
        {
            string query = $@"UPDATE {Tbl.sub_category}
                            SET img_name= @File_path 
                            WHERE sub_category_id= @Sub_category_id;";
            return query;
        }

        internal static string doctors_specialty_type_insert()
        {
            string query = $@"UPDATE {Tbl.doctors_specialty_type}
                            SET img_name= @File_path 
                            WHERE specialty_type_id= @Specialty_type_id;";
            return query;
        }



        #endregion
    }
    public class SubCategoryTitleReqDTO
    {
        public long sub_category_title_id { get; set; }
        public long category_id { get; set; }
        public Guid gu_id { get; set; }
        public string img_name { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string routerLink { get; set; }
        public long priority { get; set; }
        public DateTime created_datetime { get; set; }
        public DateTime deleted_datetime { get; set; }
        public bool is_active { get; set; }
        public List<SubCategoryReqDTO> sub_category { get; set; }



        #region Query
        internal static string sub_category_title_insert(SubCategoryTitleReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.sub_category_title} (category_id,title,description,routerLink,priority,created_datetime)
                            VALUES({obj.category_id},'{obj.title}','{obj.description}','{obj.routerLink}',{obj.priority},GETDATE());";
            return query;
        }

        internal static string sub_category_title_update(SubCategoryTitleReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.sub_category_title} 
                            SET category_id={obj.category_id},title='{obj.title}',description='{obj.description}',routerLink='{obj.routerLink}',
                            priority={obj.priority}
                            WHERE sub_category_title_id={obj.sub_category_title_id};";
            return query;
        }

        internal static string sub_category_title_select(long category_id)
        {
            string query = $@"SELECT sub_category_title_id,category_id,img_name,title,description,routerLink,gu_id,priority,created_datetime,deleted_datetime,is_active 
                            FROM {Tbl.sub_category_title} 
                            WHERE category_id={category_id};";
            return query;
        }

        internal static string sub_category_title_delete(SubCategoryTitleReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.sub_category_title} 
                            SET is_active={obj.is_active},deleted_datetime=GETDATE()
                            WHERE category_id={obj.category_id} AND sub_category_title_id={obj.sub_category_title_id};";
            return query;
        }
        #endregion
    }

    public class SubCategoryReqDTO
    {
        public long sub_category_id { get; set; }
        public long sub_category_title_id { get; set; }
        public Guid gu_id { get; set; }
        public string label_name { get; set; }
        public string img_name { get; set; }
        public string description { get; set; }
        public string routerLink { get; set; }
        public long priority { get; set; }
        public DateTime created_datetime { get; set; }
        public DateTime deleted_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query 
        internal static string sub_category_insert(SubCategoryReqDTO obj)
        {
            string query = $@"INSERT INTO {Tbl.sub_category} (sub_category_title_id, label_name,description,routerLink,priority,created_datetime)
                                VALUES({obj.sub_category_title_id},'{obj.label_name}','{obj.description}','{obj.routerLink}',{obj.priority},GETDATE());";
            return query;
        }
        internal static string sub_category_update(SubCategoryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.sub_category} 
                            SET sub_category_title_id={obj.sub_category_title_id}, label_name='{obj.label_name}',description='{obj.description}',
                            routerLink='{obj.routerLink}',priority={obj.priority}
                            WHERE sub_category_id={obj.sub_category_id};";
            return query;
        }

        internal static string sub_category_select(long sub_category_title_id)
        {
            string query = $@"SELECT sub_category_id,sub_category_title_id,label_name,img_name,description,gu_id,routerLink,priority,created_datetime,deleted_datetime,is_active 
                                FROM {Tbl.sub_category} 
                                WHERE sub_category_title_id={sub_category_title_id};";
            return query;
        }

        internal static string sub_category_delete(SubCategoryReqDTO obj)
        {
            string query = $@"UPDATE tbl_sub_category
                            SET is_active={(obj.is_active ? 1 : 0)}, deleted_datetime=GETDATE()
                            WHERE sub_category_title_id={obj.sub_category_title_id} AND sub_category_id={obj.sub_category_id};";
            return query;
        }

        #endregion
    }


    public class AddandUpdateSettingsReqDTO
    {
        public int setting_legal_id { get; set; }
        public string legal_label { get; set; }
        public string description { get; set; }
        public int priority { get; set; }
        public DateTime created_datetime { get; set; }
        public DateTime modified_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string settings_legal_insert()
        {
            string query = $@"INSERT INTO {Tbl.settings_legal} (legal_label,description,priority)
                            VALUES(@LegalLabel, @Description, @Priority);";
            return query;
        }

        internal static string settings_legal_update(AddandUpdateSettingsReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.settings_legal} 
                            SET legal_label=@LegalLabel,description=@Description,priority=@Priority,modified_datetime=GETDATE()
                            WHERE setting_legal_id=@SettingLegalId;";
            return query;
        }

        internal static string settings_legal_select()
        {
            string query = $@"SELECT setting_legal_id,legal_label,description,priority,created_datetime,modified_datetime,is_active 
                            FROM {Tbl.settings_legal};";
            return query;
        }

        internal static string settings_legal_delete(AddandUpdateSettingsReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.settings_legal}
                            SET is_active={(obj.is_active ? 1 : 0)}
                            WHERE setting_legal_id={obj.setting_legal_id};";
            return query;
        }

        #endregion
    }
}
