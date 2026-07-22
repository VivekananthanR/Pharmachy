using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class ClinicReqDTO
    {
        public long clinic_id { get; set; }
        public Guid gu_id { get; set; }
        public string clinic_name { get; set; }
        public string gst_no { get; set; }
        public string cin { get; set; }
        public string dl_no { get; set; }
        public string fssai_no { get; set; }
        public long? incharge_emp_id { get; set; }
        public string location_latitude { get; set; }
        public string bssid { get; set; }
        public string location_longitude { get; set; }
        public string phone_no { get; set; }
        public string alt_phone_no { get; set; }
        public string wp_number { get; set; }
        public string email_id { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public long state_id { get; set; }
        public string state_name { get; set; }
        public string clinic_times { get; set; }
        public int country_id { get; set; }
        public string postal_code { get; set; }
        public long? main_city_id { get; set; }
        public string? main_city { get; set; }
        public string direction_link { get; set; }
        public string google_review_link { get; set; }
        public DateTime? opening_date { get; set; }
        public string clinic_type { get; set; }
        public DateTime created_datetime { get; set; }
        public bool is_active { get; set; }

        public string? clinic_img { get; set; }
        #region Query

        internal static string clinic_master_select()
        {
            return $@"SELECT 
                    clinic_id,
                    gu_id,
                    clinic_name,
                    gst_no,
                    cin,
                    dl_no,
                    fssai_no,
                    incharge_emp_id,
                    location_latitude,
                    location_longitude,
                    phone_no,
                    alt_phone_no,
                    wp_number,
                    email_id,
                    house_no_and_name,
                    street_name,
                    area_name,
                    a.city,
                    a.state_id,
                    a.bssid,
                    c.state_name,
                    c.country_id,
                    postal_code,
                    created_datetime,
                    main_city_id,
                    a.opening_date,
                    a.direction_link,
                    a.google_review_link,
					b.city as main_city,
                    clinic_type,
                    a.is_active,
                    a.clinic_img,
                    a.clinic_times
                    FROM {Tbl.clinic_master} as a
					left join {Tbl.city} as b
					on a.main_city_id = b.city_id
                    LEFT JOIN {Tbl.state} AS c
                    ON  a.state_id = c.state_id
                    WHERE ((@clinic_id = 0 OR clinic_id = @clinic_id)
                    AND (@clinic_type IS NULL OR clinic_type LIKE '%'+ @clinic_type+'%')
					AND ( (@clinic_name IS NULL) OR ((clinic_name LIKE '%'+ @clinic_name+'%')
					OR (house_no_and_name LIKE '%'+ @clinic_name+'%')
					OR (street_name LIKE '%'+ @clinic_name+'%')
					OR (area_name LIKE '%'+ @clinic_name+'%')
					OR (a.city LIKE '%'+ @clinic_name+'%')
					OR (b.city LIKE '%'+ @clinic_name+'%')
                    OR (a.postal_code LIKE '%'+ @clinic_name+'%')
					OR (c.state_name LIKE '%'+ @clinic_name+'%')))
					)
                    AND a.is_active  = 1 
                    Order by a.area_name asc;";
        }

        internal static string clinic_master_insert()
        {
            return $@"INSERT INTO {Tbl.clinic_master}
                    (clinic_name, gst_no, incharge_emp_id, location_latitude, location_longitude, phone_no, alt_phone_no,wp_number, email_id, cin, dl_no, fssai_no,opening_date,
                    house_no_and_name, street_name, area_name, city, state_id, country_id,	postal_code, main_city_id, direction_link, clinic_type, google_review_link,clinic_img,clinic_times)
                    VALUES(@clinic_name, @gst_no, @incharge_emp_id, @location_latitude, @location_longitude, @phone_no, @alt_phone_no, @wp_number, @email_id, @cin, @dl_no, @fssai_no, @opening_date,
                    @house_no_and_name, @street_name, @area_name, @city, @state_id, @country_id, @postal_code, @main_city_id, @direction_link,@clinic_type, @google_review_link, @clinic_img, @clinic_times);";
        }

        internal static string clinic_master_update()
        {
            return $@"UPDATE {Tbl.clinic_master}
                    SET clinic_name = @clinic_name, gst_no = @gst_no, incharge_emp_id = @incharge_emp_id, location_latitude = @location_latitude, opening_date = @opening_date,
                    location_longitude = @location_longitude, phone_no = @phone_no, alt_phone_no = @alt_phone_no, wp_number = @wp_number, email_id = @email_id, cin = @cin, dl_no = @dl_no, fssai_no = @fssai_no,
                    house_no_and_name = @house_no_and_name, street_name = @street_name, area_name = @area_name, city = @city, state_id = @state_id, 
                    country_id = @country_id, postal_code = @postal_code, main_city_id = @main_city_id, direction_link = @direction_link, google_review_link = @google_review_link, clinic_type = @clinic_type,clinic_img = @clinic_img,clinic_times = @clinic_times
                    WHERE clinic_id = @clinic_id";
        }

        #endregion
    }


    public class EmployeeTypeReqDTO
    {
        public long emp_type_id { get; set; }
        public string emp_type { get; set; }
        public DateTime created_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query
        internal static string employee_type_insert()
        {
            return $@"INSERT INTO {Tbl.employee_type}
                    (emp_type)
                    VALUES(@emp_type);";
        }

        internal static string employee_type_update()
        {
            return $@"UPDATE {Tbl.employee_type}
                    SET emp_type = @emp_type , is_active = @is_active
                    WHERE emp_type_id = @emp_type_id;";
        }

        internal static string employee_type_select()
        {
            return $@"SELECT emp_type_id, emp_type, created_datetime, is_active
                    FROM {Tbl.employee_type}
                    WHERE is_active = 1 AND @emp_type_id = 0 OR emp_type_id = @emp_type_id;";
        }
        #endregion
    }

    public class AddUpdateEmployeeReqDTO
    {
        public long? emp_id { get; set; }
        public Guid gu_id { get; set; }
        public long? clinic_id { get; set; }
        public long? emp_type_id { get; set; }
        public string profile_img { get; set; }
        public string gender { get; set; }
        public string emp_code { get; set; }
        public string emp_name { get; set; }
        public string password { get; set; }
        public DateTime? date_of_birth { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public long? state_id { get; set; }
        public int? country_id { get; set; }
        public string postal_code { get; set; }
        public string shift_type { get; set; }
        public string blood_group { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }


        #region Query

        internal static string employee_master_select_validation()
        {
            return $@"SELECT emp_id, phone_no, email_id 
            FROM {Tbl.employee_master}
            WHERE is_active = 1
            AND (
                (@phone_no IS NOT NULL AND @email_id IS NOT NULL AND 
                 phone_no = @phone_no AND email_id = @email_id)
                OR
                (@phone_no IS NOT NULL AND @email_id IS NULL AND 
                 phone_no = @phone_no)
                OR
                (@phone_no IS NULL AND @email_id IS NOT NULL AND 
                 email_id = @email_id)
            )
            AND (@emp_id = 0 OR emp_id <> @emp_id)";
        }

        internal static string Get_User_Type_Permissions()
        {
            return $@"SELECT category_id,label_name,router_link,priority,permissions_category FROM {Tbl.master_category}
                    WHERE is_active = 1
                    AND ((@main_category_id is null and main_category_id is null) or main_category_id = @main_category_id)
                    ORDER BY priority";
        }
        internal static string employee_master_insert()
        {
            return $@"INSERT INTO {Tbl.employee_master}
                    (clinic_id, emp_type_id, profile_img, emp_code, emp_name, password, date_of_birth, phone_no, email_id, house_no_and_name, street_name, area_name, city, 
                    state_id, country_id, postal_code, shift_type, blood_group, created_by, gender)
                    VALUES(@clinic_id, @emp_type_id, @profile_img, @emp_code, @emp_name, @password, @date_of_birth, @phone_no, @email_id, @house_no_and_name, @street_name, @area_name, @city, 
                    @state_id, @country_id, @postal_code, @shift_type, @blood_group, @created_by, @gender);";
        }
        internal static string employee_master_update()
        {
            return $@"UPDATE {Tbl.employee_master}
                    SET clinic_id = @clinic_id, emp_type_id = @emp_type_id, profile_img = @profile_img, emp_code = @emp_code, emp_name = @emp_name, password = @password, gender = @gender,
                    date_of_birth = @date_of_birth, phone_no = @phone_no, email_id = @email_id, house_no_and_name = @house_no_and_name, street_name = @street_name, created_by = @created_by,
                    area_name = @area_name, city = @city, state_id = @state_id, country_id = @country_id, postal_code = @postal_code , shift_type = @shift_type, blood_group = @blood_group
                    WHERE emp_id = @emp_id";
        }
        internal static string employee_master_select()
        {
            return $@"SELECT emp_id,
                    gu_id,
                    clinic_id,
                    emp_type_id,
                    profile_img,
                    emp_code,
                    emp_name,
                    password,
                    date_of_birth,
                    phone_no,
                    email_id,
                    house_no_and_name,
                    street_name,
                    area_name,
                    city,
                    state_id,
                    country_id,
                    gender,
                    postal_code,
                    blood_group,
                    shift_type,
                    location_latitude,
                    location_longitude,
                    created_datetime,
                    deleted_datetime,
created_by,
                    is_active 
                    FROM {Tbl.employee_master}
                    WHERE @emp_id = 0 OR emp_id = @emp_id;";
        }

        internal static string employee_master_name_select()
        {
            return $@"SELECT emp_id,
                    gu_id,
                    profile_img,
                    emp_name,
                    email_id,
                    phone_no,
                    is_active
                    FROM {Tbl.employee_master}
                    WHERE (@emp_name IS NULL OR emp_name = @emp_name)";
        }

        internal static string Employee_status_change_update()
        {
            return $@"UPDATE {Tbl.employee_master}
                    SET is_active = @is_active, deleted_by = @deleted_by, deleted_datetime = getdate()
                    where emp_id = @emp_id";
        }
        #endregion
    }

    public class ClinicCityReqDTO
    {
        public long city_id { get; set; }
        public string city { get; set; }
        public int priority { get; set; }
        public bool is_active { get; set; }

        #region Query


        internal static string city_select()
        {
            return $@"SELECT city_id,city,priority,is_active FROM {Tbl.city};";
        }

        #endregion
    }


    public class MasterCategory_ResDTO
    {
        public int category_id { get; set; }
        public string label_name { get; set; }
        public string router_link { get; set; }
        public string permissions_category { get; set; }
        public long created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool is_active { get; set; }
        public int priority { get; set; }
        public int? main_category_id { get; set; }
        public List<MasterCategory_ResDTO>? sub_masterCategory { get; set; }
        #region Query

        internal static string master_category_Update()
        {
            return $@"UPDATE {Tbl.master_category}
                        SET permissions_category = @permissions_category
                        WHERE category_id = @category_id";
        }

        internal static string master_category_MainTab_Insert()
        {
            return $@"INSERT INTO {Tbl.master_category} 
                (label_name, router_link, created_by, created_datetime,
                 is_active, priority, permissions_category, main_category_id)
              VALUES 
                (@label_name, @router_link, @created_by, GETDATE(),
                 1,
                 CASE 
                    WHEN @main_category_id IS NULL THEN
                        (SELECT ISNULL(MAX(priority), 0) + 1 
                         FROM {Tbl.master_category} 
                         WHERE main_category_id IS NULL)
                    ELSE
                        (SELECT ISNULL(MAX(priority), 0) + 1 
                         FROM {Tbl.master_category} 
                         WHERE main_category_id = @main_category_id)
                 END,
                 @permissions_category, @main_category_id);";
        }
        internal static string master_category_MainTab_Update()
        {
            return $@"Update {Tbl.master_category}
                      Set label_name  = @label_name,
                            router_link = @router_link,
                            permissions_category = @permissions_category,
                            main_category_id = @main_category_id,
                            priority = @priority
                            WHERE category_id = @category_id";
        }


        #endregion
    }

    public class UpdateMasterCategoryPriorityReqDTO
    {
        public List<CategoryPriorityItem> items { get; set; }
        public long? created_by { get; set; }

        public class CategoryPriorityItem
        {
            public int category_id { get; set; }
            public int priority { get; set; }
        }

        #region Query

        internal static string temp_priority_reset()
        {
            return $@"
            UPDATE {Tbl.master_category}
            SET priority = priority + 30
            WHERE is_active = 1;";
        }

        internal static string priority_update()
        {
            return $@"
        UPDATE {Tbl.master_category}
        SET priority = @priority,
            created_by = ISNULL(@created_by, created_by),
            created_datetime = GETDATE()
        WHERE category_id = @category_id
          AND is_active = 1;";
        }

        #endregion
    }

    public class GetEmployeeListBaseOnRoleReqDTO
    {
        public long clinic_id { get; set; }
        public long emp_type_id { get; set; }
        public List<long> emp_type_ids { get; set; }
        public string emp_type { get; set; }
        public string emp_types { get; set; }

        #region Query

        internal static string employee_master_select()
        {
            return $@"SELECT 
    a.emp_id,
    a.gu_id,
    a.clinic_id,
    a.emp_type_id,
    a.profile_img,
    a.emp_code,
    a.emp_name,
    a.phone_no,
    b.emp_type
FROM {Tbl.employee_master} AS a
                    LEFT JOIN {Tbl.employee_type} AS b
    ON a.emp_type_id = b.emp_type_id
WHERE a.is_active = 1
  AND (@clinic_id = 0 OR a.clinic_id = @clinic_id)
  AND (
        @emp_types IS NULL
        OR a.emp_type_id IN (
            SELECT CAST(value AS BIGINT)
            FROM STRING_SPLIT(@emp_types, ',')
        )
      )
  AND (@emp_type IS NULL OR b.emp_type = @emp_type);";
        }

        #endregion
    }

    public class GetEmployeeListBaseOnRoleResDTO
    {
        public long emp_id { get; set; }
        public Guid gu_id { get; set; }
        public long clinic_id { get; set; }
        public long emp_type_id { get; set; }
        public string profile_img { get; set; }
        public string emp_code { get; set; }
        public string emp_name { get; set; }
        public string phone_no { get; set; }
        public string emp_type { get; set; }
    }

    public class DeliveryPersonLoginReqDTO
    {
        public string phone_no { get; set; }
        public int? otp { get; set; }
    }

    public class DeliveryPersonLoginResDTO
    {
        public long emp_id { get; set; }
        public Guid gu_id { get; set; }
        public long clinic_id { get; set; }
        public int? emp_type_id { get; set; }
        public string profile_img { get; set; }
        public string emp_code { get; set; }
        public string emp_name { get; set; }
        public DateTime? date_of_birth { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public int otp { get; set; }
        public DateTime expiry_datetime { get; set; }
        public string token { get; set; }
        public int expiryTime { get; set; }

        internal static string employee_master_select()
        {
            return $@"SELECT emp_id, gu_id, clinic_id, emp_type_id, profile_img, emp_code, emp_name, date_of_birth, phone_no, email_id, otp, expiry_datetime 
                    FROM {Tbl.employee_master}
                    WHERE phone_no = @phone_no
                    AND is_active = 1;";
        }
    }

    public class UpcomingDeliveryListResDTO
    {
        public long delivery_id { get; set; }
        public long? order_id { get; set; }
        public long? commitment_id { get; set; }
        public long? bounce_id { get; set; }
        public long? tele_order_id { get; set; }
        public DateTime? order_datetime { get; set; }
        public DateTime? expected_arrival { get; set; }
        public string order_status { get; set; }
        public string payment_status { get; set; }
        public string phone_no { get; set; }
        public string alt_phone_no { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public long? address_id { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string postal_code { get; set; }
        public string start_address { get; set; }
        public string end_address { get; set; }
        public string start_location_latitude { get; set; }
        public string start_location_longitude { get; set; }
        public string end_location_latitude { get; set; }
        public string end_location_longitude { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public DateTime? requested_datetime { get; set; }
        public string commitment_status { get; set; }
        public string bounce_status { get; set; }
        public string tele_order_status { get; set; }
        public string product_provided_type { get; set; }
        public long? clinic_id { get; set; }
        public DateTime? patient_availability_datetime { get; set; }
        public DateTime? sub_assigned_datetime { get; set; }
        public DateTime? assigned_datetime { get; set; }
        public string remarks { get; set; }

        #region Query

        internal static string delivery_details_select_old()
        {
            return $@"SELECT a.delivery_id, a.order_id,
                    b.order_datetime, b.expected_arrival, b.order_status, b.payment_status,  b.phone_no, b.alt_phone_no,
                    c.patient_id, c.patient_name,
                    d.address_id, d.house_no_and_name, d.street_name, d.area_name, d.city, d.postal_code, d.location_latitude, d.location_longitude
                    FROM {Tbl.delivery_details} AS a
                    LEFT JOIN {Tbl.orders} AS b
                    ON a.order_id = b.order_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON b.patient_id = c.patient_id
                    LEFT JOIN {Tbl.address} AS d
                    ON b.address_id = d.address_id
                    WHERE a.emp_id = @emp_id
                    AND (b.order_status = 'confirmed' OR b.order_status = 'shipped')
                    AND a.is_active = 1
                    AND b.is_active = 1
                    AND c.is_active = 1";
        }

        internal static string delivery_details_select()
        {
            return $@"SELECT a.delivery_id, a.order_id,a.commitment_id,a.bounce_id, a.clinic_id,a.tele_order_id
                    FROM {Tbl.delivery_details} AS a
                    LEFT JOIN {Tbl.orders} AS b
                    ON a.order_id = b.order_id
                    LEFT JOIN {Tbl.commitment_mast} AS c
                    ON a.commitment_id= c.commitment_id
                    LEFT JOIN {Tbl.bounce_mast} AS d
                    ON a.bounce_id= d.bounce_id
                    LEFT JOIN {Tbl.tbl_tele_order_master} AS e
                    ON a.tele_order_id= e.tele_order_id
                    WHERE a.emp_id = @emp_id
                    AND a.delivery_status <> 'delivered'
                    AND ((b.order_status = 'confirmed' OR b.order_status = 'shipped') OR (c.commitment_status = 'assigned' OR c.commitment_status = 'shipped') OR (d.bounce_status = 'assigned' OR d.bounce_status = 'shipped') OR (e.tele_order_status = 'assigned' OR e.tele_order_status = 'shipped'))
                    AND a.is_active = 1
                    AND (b.is_active = 1 OR c.is_active = 1 OR d.is_active = 1 OR e.is_active = 1);";
        }


        internal static string delivery_details_select_by_delivery_id()
        {
            return $@"SELECT a.order_datetime, a.expected_arrival, a.order_status, a.payment_status,  a.phone_no, a.alt_phone_no, a.remarks,
                    c.patient_id, c.patient_name,
                    b.address_id, b.house_no_and_name, b.street_name, b.area_name, b.city, b.postal_code, b.location_latitude, b.location_longitude
                    FROM {Tbl.orders} AS a
                    LEFT JOIN {Tbl.address} AS b
                    ON a.address_id = b.address_id
                    LEFT JOIN {Tbl.patients} AS c
                    ON a.patient_id = c.patient_id
                    WHERE a.order_id = @order_id;";

        }

        internal static string commitment_mast_select()
        {
            return $@"SELECT a.requested_datetime, a.commitment_status, a.phone_no, b.patient_name, a.product_provided_type, a.clinic_id, a.address_id, a.patient_availability_datetime, a.remarks, a.sub_assigned_datetime, a.assigned_datetime
                    FROM {Tbl.commitment_mast} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id
                    WHERE a.commitment_id = @commitment_id;";
        }

        internal static string bounce_mast_select()
        {
            return $@"SELECT a.requested_datetime, a.bounce_status, a.phone_no, b.patient_name, a.product_provided_type, a.clinic_id, a.remarks, a.assigned_datetime
                    FROM {Tbl.bounce_mast} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id
                    WHERE a.bounce_id = @bounce_id;";
        }

        internal static string address_select()
        {
            return $@"SELECT address_id, house_no_and_name, street_name, area_name, city, postal_code, location_latitude, location_longitude
                    FROM {Tbl.address}
                    WHERE address_id = @address_id";
        }

        internal static string clinic_master_select()
        {
            return $@"SELECT  house_no_and_name, street_name, area_name, city, postal_code, location_latitude, location_longitude
                    FROM {Tbl.clinic_master}
                    WHERE clinic_id = @clinic_id";
        }



        #endregion
    }

    public class StartDeliveryReqDTO
    {
        public long delivery_id { get; set; }
        public long? order_id { get; set; }
        public long? commitment_id { get; set; }
        public long? bounce_id { get; set; }
        public long? tele_order_id { get; set; }
        public long? shipped_by { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public int? verify_otp { get; set; }
        public DateTime? shipped_datetime { get; set; }
        public DateTime? sub_shipped_datetime { get; set; }

        #region Query

        internal static string delivery_details_update()
        {
            return $@"UPDATE {Tbl.delivery_details}
                    SET start_location = (@location_latitude+', '+@location_longitude),location_latitude = @location_latitude,
                    location_longitude = @location_longitude, delivery_status = 'shipped', taking_datetime = GETDATE()
                    WHERE delivery_id = @delivery_id;";
        }

        internal static string orders_update()
        {
            return $@"UPDATE {Tbl.orders}
                        SET order_status = 'shipped', shipped_datetime = GETDATE()
                        WHERE order_id = @order_id;";
        }

        internal static string commitment_mast_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET commitment_status = 'shipped', shipped_datetime = @shipped_datetime, sub_shipped_datetime = @sub_shipped_datetime, verify_otp = @verify_otp
                    WHERE commitment_id = @commitment_id;";
        }

        internal static string bounce_mast_update()
        {
            return $@"UPDATE {Tbl.bounce_mast}
                    SET bounce_status = 'shipped', shipped_datetime = @shipped_datetime, verify_otp = @verify_otp
                    WHERE bounce_id = @bounce_id;";
        }
        public static string Update_Tele_Order_Shipped_Query()
        {
            return $@"update {Tbl.tbl_tele_order_master} set tele_order_status='{TELE_ORDER_STATUS.shipped.ToString()}',shipped_by=@shipped_by,verify_otp = @verify_otp,
shipped_datetime=@shipped_datetime where tele_order_id=@tele_order_id ";
        }

        #endregion
    }

    public class EndDeliveryReqDTO
    {
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public long delivery_id { get; set; }
        public long? order_id { get; set; }
        public long? commitment_id { get; set; }
        public long? bounce_id { get; set; }
        public long? tele_order_id { get; set; }
        public int? verify_otp { get; set; }
        public string order_status { get; set; }
        public int? hold_reason_id { get; set; }
        public string hold_reason { get; set; }
        public long? delivered_by_id { get; set; }
        public DateTime? delivery_datetime { get; set; }
        public DateTime? sub_delivery_datetime { get; set; }
        public string product_provided_type { get; set; }
        public string without_otp_reason { get; set; }
        public long? delivery_boy_id { get; set; }

        #region Query

        internal static string delivery_details_update(EndDeliveryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.delivery_details}
                    SET location_latitude = @location_latitude, location_longitude = @location_longitude, delivery_status = @order_status, without_otp_reason = @without_otp_reason";
            if (obj.order_status == "delivered")
            {
                query += ", completed_datetime = GETDATE()";
            }
            query += " WHERE delivery_id = @delivery_id;";

            return query;
        }


        internal static string orders_update(EndDeliveryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.orders}
                    SET order_status = @order_status, hold_reason_id = @hold_reason_id, hold_reason = @hold_reason, delivered_by_id = @delivered_by_id";
            if (obj.order_status == "delivered")
            {
                query += ", delivered_datetime = GETDATE()";
            }
            query += "  WHERE order_id = @order_id;";
            return query;
        }

        internal static string orders_select()
        {
            return $@"SELECT order_id FROM {Tbl.orders}
                        WHERE verify_otp = @verify_otp AND order_id = @order_id";
        }

        internal static string commitment_mast_select()
        {
            return $@"SELECT commitment_id FROM {Tbl.commitment_mast}
                        WHERE (product_provided_type = @product_provided_type OR verify_otp = @verify_otp) AND commitment_id = @commitment_id";
        }

        internal static string commitment_mast_update(EndDeliveryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.commitment_mast}
                    SET commitment_status = @order_status, hold_reason_id = @hold_reason_id, hold_reason = @hold_reason, delivered_by_id = @delivered_by_id";
            if (obj.order_status == "delivered")
            {
                query += ", delivery_datetime = @delivery_datetime, sub_delivery_datetime = @sub_delivery_datetime, hold_datetime = null";
            }
            if (obj.order_status == "hold")
            {
                query += ", hold_datetime = GETDATE()";
            }
            query += "  WHERE commitment_id = @commitment_id;";
            return query;
        }

        internal static string bounce_mast_update(EndDeliveryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.bounce_mast}
                    SET bounce_status = @order_status, hold_reason_id = @hold_reason_id, hold_reason = @hold_reason, delivered_by_id = @delivered_by_id";
            if (obj.order_status == "delivered")
            {
                query += ", delivery_datetime = @delivery_datetime, hold_datetime = null";
            }
            if (obj.order_status == "hold")
            {
                query += ", hold_datetime = GETDATE()";
            }
            query += "  WHERE bounce_id = @bounce_id;";
            return query;
        }
        internal static string tele_mast_update(EndDeliveryReqDTO obj)
        {
            string query = $@"UPDATE {Tbl.tbl_tele_order_master}
                    SET tele_order_status = @order_status, hold_reason = @hold_reason, delivered_by = @delivery_boy_id";
            if (obj.order_status == "delivered")
            {
                query += ", delivered_datetime = @delivery_datetime, hold_datetime = null";
            }
            if (obj.order_status == "hold")
            {
                query += ", hold_by = @delivery_boy_id, hold_datetime = GETDATE()";
            }
            query += "  WHERE tele_order_id = @tele_order_id;";
            return query;
        }


        #endregion

    }

    public class Create_Commitment_RequestReqDTO
    {
        public long? commitment_id { get; set; }
        public long? patient_id { get; set; }
        public long? clinic_id { get; set; }
        public long? received_clinic_id { get; set; }
        public long? address_id { get; set; }
        public string phone_no { get; set; }
        public long? requested_by { get; set; }
        public string requested_emp_name { get; set; }
        public DateTime? requested_datetime { get; set; }
        public long? approved_by { get; set; }
        public string approved_emp_name { get; set; }
        public DateTime? approved_datetime { get; set; }
        public long? ordered_by { get; set; }
        public string ordered_emp_name { get; set; }
        public DateTime? ordered_datetime { get; set; }
        public long? received_by { get; set; }
        public string received_emp_name { get; set; }
        public DateTime? received_datetime { get; set; }
        public long? assigned_by { get; set; }
        public string assigned_emp_name { get; set; }
        public DateTime? assigned_datetime { get; set; }
        public DateTime? shipped_datetime { get; set; }
        public string start_location { get; set; }
        public DateTime? delivery_datetime { get; set; }
        public string end_location { get; set; }
        public string delivery_emp_name { get; set; }
        public DateTime? hold_datetime { get; set; }
        public long? cancelled_by { get; set; }
        public string cancelled_emp_name { get; set; }
        public DateTime? cancelled_datetime { get; set; }
        public DateTime? expected_arrival_datetime { get; set; }
        public long? customer_communication_id { get; set; }
        public long? communication_staff_id { get; set; }
        public string communication_staff_name { get; set; }
        public DateTime? communication_datetime { get; set; }
        public string product_provided_type { get; set; }
        public DateTime? patient_availability_datetime { get; set; }
        public string commitment_status { get; set; }
        public string remarks { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        public int? delivered_by_id { get; set; }
        public int? hold_reason_id { get; set; }
        public string hold_reason { get; set; }
        public int? verify_otp { get; set; }
        public string patient_name { get; set; }
        public long? delivery_id { get; set; }
        public long? sub_delivery_id { get; set; }
        public long? emp_id { get; set; }
        public long? sub_emp_id { get; set; }
        public string delivery_boy_phone_no { get; set; }
        public string sub_delivery_boy_phone_no { get; set; }
        public string clinic_name { get; set; }
        public string area_name { get; set; }
        public Guid? patient_gu_id { get; set; }

        public long? crm_by { get; set; }
        public string crm_emp_name { get; set; }
        public string communication_emp_name { get; set; }
        public DateTime? crm_datetime { get; set; }
        public long? sub_assigned_by { get; set; }
        public string sub_assigned_emp_name { get; set; }
        public DateTime? sub_assigned_datetime { get; set; }
        public DateTime? sub_shipped_datetime { get; set; }
        public string sub_start_location { get; set; }
        public DateTime? sub_delivery_datetime { get; set; }
        public string sub_end_location { get; set; }
        public string sub_delivery_emp_name { get; set; }
        public string commitment_type { get; set; }
        public long[]? partial_item_id { get; set; }
        public string requested_remarks { get; set; }
        public string approval_remarks { get; set; }
        public string ordered_remarks { get; set; }
        public string crm_remarks { get; set; }
        public string recived_remarks { get; set; }
        public long? main_commitment_id { get; set; }
        public DateTime? patient_recived_datetime { get; set; }
        public string without_otp_reason { get; set; }
        public string courier_type { get; set; }
        public string sub_courier_type { get; set;}
        public string dispatch_mode { get; set; }
        public string sub_dispatch_mode { get; set; }
        public List<Commitment_Request_Item_ResDTO> commitment_items { get; set; }


        #region Query
        internal static string commitment_mast_select()
        {

            return $@"SELECT a.commitment_id, a.patient_id, a.clinic_id, a.address_id, a.phone_no, a.requested_by, a.requested_datetime, a.approved_by,
                    a.approved_datetime, a.ordered_by, a.ordered_datetime, a.crm_by, a.crm_datetime, a.received_by, a.received_datetime, a.assigned_by, a.assigned_datetime,
                    a.shipped_datetime, a.delivery_datetime, a.hold_datetime, a.cancelled_by, a.cancelled_datetime, a.expected_arrival_datetime,
                    a.customer_communication_id, a.communication_staff_id, a.communication_datetime, a.product_provided_type, a.patient_availability_datetime,
                    a.commitment_status, a.remarks, a.created_by,  a.delivered_by_id, a.hold_reason_id ,  a.hold_reason, a.verify_otp, a.commitment_type , a.patient_recived_datetime,
                     a.sub_assigned_by, a.sub_assigned_datetime, a.sub_shipped_datetime, a.sub_delivery_datetime, a.requested_remarks, a.approval_remarks, a.ordered_remarks, a.crm_remarks, a.recived_remarks, a.received_clinic_id,
                    b.patient_name, b.gu_id as patient_gu_id,a.courier_type,a.sub_courier_type,a.sub_dispatch_mode,a.dispatch_mode,
                    c.delivery_id,
                    c.emp_id, c.phone_no as delivery_boy_phone_no,
                    d.clinic_name, d.area_name
                    FROM {Tbl.commitment_mast} AS a
                                LEFT JOIN {Tbl.patients} AS b
                                ON a.patient_id = b.patient_id
                                LEFT JOIN {Tbl.delivery_details} AS c
                                ON a.commitment_id = c.commitment_id
                                LEFT JOIN {Tbl.clinic_master} AS d
                                ON a.clinic_id = d.clinic_id
                    WHERE  a.is_active = 1
                    AND(@commitment_id IS NULL OR a.commitment_id = @commitment_id)                    
                    order by c.delivery_id desc";
        }

        internal static string commitment_items_select()
        {
            return $@"SELECT item_id, commitment_id, product_code, product_name, wanted_qty, wanted_uom,  product_type, physical_stock, re_order_qty, approval_status, reject_notes,main_commitment_id, received_qty,
                    availability, supplier_id, non_availability_notes, purchase_qty, expected_arrival_datetime, arrival_datetime, created_by, created_datetime, deleted_by, deleted_datetime, is_active
                    FROM {Tbl.commitment_items}
                    WHERE commitment_id = @commitment_id;";
        }

        internal static string commitment_mast_insert()
        {
            return $@"INSERT INTO {Tbl.commitment_mast}
                    (patient_id, clinic_id, address_id, phone_no, requested_by, product_provided_type, requested_remarks,
                    commitment_status, remarks, created_by)
                    VALUES (@patient_id, @clinic_id, @address_id, @phone_no, @requested_by, @product_provided_type, @requested_remarks,
                    'requested', @remarks, @created_by);";
        }

        internal static string commitment_mast_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, address_id = @address_id, phone_no = @phone_no, remarks = @remarks, product_provided_type = @product_provided_type, requested_remarks = @requested_remarks
                    WHERE commitment_id = @commitment_id";
        }

        internal static string commitment_items_insert()
        {
            return $@"INSERT INTO {Tbl.commitment_items}
                    (commitment_id, product_code, product_name, wanted_qty, product_type, physical_stock, re_order_qty, created_by, wanted_uom)
                    VALUES (@commitment_id, @product_code, @product_name, @wanted_qty, @product_type, @physical_stock, @re_order_qty, @created_by, @wanted_uom);";
        }
        internal static string commitment_items_update()
        {
            return $@"UPDATE {Tbl.commitment_items}
                    SET product_code = @product_code, product_name = @product_name, wanted_qty = @wanted_qty, product_type = @product_type, physical_stock = @physical_stock, re_order_qty = @re_order_qty, wanted_uom = @wanted_uom
                    WHERE item_id = @item_id;";
        }

        internal static string commitment_mast_approved_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, address_id = @address_id, phone_no = @phone_no, remarks = @remarks, commitment_status = @commitment_status, approval_remarks = @approval_remarks,
                    approved_by = @approved_by, approved_datetime = @approved_datetime
                    WHERE commitment_id = @commitment_id";
        }

        internal static string commitment_items_approved_insert()
        {
            return $@"INSERT INTO {Tbl.commitment_items}
                    (commitment_id, product_code, product_name, wanted_qty, product_type, physical_stock, re_order_qty, approval_status, created_by, reject_notes)
                    VALUES (@commitment_id, @product_code, @product_name, @wanted_qty, @product_type, @physical_stock, @re_order_qty, @approval_status, @created_by, @reject_notes);";
        }

        internal static string commitment_items_approved_update()
        {
            return $@"UPDATE {Tbl.commitment_items}
                    SET product_code = @product_code, product_name = @product_name, re_order_qty = @re_order_qty , approval_status = @approval_status, reject_notes = @reject_notes
                    WHERE item_id = @item_id;";
        }


        internal static string commitment_mast_ordered_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, address_id = @address_id, phone_no = @phone_no, remarks = @remarks, commitment_status = @commitment_status, ordered_remarks = @ordered_remarks,
                    ordered_by = @ordered_by, ordered_datetime = @ordered_datetime
                    WHERE commitment_id = @commitment_id";
        }

        internal static string commitment_items_ordered_update()
        {
            return $@"UPDATE {Tbl.commitment_items}
                    SET product_code = @product_code, product_name = @product_name, availability = @availability,
                    supplier_id = @supplier_id, expected_arrival_datetime = @expected_arrival_datetime, non_availability_notes = @non_availability_notes, purchase_qty = @purchase_qty
                    WHERE item_id = @item_id;";
        }

        internal static string commitment_mast_CRM_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, address_id = @address_id, phone_no = @phone_no, remarks = @remarks, commitment_status = @commitment_status, crm_remarks = @crm_remarks,
                    crm_by = @crm_by, crm_datetime = @crm_datetime, customer_communication_id = @customer_communication_id, communication_staff_id = @communication_staff_id,
                    communication_datetime = @communication_datetime, patient_availability_datetime = @patient_availability_datetime, product_provided_type = @product_provided_type, commitment_type = @commitment_type
                    WHERE commitment_id = @commitment_id";
        }

        internal static string commitment_mast_Partial_insert()
        {
            return $@"INSERT INTO {Tbl.commitment_mast}
                        (patient_id, clinic_id, address_id, phone_no, requested_by, requested_datetime, approved_by, approved_datetime, ordered_by, ordered_datetime, communication_datetime, patient_availability_datetime,
                        crm_by, crm_datetime, customer_communication_id, communication_staff_id, product_provided_type, commitment_status, created_by, commitment_type, requested_remarks, approval_remarks, ordered_remarks, crm_remarks)
                        VALUES (@patient_id, @clinic_id, @address_id, @phone_no, @requested_by, @requested_datetime, @approved_by, @approved_datetime, @ordered_by, @ordered_datetime, @communication_datetime, @patient_availability_datetime,
                        @crm_by, @crm_datetime, @customer_communication_id, @communication_staff_id, @product_provided_type, @commitment_status, @created_by, @commitment_type, @requested_remarks, @approval_remarks, @ordered_remarks, @crm_remarks);";
        }
        internal static string commitment_items_Partial_item_update()
        {
            return $@"UPDATE {Tbl.commitment_items}
                    SET commitment_id = @main_commitment_id, main_commitment_id = @commitment_id, product_code = @product_code, product_name = @product_name,
                    wanted_qty = @wanted_qty, product_type = @product_type, physical_stock = @physical_stock, re_order_qty = @re_order_qty, created_by = @created_by,
                    wanted_uom = @wanted_uom, approval_status = @approval_status, availability = @availability, supplier_id = @supplier_id, expected_arrival_datetime = @expected_arrival_datetime,
                    reject_notes = @reject_notes, non_availability_notes = @non_availability_notes, purchase_qty = @purchase_qty
                    WHERE item_id = @item_id;";
        }

        internal static string commitment_mast_received_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, address_id = @address_id, phone_no = @phone_no, remarks = @remarks, commitment_status = @commitment_status, recived_remarks = @recived_remarks, received_clinic_id = @received_clinic_id,
                    received_by = @received_by, received_datetime = @received_datetime, customer_communication_id = @customer_communication_id, communication_staff_id = @communication_staff_id,
                    communication_datetime = @communication_datetime, patient_availability_datetime = @patient_availability_datetime, product_provided_type = @product_provided_type
                    WHERE commitment_id = @commitment_id";
        }

        internal static string commitment_items_received_update()
        {
            return $@"UPDATE {Tbl.commitment_items}
                    SET product_code = @product_code, product_name = @product_name, availability = @availability, received_qty = @received_qty,
                    supplier_id = @supplier_id, expected_arrival_datetime = @expected_arrival_datetime, arrival_datetime = @arrival_datetime
                    WHERE item_id = @item_id;";
        }

        internal static string delivery_details_insert()
        {
            return $@"INSERT INTO {Tbl.delivery_details}
                    (clinic_id, emp_id, commitment_id, phone_no, delivery_status)
                    VALUES(@clinic_id, @emp_id, @commitment_id, @delivery_boy_phone_no, @commitment_status)";
        }

        internal static string delivery_details_update()
        {
            return $@"UPDATE {Tbl.delivery_details}
                    SET clinic_id = @clinic_id, emp_id = @emp_id, phone_no = @delivery_boy_phone_no, delivery_status = @commitment_status
                    WHERE delivery_id = @delivery_id AND commitment_id = @commitment_id;";
        }

        internal static string commitment_mast_assigned_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET patient_id = @patient_id, address_id = @address_id, phone_no = @phone_no, remarks = @remarks, commitment_status = @commitment_status,dispatch_mode = @dispatch_mode,
                    received_datetime = @received_datetime, customer_communication_id = @customer_communication_id, communication_staff_id = @communication_staff_id,
                    communication_datetime = @communication_datetime, patient_availability_datetime = @patient_availability_datetime, product_provided_type = @product_provided_type,
                    shipped_datetime = null, hold_datetime = null, cancelled_datetime = null,  hold_reason_id = null, verify_otp = null, assigned_by = @assigned_by, assigned_datetime = @assigned_datetime
                    WHERE commitment_id = @commitment_id";
        }

        internal static string commitment_mast_sub_assigned_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET patient_id = @patient_id, address_id = @address_id, phone_no = @phone_no, remarks = @remarks, commitment_status = @commitment_status,sub_dispatch_mode = @dispatch_mode,
                    received_datetime = @received_datetime, customer_communication_id = @customer_communication_id, communication_staff_id = @communication_staff_id,
                    communication_datetime = @communication_datetime, patient_availability_datetime = @patient_availability_datetime, product_provided_type = @product_provided_type,
                    shipped_datetime = null, hold_datetime = null, cancelled_datetime = null,  hold_reason_id = null, verify_otp = null, sub_assigned_by = @sub_assigned_by, sub_assigned_datetime = @sub_assigned_datetime
                    WHERE commitment_id = @commitment_id";
        }

        internal static string commitment_mast_cancelled_update()
        {
            return $@"UPDATE {Tbl.commitment_mast}
                    SET remarks = @remarks, commitment_status = @commitment_status,
                    cancelled_by = @cancelled_by, cancelled_datetime = @cancelled_datetime
                    WHERE commitment_id = @commitment_id";
        }

        internal static string delivery_details_cancelled_update()
        {
            return $@"UPDATE {Tbl.delivery_details}
                    SET clinic_id = @clinic_id, emp_id = @emp_id, phone_no = @phone_no, delivery_status = @commitment_status, canceled_datetime = @cancelled_datetime
                    WHERE commitment_id = @commitment_id;";
        }

        internal static string update_sub_courier_query()
        {
            return $@"UPDATE tbl_commitment_mast
                    SET
                    sub_dispatch_mode = @dispatch_mode,
                    sub_courier_type = @courier_type,
                    sub_shipped_datetime =@sub_shipped_datetime,
                    sub_assigned_datetime = @sub_assigned_datetime,
                    sub_assigned_by = @created_by,
                    commitment_status=@commitment_status
                    WHERE commitment_id = @commitment_id;";
        }

        internal static string update_courier_query()
        {
            return $@"UPDATE tbl_commitment_mast
                    SET
                 dispatch_mode = @dispatch_mode,
                 courier_type = @courier_type,
                 assigned_by = @created_by,
                assigned_datetime = @assigned_datetime,
                 shipped_datetime = @shipped_datetime,
                commitment_status=@commitment_status
                WHERE commitment_id = @commitment_id;";
        }
        internal static string update_reached_pharmacy_delivery()
        {
            return $@"
        UPDATE tbl_commitment_mast
        SET
            commitment_status = @commitment_status,
            sub_delivery_datetime = GETDATE()
        WHERE commitment_id = @commitment_id;";
        }
        internal static string update_reached_customer_query()
        {
            return $@"UPDATE tbl_commitment_mast SET  commitment_status=@commitment_status,delivery_datetime=GETDATE()	 WHERE commitment_id=@commitment_id;";
        }

        #endregion
    }


    public class Commitment_Request_Item_ResDTO
    {
        public long? item_id { get; set; }
        public long? commitment_id { get; set; }
        public string product_code { get; set; }
        public string product_name { get; set; }
        public string wanted_qty { get; set; }
        public string product_type { get; set; }
        public string physical_stock { get; set; }
        public string re_order_qty { get; set; }
        public string approval_status { get; set; }
        public string availability { get; set; }
        public string received_qty { get; set; }
        public long? supplier_id { get; set; }
        public DateTime? expected_arrival_datetime { get; set; }
        public DateTime? arrival_datetime { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public long? main_commitment_id { get; set; }
        public string wanted_uom { get; set; }
        public string reject_notes { get; set; }
        public string non_availability_notes { get; set; }
        public string purchase_qty { get; set; }
        public bool? is_active { get; set; }
    }

    public class Get_Commitment_Request_ListReqDTO
    {
        public long? commitment_id { get; set; }
        public long? patient_id { get; set; }
        public long? clinic_id { get; set; }
        public string phone_no { get; set; }
        public string commitment_status { get; set; }
        public string product_provided_type { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        #region Query

        internal static string commitment_mast_select(Get_Commitment_Request_ListReqDTO obj)
        {
            obj.commitment_status = string.IsNullOrWhiteSpace(obj.commitment_status) ? "all" : obj.commitment_status.Trim().ToLower();

            string condition = $@" a.is_active = 1
                            AND (@commitment_id IS NULL OR a.commitment_id = @commitment_id)
                            AND (@clinic_id IS NULL OR a.clinic_id = @clinic_id)
                            
AND (
    @phone_no IS NULL
    OR LTRIM(RTRIM(@phone_no)) = ''
    OR a.phone_no LIKE @phone_no + '%'
    OR CAST(a.commitment_id AS NVARCHAR(20)) LIKE @phone_no + '%'
    OR b.patient_name LIKE @phone_no + '%'
)
                            AND (@product_provided_type IS NULL OR a.product_provided_type = @product_provided_type)
                            AND (@from_date IS NULL OR a.requested_datetime >= CAST(@from_date AS DATETIME))
                            AND (@to_date IS NULL OR a.requested_datetime < DATEADD(DAY, 1, CAST(@to_date AS DATETIME)))
                            AND (
                                @commitment_status IS NULL OR @commitment_status = '' OR @commitment_status = 'all'

                                -- Normal status filter
                                OR (
                                    @commitment_status NOT IN ('assigned_pharmacy', 'shipped_pharmacy', 'delivered_pharmacy')
                                    AND a.commitment_status = @commitment_status
                                    AND NOT (
                                        a.product_provided_type = 'Counter to Home delivery'
                                        AND a.assigned_datetime IS NULL
                                        AND a.cancelled_datetime IS NULL
                                        AND (
                                            a.sub_assigned_datetime IS NOT NULL
                                            OR a.sub_shipped_datetime IS NOT NULL
                                            OR a.sub_delivery_datetime IS NOT NULL
                                        )
                                    )
                                    AND NOT (
                                        a.product_provided_type = 'Counter Pickup'
                                        AND a.patient_recived_datetime IS NULL
                                        AND a.delivery_datetime IS NOT NULL
                                        AND a.cancelled_datetime IS NULL
                                    )
                                )

                                -- Assigned (Pharmacy)
                                OR (
                                    @commitment_status = 'assigned_pharmacy'
                                    AND a.product_provided_type = 'Counter to Home delivery'
                                    AND a.assigned_datetime IS NULL
                                    AND a.cancelled_datetime IS NULL
                                    AND a.sub_assigned_datetime IS NOT NULL
                                    AND a.sub_shipped_datetime IS NULL
                                    AND a.sub_delivery_datetime IS NULL
                                )

                                -- Shipped (Pharmacy)
                                OR (
                                    @commitment_status = 'shipped_pharmacy'
                                    AND a.product_provided_type = 'Counter to Home delivery'
                                    AND a.assigned_datetime IS NULL
                                    AND a.cancelled_datetime IS NULL
                                    AND a.sub_shipped_datetime IS NOT NULL
                                    AND a.sub_delivery_datetime IS NULL
                                )

                                -- Delivered (Pharmacy) - Counter to Home delivery
                                OR (
                                    @commitment_status = 'delivered_pharmacy'
                                    AND a.product_provided_type = 'Counter to Home delivery'
                                    AND a.assigned_datetime IS NULL
                                    AND a.cancelled_datetime IS NULL
                                    AND a.sub_delivery_datetime IS NOT NULL
                                )

                                -- Delivered (Pharmacy) - Counter Pickup
                                OR (
                                    @commitment_status = 'delivered_pharmacy'
                                    AND a.product_provided_type = 'Counter Pickup'
                                    AND a.patient_recived_datetime IS NULL
                                    AND a.delivery_datetime IS NOT NULL
                                    AND a.cancelled_datetime IS NULL
                                )
                            )";
            string tableName = $@"{Tbl.commitment_mast} AS a
                                LEFT JOIN {Tbl.patients} AS b
                                ON a.patient_id = b.patient_id
                                LEFT JOIN {Tbl.clinic_master} AS d
                                ON a.clinic_id = d.clinic_id";

            return $@"SELECT COUNT(1) as totalRecord 
                       FROM {tableName}
                       WHERE {condition};
                       SELECT a.commitment_id, a.patient_id, a.clinic_id, a.address_id, a.phone_no, a.requested_by, a.requested_datetime, a.approved_by,
                           a.approved_datetime, a.ordered_by, a.ordered_datetime, a.crm_by, a.crm_datetime, a.commitment_type, a.received_by, a.received_datetime, a.assigned_by, a.assigned_datetime,
                           a.shipped_datetime, a.delivery_datetime, a.hold_datetime, a.cancelled_by, a.cancelled_datetime, a.expected_arrival_datetime,
                           a.customer_communication_id, a.communication_staff_id, a.communication_datetime, a.product_provided_type, a.patient_availability_datetime,
                           a.requested_remarks, a.approval_remarks, a.ordered_remarks, a.crm_remarks, a.recived_remarks, a.patient_recived_datetime,
                           a.commitment_status, a.remarks, a.created_by, a.delivered_by_id, a.hold_reason_id, a.hold_reason, a.verify_otp, a.sub_assigned_by, a.sub_assigned_datetime, a.sub_shipped_datetime, a.sub_delivery_datetime,
                           b.patient_name, a.courier_type,a.sub_courier_type,a.sub_dispatch_mode,a.dispatch_mode,                   
                           d.clinic_name, d.area_name
                       FROM {tableName}
                       WHERE {condition}
                       ORDER BY {obj.sortColumn} {obj.orderBy}
                       OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }
        internal static string delivery_details_select()
        {
            return $@"select delivery_id, emp_id, phone_no as delivery_boy_phone_no, start_location, CONCAT(location_latitude, ', ', location_longitude) as end_location, without_otp_reason
                        from {Tbl.delivery_details}
                        where commitment_id  = @commitment_id;";
        }

        #endregion

    }

    public class Create_Bounce_RequestReqDTO
    {
        public long? bounce_id { get; set; }
        public long? patient_id { get; set; }
        public long? clinic_id { get; set; }
        public long? received_clinic_id { get; set; }
        public string phone_no { get; set; }
        public long? requested_by { get; set; }
        public string requested_emp_name { get; set; }
        public DateTime? requested_datetime { get; set; }
        public long? approved_by { get; set; }
        public string approved_emp_name { get; set; }
        public DateTime? approved_datetime { get; set; }
        public long? ordered_by { get; set; }
        public string ordered_emp_name { get; set; }
        public DateTime? ordered_datetime { get; set; }
        public long? received_by { get; set; }
        public string received_emp_name { get; set; }
        public DateTime? received_datetime { get; set; }
        public long? assigned_by { get; set; }
        public string assigned_emp_name { get; set; }
        public DateTime? assigned_datetime { get; set; }
        public DateTime? shipped_datetime { get; set; }
        public string start_location { get; set; }
        public DateTime? delivery_datetime { get; set; }
        public string end_location { get; set; }
        public string delivery_emp_name { get; set; }
        public DateTime? hold_datetime { get; set; }
        public long? cancelled_by { get; set; }
        public string cancelled_emp_name { get; set; }
        public DateTime? cancelled_datetime { get; set; }
        public DateTime? expected_arrival_datetime { get; set; }
        public string product_provided_type { get; set; }
        public string bounce_status { get; set; }
        public string remarks { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }

        public int? delivered_by_id { get; set; }
        public int? hold_reason_id { get; set; }
        public string hold_reason { get; set; }
        public int? verify_otp { get; set; }
        public string patient_name { get; set; }
        public long? delivery_id { get; set; }
        public long? emp_id { get; set; }
        public string delivery_boy_phone_no { get; set; }
        public string clinic_name { get; set; }
        public string area_name { get; set; }
        public Guid? patient_gu_id { get; set; }
        public string bounce_type { get; set; }
        public long[]? partial_item_id { get; set; }
        public string requested_remarks { get; set; }
        public string approval_remarks { get; set; }
        public string ordered_remarks { get; set; }
        public string crm_remarks { get; set; }
        public string recived_remarks { get; set; }
        public long? main_bounce_id { get; set; }
        public List<Bounce_Request_Item_ResDTO> bounce_items { get; set; }

        #region Query
        internal static string bounce_items_select()
        {
            return $@"SELECT item_id, bounce_id, product_code, product_name, wanted_qty, wanted_uom,  product_type, physical_stock, re_order_qty, approval_status, reject_notes,main_bounce_id, received_qty,
                    availability, supplier_id, non_availability_notes, purchase_qty, expected_arrival_datetime, arrival_datetime, created_by, created_datetime, deleted_by, deleted_datetime, is_active
                    FROM {Tbl.bounce_items}
                    WHERE bounce_id = @bounce_id;";
        }

        internal static string bounce_mast_insert()
        {
            return $@"INSERT INTO {Tbl.bounce_mast}
                    (patient_id, clinic_id,  phone_no, requested_by, product_provided_type, requested_remarks, bounce_type,
                    bounce_status, remarks, created_by)
                    VALUES (@patient_id, @clinic_id, @phone_no, @requested_by, @product_provided_type, @requested_remarks, @bounce_type,
                    'requested', @remarks, @created_by);";

        }
        internal static string bounce_items_insert()
        {
            return $@"INSERT INTO {Tbl.bounce_items}
                    (bounce_id, product_code, product_name, wanted_qty, product_type, physical_stock, re_order_qty, created_by, wanted_uom)
                    VALUES (@bounce_id, @product_code, @product_name, @wanted_qty, @product_type, @physical_stock, @re_order_qty, @created_by, @wanted_uom);";
        }

        internal static string delivery_details_update()
        {
            return $@"UPDATE {Tbl.delivery_details}
                    SET clinic_id = @clinic_id, emp_id = @emp_id, phone_no = @delivery_boy_phone_no, delivery_status = @bounce_status
                    WHERE delivery_id = @delivery_id AND bounce_id = @bounce_id;";
        }
        internal static string bounce_mast_select()
        {

            return $@"SELECT a.bounce_id, a.patient_id, a.clinic_id, a.phone_no, a.requested_by, a.requested_datetime, a.approved_by,
                    a.approved_datetime, a.ordered_by, a.ordered_datetime, a.received_by, a.received_datetime, a.assigned_by, a.assigned_datetime,
                    a.shipped_datetime, a.delivery_datetime, a.hold_datetime, a.cancelled_by, a.cancelled_datetime, a.expected_arrival_datetime, a.product_provided_type, 
                    a.bounce_status, a.remarks, a.created_by, a.delivered_by_id, a.hold_reason_id ,  a.hold_reason, a.verify_otp, a.bounce_type ,
                    a.requested_remarks, a.approval_remarks, a.ordered_remarks, a.recived_remarks, a.received_clinic_id,
                    b.patient_name, b.gu_id as patient_gu_id,
                    c.delivery_id,
                    c.emp_id, c.phone_no as delivery_boy_phone_no,
                    d.clinic_name, d.area_name
                    FROM {Tbl.bounce_mast} AS a
                                LEFT JOIN {Tbl.patients} AS b
                                ON a.patient_id = b.patient_id
                                LEFT JOIN {Tbl.delivery_details} AS c
                                ON a.bounce_id = c.bounce_id
                                LEFT JOIN {Tbl.clinic_master} AS d
                                ON a.clinic_id = d.clinic_id
                    WHERE  a.is_active = 1
                    AND(@bounce_id IS NULL OR a.bounce_id = @bounce_id)                    
                    order by c.delivery_id desc";
        }

        internal static string bounce_mast_update()
        {
            return $@"UPDATE {Tbl.bounce_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, phone_no = @phone_no, remarks = @remarks, product_provided_type = @product_provided_type, requested_remarks = @requested_remarks
                    WHERE bounce_id = @bounce_id";
        }

        internal static string bounce_items_update()
        {
            return $@"UPDATE {Tbl.bounce_items}
                    SET product_code = @product_code, product_name = @product_name, wanted_qty = @wanted_qty, product_type = @product_type, physical_stock = @physical_stock, re_order_qty = @re_order_qty, wanted_uom = @wanted_uom
                    WHERE item_id = @item_id;";
        }


        internal static string bounce_mast_approved_update()
        {
            return $@"UPDATE {Tbl.bounce_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, phone_no = @phone_no, remarks = @remarks, bounce_status = @bounce_status, approval_remarks = @approval_remarks, bounce_type = @bounce_type,
                    approved_by = @approved_by, approved_datetime = @approved_datetime
                    WHERE bounce_id = @bounce_id";
        }

        internal static string bounce_items_approved_insert()
        {
            return $@"INSERT INTO {Tbl.bounce_items}
                    (bounce_id, product_code, product_name, wanted_qty, product_type, physical_stock, re_order_qty, approval_status, created_by, reject_notes)
                    VALUES (@bounce_id, @product_code, @product_name, @wanted_qty, @product_type, @physical_stock, @re_order_qty, @approval_status, @created_by, @reject_notes);";
        }

        internal static string bounce_items_approved_update()
        {
            return $@"UPDATE {Tbl.bounce_items}
                    SET product_code = @product_code, product_name = @product_name, re_order_qty = @re_order_qty , approval_status = @approval_status, reject_notes = @reject_notes
                    WHERE item_id = @item_id;";
        }



        internal static string bounce_mast_ordered_update()
        {
            return $@"UPDATE {Tbl.bounce_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, phone_no = @phone_no, remarks = @remarks, bounce_status = @bounce_status, ordered_remarks = @ordered_remarks,
                    ordered_by = @ordered_by, ordered_datetime = @ordered_datetime
                    WHERE bounce_id = @bounce_id";
        }

        internal static string bounce_items_ordered_update()
        {
            return $@"UPDATE {Tbl.bounce_items}
                    SET product_code = @product_code, product_name = @product_name, availability = @availability,
                    supplier_id = @supplier_id, expected_arrival_datetime = @expected_arrival_datetime, non_availability_notes = @non_availability_notes, purchase_qty = @purchase_qty
                    WHERE item_id = @item_id;";
        }


        internal static string bounce_mast_received_update()
        {
            return $@"UPDATE {Tbl.bounce_mast}
                    SET patient_id = @patient_id, clinic_id = @clinic_id, phone_no = @phone_no, remarks = @remarks, bounce_status = @bounce_status, recived_remarks = @recived_remarks, bounce_type = @bounce_type,
                    received_clinic_id = @received_clinic_id, received_by = @received_by, received_datetime = @received_datetime, product_provided_type = @product_provided_type
                    WHERE bounce_id = @bounce_id";
        }

        internal static string bounce_items_received_update()
        {
            return $@"UPDATE {Tbl.bounce_items}
                    SET product_code = @product_code, product_name = @product_name, availability = @availability, received_qty = @received_qty,
                    supplier_id = @supplier_id, expected_arrival_datetime = @expected_arrival_datetime, arrival_datetime = @arrival_datetime
                    WHERE item_id = @item_id;";
        }


        internal static string bounce_mast_Partial_insert()
        {
            return $@"INSERT INTO {Tbl.bounce_mast}
                        (patient_id, clinic_id,  phone_no, requested_by, requested_datetime, approved_by, approved_datetime, ordered_by, ordered_datetime,
                        product_provided_type, bounce_status, created_by,  requested_remarks, approval_remarks, ordered_remarks)
                        VALUES (@patient_id, @clinic_id, @phone_no, @requested_by, @requested_datetime, @approved_by, @approved_datetime, @ordered_by, @ordered_datetime,
                        @product_provided_type, @bounce_status, @created_by, @requested_remarks, @approval_remarks, @ordered_remarks);";
        }
        internal static string bounce_items_Partial_item_update()
        {
            return $@"UPDATE {Tbl.bounce_items}
                    SET bounce_id = @main_bounce_id, main_bounce_id = @bounce_id, product_code = @product_code, product_name = @product_name,
                    wanted_qty = @wanted_qty, product_type = @product_type, physical_stock = @physical_stock, re_order_qty = @re_order_qty, created_by = @created_by,
                    wanted_uom = @wanted_uom, approval_status = @approval_status, availability = @availability, supplier_id = @supplier_id, expected_arrival_datetime = @expected_arrival_datetime,
                    reject_notes = @reject_notes, non_availability_notes = @non_availability_notes, purchase_qty = @purchase_qty
                    WHERE item_id = @item_id;";
        }


        internal static string bounce_mast_assigned_update()
        {
            return $@"UPDATE {Tbl.bounce_mast}
                    SET patient_id = @patient_id,  phone_no = @phone_no, remarks = @remarks, bounce_status = @bounce_status,
                    received_datetime = @received_datetime, product_provided_type = @product_provided_type,
                    shipped_datetime = null, hold_datetime = null, cancelled_datetime = null,  hold_reason_id = null, verify_otp = null, assigned_by = @assigned_by, assigned_datetime = @assigned_datetime
                    WHERE bounce_id = @bounce_id";
        }

        internal static string delivery_details_insert()
        {
            return $@"INSERT INTO {Tbl.delivery_details}
                    (clinic_id, emp_id, bounce_id, phone_no, delivery_status)
                    VALUES(@clinic_id, @emp_id, @bounce_id, @delivery_boy_phone_no, @bounce_status)";
        }

        internal static string bounce_mast_cancelled_update()
        {
            return $@"UPDATE {Tbl.bounce_mast}
                    SET remarks = @remarks, bounce_status = @bounce_status,
                    cancelled_by = @cancelled_by, cancelled_datetime = @cancelled_datetime
                    WHERE bounce_id = @bounce_id";
        }

        internal static string delivery_details_cancelled_update()
        {
            return $@"UPDATE {Tbl.delivery_details}
                    SET clinic_id = @clinic_id, emp_id = @emp_id, phone_no = @phone_no, delivery_status = @bounce_status, canceled_datetime = @cancelled_datetime
                    WHERE bounce_id = @bounce_id;";
        }


        #endregion

    }


    public class Bounce_Request_Item_ResDTO
    {
        public long? item_id { get; set; }
        public long? bounce_id { get; set; }
        public string product_code { get; set; }
        public string product_name { get; set; }
        public string wanted_qty { get; set; }
        public string product_type { get; set; }
        public string physical_stock { get; set; }
        public string re_order_qty { get; set; }
        public string approval_status { get; set; }
        public string availability { get; set; }
        public long? supplier_id { get; set; }
        public string received_qty { get; set; }
        public DateTime? expected_arrival_datetime { get; set; }
        public DateTime? arrival_datetime { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public long? main_bounce_id { get; set; }
        public string wanted_uom { get; set; }
        public string reject_notes { get; set; }
        public string non_availability_notes { get; set; }
        public string purchase_qty { get; set; }
        public bool? is_active { get; set; }
    }


    public class Get_Bounce_Request_ListReqDTO
    {
        public long? bounce_id { get; set; }
        public long? patient_id { get; set; }
        public long? clinic_id { get; set; }
        public string phone_no { get; set; }
        public string bounce_status { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        #region Query

        internal static string bounce_mast_select(Get_Bounce_Request_ListReqDTO obj)
        {
            string condition = $@" a.is_active = 1
                    AND(@bounce_id IS NULL OR a.bounce_id = @bounce_id)
                    AND (@clinic_id IS NULL OR a.clinic_id = @clinic_id)
                    AND (@phone_no IS NULL OR a.phone_no  LIKE '%'+@phone_no+'%')
                    AND (@bounce_status IS NULL OR a.bounce_status = @bounce_status)
                    AND  (@from_date IS NULL OR @to_date IS NULL OR
                    (requested_datetime BETWEEN CAST(@from_date AS DATETIME)  AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME))) ))";

            string tableName = $@"{Tbl.bounce_mast} AS a
                                LEFT JOIN {Tbl.patients} AS b
                                ON a.patient_id = b.patient_id
                                LEFT JOIN {Tbl.clinic_master} AS d
                                ON a.clinic_id = d.clinic_id";

            return $@"SELECT COUNT(1)  as totalRecord 
               FROM {tableName}
                WHERE {condition};
                SELECT a.bounce_id, a.patient_id, a.clinic_id, a.phone_no, a.requested_by, a.requested_datetime, a.approved_by,
                    a.approved_datetime, a.ordered_by, a.ordered_datetime, a.bounce_type, a.received_by, a.received_datetime, a.assigned_by, a.assigned_datetime,
                    a.shipped_datetime, a.delivery_datetime, a.hold_datetime, a.cancelled_by, a.cancelled_datetime, a.expected_arrival_datetime,a.product_provided_type,
                    a.requested_remarks, a.approval_remarks, a.ordered_remarks, a.recived_remarks,
                    a.bounce_status, a.remarks, a.created_by,  a.delivered_by_id,a.hold_reason_id ,  a.hold_reason, a.verify_otp,
                    b.patient_name,                    
                    d.clinic_name, d.area_name
                    FROM {tableName}
                    WHERE {condition}
                    ORDER BY {obj.sortColumn} {obj.orderBy}
                    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }

        internal static string delivery_details_select()
        {
            return $@"select delivery_id, emp_id, phone_no as delivery_boy_phone_no, start_location, CONCAT(location_latitude, ', ', location_longitude) as end_location
                        from {Tbl.delivery_details}
                        where bounce_id  = @bounce_id;";
        }

        #endregion

    }

    //rol

    public class Rol_Excel_Insert_ResDTO
    {
        public IFormFile file { get; set; }
        public long? rol_id { get; set; }
        public string rol_status { get; set; }
        public DateTime? uploaded_datetime { get; set; }
        public string product_type { get; set; }
        public long? clinic_id { get; set; }

        public long? uploaded_by { get; set; }
        public long? created_by { get; set; }
        public List<Rol_Update_Item_ResDTO> rol_items { get; set; }
        public List<Rol_Draft_items_ResDTO> rol_draft_items { get; set; }
        public static string rol_mast_insert()
        {
            return $@"insert into  {Tbl.rol_mast} (rol_status,requested_datetime,requested_by,created_by,product_type,clinic_id,order_type) 
              values (@rol_status,@requested_datetime,@requested_by,@created_by,@product_type,@clinic_id,@order_type)";
        }
    }

    public class Rol_Update_Item_Master_ResDTO
    {
        public long? rol_id { get; set; }
        public string product_type { get; set; }
        public string rol_status { get; set; }
        public DateTime? uploaded_datetime { get; set; }
        public long? uploaded_by { get; set; }
        public DateTime? requested_datetime { get; set; }
        public long? requested_by { get; set; }
        public string? requested_remarks { get; set; }
        public DateTime? approved_datetime { get; set; }
        public long? approved_by { get; set; }
        public string approval_remarks { get; set; }
        public DateTime? ordered_datetime { get; set; }
        public long? ordered_by { get; set; }
        public string ordered_remarks { get; set; }
        public DateTime? received_datetime { get; set; }
        public long? received_by { get; set; }
        public string received_remarks { get; set; }
        public DateTime? cancelled_datetime { get; set; }
        public long? cancelled_by { get; set; }
        public string cancel_remarks { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public int? is_active { get; set; }
        public string remarks { get; set; }
        public long? clinic_id { get; set; }
        public string order_type { get; set; }
        public List<Rol_Update_Item_ResDTO>? rol_items { get; set; }
        public List<Rol_Draft_items_ResDTO>? rol_draft_items { get; set; }
        public static string Rol_Mast_List_Get_Query()
        {
            return $@"select rol_id,product_type,rol_status,uploaded_datetime,uploaded_by,requested_datetime,requested_by,requested_remarks,approved_datetime,
approved_by,approval_remarks,ordered_datetime,ordered_by,ordered_remarks,received_datetime,received_by,received_remarks,
cancelled_datetime,cancelled_by,cancel_remarks,created_datetime from {Tbl.rol_mast} where rol_id=@rol_id";
        }
        public static string Rol_Update_Request_Query()
        {
            return $@"update {Tbl.rol_mast} set rol_status=@rol_status,requested_datetime=@requested_datetime,requested_by=@requested_by,requested_remarks=@remarks,product_type=@product_type
             where rol_id=@rol_id";
        }

        public static string Rol_Update_Approved_Query()
        {
            return $@"update {Tbl.rol_mast} set rol_status=@rol_status,approved_datetime=@approved_datetime,approved_by=@approved_by,approval_remarks=@remarks where rol_id=@rol_id;";
        }
        public static string Rol_Update_Ordered_Query()
        {
            return $@"update {Tbl.rol_mast} set rol_status=@rol_status, ordered_datetime=@ordered_datetime,ordered_by=@ordered_by,ordered_remarks=@remarks where rol_id=@rol_id;";
        }
        public static string Rol_Update_Received_Query()
        {
            return $@"update {Tbl.rol_mast} set rol_status=@rol_status,received_by=@received_by,received_datetime=@received_datetime,received_remarks=@remarks where rol_id=@rol_id";
        }
        public static string Rol_Update_Cancel_Query()
        {
            return $@"update {Tbl.rol_mast} 
                    set rol_status=@rol_status,cancelled_datetime=@cancelled_datetime,cancelled_by=@cancelled_by,cancel_remarks=@remarks
                         where rol_id = @rol_id;";
        }



    }
    public class Rol_Update_Item_ResDTO
    {

        public long? rol_item_id { get; set; }
        public long? rol_id { get; set; }
        public string product_code { get; set; }
        public string product_name { get; set; }
        public string product_type { get; set; }
        public string warehouse_stock { get; set; }
        public int wanted_qty { get; set; }
        public string sale_unit { get; set; }
        public string approval_status { get; set; }
        public string approval_qty { get; set; }
        public string reject_notes { get; set; }
        public string availability { get; set; }
        public string purchase_qty { get; set; }
        public string non_availability_notes { get; set; }
        public long? supplier_id { get; set; }
        public DateTime? expected_arrival_datetime { get; set; }
        public string received_status { get; set; }
        public string received_qty { get; set; }
        public DateTime? received_datetime { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public int? is_active { get; set; }


        public static string rol_items_insert()
        {
            return $@"insert into {Tbl.rol_items} (rol_id,product_code,product_name,warehouse_stock,wanted_qty,product_type,sale_unit,created_by) 
         values (@rol_id,@product_code,@product_name,@warehouse_stock,@wanted_qty,@product_type,@sale_unit,@created_by);";
        }

        public static string Rol_Items_Approved_Query()
        {
            return $@"update {Tbl.rol_items} set approval_qty=@approval_qty,approval_status=@approval_status,reject_notes=@reject_notes where rol_item_id=@rol_item_id;
";
        }
        public static string Rol_Items_Ordered_Query()
        {
            return $@"update {Tbl.rol_items} set availability =@availability,purchase_qty=@purchase_qty,non_availability_notes=@non_availability_notes,supplier_id=@supplier_id,
            expected_arrival_datetime=@expected_arrival_datetime where rol_item_id=@rol_item_id;";
        }
        public static string Rol_Items_Received_Query()
        {
            return $@"update  tbl_rol_items set received_status=@received_status,received_qty=@received_qty,received_datetime=@received_datetime where rol_item_id=@rol_item_id";
        }
        public static string Get_Rol_Ordered_Items_Available_Query()
        {
            return $@"select a.rol_item_id,a.rol_id,a.product_code,a.product_name,a.warehouse_stock,
            a.wanted_qty,a.sale_unit,a.approval_status,a.approval_qty, a.reject_notes,
            a.availability,a.purchase_qty,a.non_availability_notes,a.supplier_id,a.expected_arrival_datetime,a.received_status,
            a.approval_qty,a.received_datetime from tbl_rol_items as a where rol_id=@rol_id and availability='Available';";
        }


    }

    public class Get_Rol_Request_ListReqDTO
    {
        public long? search_key { get; set; }
        public string product_type { get; set; }
        public string rol_status { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public string orderBy { get; set; } = "DESC";
        public int? pageNumber { get; set; }
        public int? pageSize { get; set; }
        public int? offset => (pageNumber - 1) * pageSize;
        public string order_type { get; set; }

        public static string Rol_List_Get_Query(Get_Rol_Request_ListReqDTO obj)
        {
            string condition = $@" (@search_key IS NULL OR a.rol_id  = @search_key )
                            AND (@product_type IS NULL OR a.product_type = @product_type)
                          AND (@rol_status IS NULL OR a.rol_status = @rol_status)
                             AND(
                                 @from_date IS NULL
                                OR @to_date IS NULL
                                OR a.created_datetime >= CAST(@from_date AS DATE)
                                AND a.created_datetime < DATEADD(DAY, 1, CAST(@to_date AS DATE))
                                 ) AND a.is_active=1 AND a.order_type=@order_type";

            string tablename = $@"{Tbl.rol_mast} AS a
LEFT JOIN {Tbl.employee_master} AS u  ON a.uploaded_by = u.emp_id 
LEFT JOIN {Tbl.employee_master} AS r  ON a.requested_by = r.emp_id 
LEFT JOIN {Tbl.employee_master} AS ap ON a.approved_by = ap.emp_id 
LEFT JOIN {Tbl.employee_master} AS o  ON a.ordered_by = o.emp_id 
LEFT JOIN {Tbl.employee_master} AS c  ON a.cancelled_by = c.emp_id 
LEFT JOIN {Tbl.employee_master} AS re ON a.received_by = re.emp_id ";

            return $@"SELECT COUNT(1)  as totalRecord 
               FROM {tablename}
                WHERE {condition};SELECT a.*,
    u.emp_name  AS upload_emp_name,
    r.emp_name  AS requested_emp_name,
    ap.emp_name AS approved_emp_name,
    o.emp_name  AS ordered_emp_name,
    re.emp_name AS received_emp_name,
    c.emp_name AS cancelled_emp_name
FROM {tablename}
WHERE {condition}
   
ORDER BY rol_id {obj.orderBy}
OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }

        public static string Rol_Items_Get_Query()
        {
            return $@"select a.rol_item_id,a.rol_id,a.product_code,a.product_name,a.warehouse_stock,
a.wanted_qty,a.product_type,a.sale_unit,a.approval_status,a.approval_qty, a.reject_notes,
a.availability,a.purchase_qty,a.non_availability_notes,a.supplier_id,a.expected_arrival_datetime,a.received_status,
a.received_qty,a.received_datetime from tbl_rol_items as a where rol_id=@rol_id and is_active=1;";
        }
    }

    public class Get_Rol_Request_ListResDTO
    {
        public long? rol_id { get; set; }
        public string product_type { get; set; }
        public string rol_status { get; set; }
        public DateTime? uploaded_datetime { get; set; }
        public long? uploaded_by { get; set; }
        public DateTime? requested_datetime { get; set; }
        public long? requested_by { get; set; }
        public string requested_remarks { get; set; }
        public DateTime? approved_datetime { get; set; }
        public long? approved_by { get; set; }
        public string approval_remarks { get; set; }
        public DateTime? ordered_datetime { get; set; }
        public long? ordered_by { get; set; }
        public string ordered_remarks { get; set; }
        public DateTime? received_datetime { get; set; }
        public long? received_by { get; set; }
        public string received_remarks { get; set; }
        public DateTime? cancelled_datetime { get; set; }
        public long? cancelled_by { get; set; }
        public string cancelled_emp_name { get; set; }
        public string cancel_remarks { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool? is_active { get; set; }
        public long? clinic_id { get; set; }
        public string upload_emp_name { get; set; }
        public string requested_emp_name { get; set; }
        public string approved_emp_name { get; set; }
        public string ordered_emp_name { get; set; }
        public string received_emp_name { get; set; }
        public string order_type { get; set; }
        public List<Get_RolItem_Request_ListResDTO>? rol_items { get; set; }
        public List<Rol_Draft_items_ResDTO>? rol_draft_items { get; set; }


        #region Query


        internal static string rol_mast_select()
        {
            return $@"SELECT a.rol_id,a.product_type, a.clinic_id, a.requested_by, a.requested_datetime, a.approved_by,
                    a.approved_datetime, a.ordered_by, a.ordered_datetime, a.received_by, a.received_datetime,
                  a.cancelled_by, a.cancelled_datetime,
                    a.rol_status, a.created_by, 
                    a.requested_remarks, a.approval_remarks, a.ordered_remarks, 
                    b.clinic_name, b.area_name
                    FROM {Tbl.rol_mast} AS a
                                LEFT JOIN {Tbl.clinic_master} AS b
                                ON a.clinic_id = b.clinic_id
                    WHERE  a.is_active = 1
                    AND(@rol_id IS NULL OR a.rol_id = @rol_id)";
        }

        #endregion


    }

    public class Get_RolItem_Request_ListResDTO
    {
        public long? rol_item_id { get; set; }
        public long? rol_id { get; set; }
        public string product_code { get; set; }
        public string product_type { get; set; }
        public string product_name { get; set; }
        public string warehouse_stock { get; set; }
        public string wanted_qty { get; set; }
        public string sale_unit { get; set; }
        public string approval_status { get; set; }
        public string approval_qty { get; set; }
        public string reject_notes { get; set; }
        public string availability { get; set; }
        public string purchase_qty { get; set; }
        public string non_availability_notes { get; set; }
        public long? supplier_id { get; set; }
        public DateTime? expected_arrival_datetime { get; set; }
        public string received_status { get; set; }
        public string received_qty { get; set; }
        public DateTime? received_datetime { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool? is_active { get; set; }
        public List<Rol_Draft_items_ResDTO> draft_items { get; set; }
    }

}

public class Rol_Draft_items_ResDTO
{
    public long? rol_item_draft_id { get; set; }
    public long? rol_id { get; set; }
    public string product_code { get; set; }
    public string Product { get; set; }
    public string Department { get; set; }
    public string WarehouseStock { get; set; }
    public string OrderedQty { get; set; }
    public string SaleUnit { get; set; }
    public string RolQty { get; set; }
    public string Store { get; set; }
    public long? clinic_id { get; set; }
    public long? created_by { get; set; }

    public static string Rol_Draft_Items_Insert_Query()
    {
        return $@"insert into {Tbl.tbl_rol_items_draft} (rol_id,product_code,Product,Department,WarehouseStock,OrderedQty,SaleUnit,RolQty,Store,clinic_id,created_by)
        values (@rol_id,@product_code,@Product,@Department,@WarehouseStock,@OrderedQty,@SaleUnit,@RolQty,@Store,@clinic_id,@created_by);";
    }

    public static string Rol_Draft_Items_Get_Query()
    {
        return $@"select  rol_item_draft_id, rol_id,product_code,Product,Department,WarehouseStock,OrderedQty,SaleUnit,RolQty,Store,clinic_id from tbl_rol_items_draft where rol_id=@rol_id";
    }

    public static string Draft_Items_Get_Query()
    {
        return $@"SELECT * FROM tbl_rol_items_draft where rol_id=@rol_id and Product=@product_name";
    }

}

public class Create_Tele_Order_RequestReqDTO
{
    public long? tele_order_id { get; set; }
    public long? patient_id { get; set; }
    public string tele_order_status { get; set; }
    public string patient_ph { get; set; }
    public long? delivery_address_id { get; set; }
    public long? requested_by { get; set; }
    public DateTime? requested_datetime { get; set; }
    public string? requested_remarks { get; set; }
    public long? request_pharmacy_by { get; set; }
    public DateTime? request_pharmacy_datetime { get; set; }
    public string request_pharmacy_remarks { get; set; }
    public long? assigned_by { get; set; }
    public DateTime? assigned_datetime { get; set; }
    public long? shipped_by { get; set; }
    public DateTime? shipped_datetime { get; set; }
    public long? delivered_by { get; set; }
    public DateTime? delivered_datetime { get; set; }
    public long? hold_by { get; set; }
    public DateTime? hold_datetime { get; set; }
    public string hold_reason { get; set; }
    public DateTime? cancelled_datetime { get; set; }
    public long? cancelled_by { get; set; }
    public string cancel_remarks { get; set; }
    public string ws_bill_no { get; set; }
    public DateTime? patient_availability_datetime { get; set; }
    public long? clinic_id { get; set; }
    public long? communication_staff_id { get; set; }
    public long? delivered_by_id { get; set; }
    public long? delivery_id { get; set; }
    public long? created_by { get; set; }
    public string remarks { get; set; }
    public List<Update_Tele_Order_Items> tele_Order_Items { get; set; }
    public string delivery_boy_phone_no { get; set; }
    public string requested_role { get; set; }
    public string patient_name { get; set; }
    public string delivery_type { get; set; }
    public string courier_name { get; set; }
    public string user_type { get; set; }


    public static string Tele_Order_List_GetById_Query()
    {
        return $@"select a.tele_order_id,a.patient_id,a.tele_order_status,a.patient_ph,a.delivery_address_id,a.requested_by,a.requested_datetime,
a.requested_remarks,a.request_pharmacy_by,a.request_pharmacy_datetime,a.request_pharmacy_remarks,a.courier_name,a.delivery_type,
a.assigned_by,a.assigned_datetime,a.shipped_by,a.shipped_datetime,a.delivered_by,a.deleted_datetime,a.hold_by,a.hold_datetime,a.hold_reason,
a.cancelled_by,a.cancelled_datetime,a.cancel_remarks,a.ws_bill_no,a.patient_availability_datetime,a.clinic_id,a.communication_staff_id,
a.delivered_by_id,a.created_by,a.created_datetime, d.delivery_id,p.patient_name,a.requested_role
FROM {Tbl.tbl_tele_order_master} AS a
LEFT JOIN {Tbl.delivery_details} AS d 
ON a.tele_order_id = d.tele_order_id 
LEFT JOIN {Tbl.patients} AS p ON a.patient_id=p.patient_id WHERE a.tele_order_id = @tele_order_id";
    }
    public static string insert_tele_order_request()
    {
        return $@"INSERT INTO {Tbl.tbl_tele_order_master} (patient_id,tele_order_status,patient_ph,delivery_address_id,patient_availability_datetime,clinic_id,ws_bill_no,requested_by,
	requested_datetime,created_by,requested_remarks,requested_role,delivery_type,delivered_by_id,courier_name,shipped_datetime,assigned_datetime,assigned_by,shipped_by,communication_staff_id,request_pharmacy_remarks)
VALUES (@patient_id,@tele_order_status,@patient_ph,@delivery_address_id,@patient_availability_datetime,@clinic_id,@ws_bill_no,@requested_by,@requested_datetime,@created_by,
@requested_remarks,@requested_role,@delivery_type,@delivered_by_id,@courier_name,@shipped_datetime,@assigned_datetime,@assigned_by,@shipped_by,@communication_staff_id,@request_pharmacy_remarks);";
    }

    public static string update_tele_order_request()
    {
        return $@"update {Tbl.tbl_tele_order_master} set patient_id=@patient_id,tele_order_status=@tele_order_status,
patient_ph=@patient_ph,delivery_address_id=@delivery_address_id,patient_availability_datetime=@patient_availability_datetime,
clinic_id=@clinic_id,communication_staff_id=@communication_staff_id,ws_bill_no=@ws_bill_no,requested_by=@requested_by,requested_remarks=@requested_remarks,request_pharmacy_remarks=@request_pharmacy_remarks,hold_datetime=null,
delivery_type=@delivery_type,delivered_by_id=@delivered_by_id,courier_name=@courier_name,shipped_datetime=@shipped_datetime,assigned_datetime=@assigned_datetime,assigned_by=@assigned_by,shipped_by=@shipped_by
 where tele_order_id=@tele_order_id";
    }
    public static string Update_Tele_Order_AssignPharmacy_Query()
    {
        return $@"update {Tbl.tbl_tele_order_master} set patient_id=@patient_id,tele_order_status=@tele_order_status,
patient_ph=@patient_ph,delivery_address_id=@delivery_address_id,patient_availability_datetime=@patient_availability_datetime,
clinic_id=@clinic_id,communication_staff_id=@communication_staff_id,ws_bill_no=@ws_bill_no,request_pharmacy_by=@request_pharmacy_by,request_pharmacy_remarks=@remarks,
request_pharmacy_datetime=@request_pharmacy_datetime where tele_order_id=@tele_order_id ";
    }
    public static string Update_Tele_Order_AssignDelivery_Person_Query()
    {
        return $@"update {Tbl.tbl_tele_order_master} set patient_id=@patient_id,tele_order_status=@tele_order_status,
patient_ph=@patient_ph,delivery_address_id=@delivery_address_id,patient_availability_datetime=@patient_availability_datetime,
clinic_id=@clinic_id,communication_staff_id=@communication_staff_id,delivered_by_id=@delivered_by_id,ws_bill_no=@ws_bill_no,assigned_by=@assigned_by,
assigned_datetime=@assigned_datetime,shipped_by=null,shipped_datetime=null,hold_datetime=null,delivery_type=@delivery_type where tele_order_id=@tele_order_id ";
    }

    public static string Update_Tele_Order_Shipped_Query()
    {
        return $@"update {Tbl.tbl_tele_order_master} set tele_order_status=@tele_order_status,shipped_by=@shipped_by,
shipped_datetime=@shipped_datetime,delivery_type=@delivery_type,courier_name=@courier_name,ws_bill_no=@ws_bill_no where tele_order_id=@tele_order_id ";
    }
    public static string Update_Tele_Order_Delivered_Query()
    {
        return $@"update {Tbl.tbl_tele_order_master} set tele_order_status=@tele_order_status,
delivered_datetime=@delivered_datetime where tele_order_id=@tele_order_id  ";
    }
    public static string Update_Tele_Order_Cancelled_Query()
    {
        return $@"update {Tbl.tbl_tele_order_master} set tele_order_status=@tele_order_status,cancelled_by=@cancelled_by,
cancelled_datetime=@cancelled_datetime,cancel_remarks=@remarks where tele_order_id=@tele_order_id";
    }
    public static string Update_Tele_Order_Hold_Query()
    {
        return $@"update  {Tbl.tbl_tele_order_master} set tele_order_status=@tele_order_status,hold_by=@hold_by,
hold_datetime=@hold_datetime,hold_reason=@hold_reason where tele_order_id=@tele_order_id";
    }
    public static string Insert_Delivery_Dtl_Query()
    {
        return $@"	insert into {Tbl.delivery_details} (clinic_id, emp_id, tele_order_id, phone_no, delivery_status) values (@clinic_id,@delivered_by_id,@tele_order_id,@delivery_boy_phone_no,@tele_order_status)";
    }
    public static string Update_Delivery_Dtl_Query()
    {
        return $@"UPDATE {Tbl.delivery_details} 
SET clinic_id = @clinic_id, emp_id = @delivered_by_id, phone_no = @delivery_boy_phone_no, delivery_status = @tele_order_status
WHERE delivery_id = @delivery_id AND tele_order_id=@tele_order_id";
    }
    public static string Cancel_Delivery_Dtl_Query()
    {
        return $@"UPDATE {Tbl.delivery_details} 
SET  delivery_status = @tele_order_status
WHERE delivery_id = @delivery_id AND tele_order_id=@tele_order_id";
    }
}

public class Update_Tele_Order_Items
{
    public long? tele_order_item_id { get; set; }
    public long? tele_order_id { get; set; }
    public string? product_code { get; set; }
    public string product_name { get; set; }
    public string requested_qty { get; set; }
    public string given_qty { get; set; }
    public long? created_by { get; set; }

    public static string Tele_Order_Items_Select_Query()
    {
        return $@"select a.tele_order_id,a.tele_order_item_id,a.product_code,
a.product_name,a.requested_qty,a.given_qty,a.created_datetime
from {Tbl.tbl_tele_order_items} as a where a.tele_order_id=@tele_order_id and a.is_active=1";
    }

    public static string insert_tele_order_items()
    {
        return $@"INSERT INTO {Tbl.tbl_tele_order_items} (tele_order_id,product_code,product_name,requested_qty,given_qty,created_by)
VALUES (@tele_order_id,@product_code,@product_name,@requested_qty,@given_qty,@created_by);
";
    }
    public static string Update_Tele_Order_Items_Query()
    {
        return $@"update {Tbl.tbl_tele_order_items} set requested_qty=@requested_qty,given_qty=@given_qty where tele_order_item_id=@tele_order_item_id";
    }
    public static string Remove_Tele_Items_Query()
    {
        return $@"UPDATE {Tbl.tbl_tele_order_items} SET is_active = 0,deleted_by = @userId,deleted_datetime = @deleted_datetime WHERE tele_order_item_id IN @ids";
    }
}

public class Tele_Order_Response_ResDTO
{
    public long? tele_order_id { get; set; }
    public long? patient_id { get; set; }
    public string tele_order_status { get; set; }
    public string patient_ph { get; set; }
    public long? delivery_address_id { get; set; }
    public long? requested_by { get; set; }
    public DateTime? requested_datetime { get; set; }
    public string? requested_remarks { get; set; }
    public long? request_pharmacy_by { get; set; }
    public DateTime? request_pharmacy_datetime { get; set; }
    public string request_pharmacy_remarks { get; set; }
    public long? assigned_by { get; set; }
    public DateTime? assigned_datetime { get; set; }
    public long? shipped_by { get; set; }
    public DateTime? shipped_datetime { get; set; }
    public long? delivered_by { get; set; }
    public DateTime? delivered_datetime { get; set; }
    public long? hold_by { get; set; }
    public DateTime? hold_datetime { get; set; }
    public string hold_reason { get; set; }
    public DateTime? cancelled_datetime { get; set; }
    public long? cancelled_by { get; set; }
    public string cancel_remarks { get; set; }
    public string ws_bill_no { get; set; }
    public DateTime? patient_availability_datetime { get; set; }
    public long? clinic_id { get; set; }
    public long? communication_staff_id { get; set; }
    public long? delivered_by_id { get; set; }
    public long? created_by { get; set; }
    public string requested_emp_name { get; set; }
    public string requested_pharmacy_emp_name { get; set; }
    public string assigned_emp_name { get; set; }
    public string shipped_emp_name { get; set; }
    public string delivered_emp_name { get; set; }
    public string cancelled_emp_name { get; set; }
    public string assigned_delivery_emp_name { get; set; }
    public string patient_name { get; set; }
    public string area_name { get; set; }
    public DateTime? created_datetime { get; set; }
    public List<Update_Tele_Order_Items> tele_Order_Items { get; set; }
    public string requested_role { get; set; }
    public string delivery_type { get; set; }
    public string courier_name { get; set; }
    public string start_location { get; set; }
    public string end_location { get; set; }
    public string without_otp_reason { get; set; }
    public string communication_staff_name { get; set; }



}

public class Get_Tele_Order_ResDTO
{
    public long? tele_order_id { get; set; }
    public long? clinic_id { get; set; }
    public string patient_ph { get; set; }
    public string tele_order_status { get; set; }
    public DateTime? to_date { get; set; }
    public DateTime? from_date { get; set; }
    public string orderBy { get; set; } = "DESC";
    public int? pageNumber { get; set; }
    public int? pageSize { get; set; }
    public int? offset => (pageNumber - 1) * pageSize;
    public string delivery_type { get; set; }

    public static string Tele_Order_Get_Query(Get_Tele_Order_ResDTO obj)
    {
        string tablename = $@"{Tbl.tbl_tele_order_master} as a 
left join {Tbl.employee_master} as req_emp on a.requested_by=req_emp.emp_id
left join {Tbl.employee_master} as reqPharma_emp on a.request_pharmacy_by=reqPharma_emp.emp_id
left join {Tbl.employee_master} as assign_emp on a.assigned_by=assign_emp.emp_id
left join {Tbl.employee_master} as shipped_emp on a.shipped_by=shipped_emp.emp_id
left join {Tbl.employee_master} as cancel_emp on a.cancelled_by=cancel_emp.emp_id
left join {Tbl.employee_master} as delivered_emp on a.delivered_by=delivered_emp.emp_id
left join {Tbl.employee_master} as assign_del on a.delivered_by_id=assign_del.emp_id
left join {Tbl.employee_master} as commu_staff on a.communication_staff_id=commu_staff.emp_id


left join {Tbl.patients} as patient on a.patient_id=patient.patient_id
left join {Tbl.clinic_master} as clinic on a.clinic_id=clinic.clinic_id";

        string condition = $@"a.is_active = 1
AND(@tele_order_id IS NULL OR a.tele_order_id = @tele_order_id)
AND (@clinic_id IS NULL OR a.clinic_id = @clinic_id)
AND(@delivery_type IS NULL OR a.delivery_type = @delivery_type)
AND (@patient_ph IS NULL OR a.patient_ph  LIKE '%'+@patient_ph+'%')
AND (@tele_order_status IS NULL OR a.tele_order_status = @tele_order_status)
AND  (@from_date IS NULL OR @to_date IS NULL OR
(requested_datetime BETWEEN CAST(@from_date AS DATETIME)  AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME))) ))";

        return $@"SELECT COUNT(1)  as totalRecord FROM {tablename} WHERE {condition};
select a.tele_order_id,a.patient_id,a.tele_order_status,a.patient_ph,a.delivery_address_id,a.requested_by,a.requested_datetime,
a.requested_remarks,a.request_pharmacy_by,a.request_pharmacy_datetime,a.request_pharmacy_remarks,a.requested_role,a.courier_name,a.delivery_type,
a.assigned_by,a.assigned_datetime,a.shipped_by,a.shipped_datetime,a.delivered_by,a.delivered_datetime,a.hold_by,a.hold_datetime,a.hold_reason,
a.cancelled_by,a.cancelled_datetime,a.cancel_remarks,a.ws_bill_no,a.patient_availability_datetime,a.clinic_id,a.communication_staff_id,
a.delivered_by_id,a.created_by,a.created_datetime,req_emp.emp_name as requested_emp_name,reqPharma_emp.emp_name as requested_pharmacy_emp_name,
assign_emp.emp_name as assigned_emp_name,shipped_emp.emp_name as shipped_emp_name,delivered_emp.emp_name as delivered_emp_name,cancel_emp.emp_name as cancelled_emp_name,
assign_del.emp_name as assigned_delivery_emp_name,commu_staff.emp_name as communication_staff_name, patient.patient_name,clinic.area_name
from {tablename}
where {condition} ORDER BY tele_order_id {obj.orderBy}
OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY; ";
    }
    internal static string delivery_details_select()
    {
        return $@"select delivery_id, emp_id, phone_no as delivery_boy_phone_no,without_otp_reason, start_location, CONCAT(location_latitude, ', ', location_longitude) as end_location
                        from {Tbl.delivery_details}
                        where tele_order_id  = @tele_order_id;";
    }
}

public enum TELE_ORDER_STATUS
{
    requested,
    assigned,
    shipped,
    hold,
    delivered,
    assignedPharmacy,
    cancelled
}




public enum ROL_STATUS
{
    Uploaded,
    Requested,
    Approved,
    Ordered,
    Received,
    Completed,
    Cancelled,
}
public enum ROL_PRODUCT_TYPE { Medicine, FMCG, SURGICAL };
