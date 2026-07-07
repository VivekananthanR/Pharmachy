using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class OrderReqDTO
    {
        public long? order_id { get; set; }
        public long patient_id { get; set; }
        public long? doctor_id { get; set; }
        public long? address_id { get; set; }
        public long? billing_address_id { get; set; }
        public long? clinic_id { get; set; }
        public string phone_no { get; set; }
        public string alt_phone_no { get; set; }
        public DateTime? order_datetime { get; set; }
        public double amount { get; set; }
        public decimal? saved_coins { get; set; }
        public double total_Tax_Percentage { get; set; }
        public double total_Tax_Amount { get; set; }
        public double delivery_charges { get; set; }
        public decimal used_hw_coins { get; set; }
        public double sub_total_amount { get; set; }
        public decimal discount_price { get; set; }
        public double net_payable { get; set; }
        public string order_by { get; set; }
        public string order_status { get; set; }
        public string payment_status { get; set; }
        public int verify_otp { get; set; }
        public string distance_km { get; set; }
        public DateTime? expected_arrival { get; set; }
        public DateTime? placed_datetime { get; set; }
        public DateTime? confirmed_datetime { get; set; }
        public DateTime? shipped_datetime { get; set; }
        public DateTime? delivered_datetime { get; set; }
        public DateTime? canceled_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }

        public string payment_method { get; set; }
        public DateTime? payment_datetime { get; set; }
        public string transaction_id { get; set; }
        public string prescription_img { get; set; }
        public List<OrderItemsReqDTO> orderItemsReqDTOs { get; set; }

        public string? order_from { get; set; }


        #region Query

        internal static string orders_insert()
        {
            return $@"INSERT INTO {Tbl.orders}
                    ( patient_id, doctor_id, address_id, billing_address_id, clinic_id, phone_no, alt_phone_no, amount, total_Tax_Percentage, total_Tax_Amount,
                    delivery_charges, used_hw_coins, sub_total_amount, net_payable, order_by, order_status, payment_status, distance_km, discount_price,
                    verify_otp, expected_arrival,prescription_img,saved_coins,order_from)
                    VALUES( @patient_id, @doctor_id, @address_id, @billing_address_id, @clinic_id, 
                            @phone_no, @alt_phone_no, @amount, @total_Tax_Percentage, @total_Tax_Amount,
                            @delivery_charges, @used_hw_coins, @sub_total_amount, @net_payable, @order_by, 
                            @order_status, @payment_status, @distance_km, @discount_price,
                            @verify_otp, DATEADD(MINUTE, 30, GETDATE()), @prescription_img,@saved_coins,@order_from )";

        }

        internal static string orders_select()
        {
            string condition = $@" WHERE (@order_id = 0 OR order_id = @order_id)
                                AND (@patient_id= 0 OR patient_id = @patient_id)
                                AND (@doctor_id = 0 OR doctor_id = @doctor_id)
                                AND (@order_status IS NULL OR order_status = @order_status)
                                AND is_active = 1";
            return $@"SELECT order_id,
                    patient_id,
                    doctor_id,
                    address_id,
                    billing_address_id,
                    clinic_id,
                    phone_no,
                    alt_phone_no,
                    order_datetime,
                    amount,
                    total_Tax_Percentage,
                    total_Tax_Amount,
                    delivery_charges,
                    used_hw_coins,
                    sub_total_amount,
                    discount_price,
                    net_payable,
                    order_by,
                    order_status,
                    distance_km,
                    payment_status,
                    verify_otp,
                    expected_arrival,
                    placed_datetime,confirmed_datetime,
                    shipped_datetime,
                    delivered_datetime,
                    canceled_datetime,
                    deleted_datetime,
                    prescription_img,
                    is_active,
                    order_from
                    FROM {Tbl.orders + condition}
                     ORDER BY order_id DESC;";
        }


        #endregion

    }

    public class OrderItemsReqDTO
    {
        public long order_item_id { get; set; }
        public long? order_id { get; set; }
        public long ProductCode { get; set; }
        public int quantity { get; set; }
        public double mrp { get; set; }
        public double centralSalesTax { get; set; }
        public double localSalesTax { get; set; }
        public double effectiveTaxPercentage { get; set; }
        public double tax_amount { get; set; }
        public double taxable_amount { get; set; }
        public double total_price { get; set; }
        public DateTime deleted_datetime { get; set; }
        public bool is_active { get; set; }
        public bool is_reviewed { get; set; }

        public double? avg_rating { get; set; }
        public int review_count { get; set; }

        public ProductList2ResDTO ProductList2ResDTO { get; set; }

        #region Query
        internal static string order_items_insert()
        {
            return $@"INSERT INTO {Tbl.order_items}
                    (order_id, ProductCode, quantity, mrp, centralSalesTax, localSalesTax, effectiveTaxPercentage, tax_amount,
                    taxable_amount, total_price)
                    VALUES(@order_id, @ProductCode, @quantity, @mrp, @centralSalesTax, @localSalesTax, @effectiveTaxPercentage, @tax_amount,
                    @taxable_amount, @total_price);";
        }


        internal static string order_items_select()
        {
            return $@"SELECT order_item_id,
                    order_id,
                    ProductCode,
                    quantity,
                    mrp,
                    centralSalesTax,
                    localSalesTax,
                    effectiveTaxPercentage,
                    tax_amount,
                    taxable_amount,
                    total_price,
                    deleted_datetime,
                    is_active
                    FROM {Tbl.order_items}
                    WHERE order_id=@order_id;";
        }


        internal static string order_item_select()
        {
            return $@"
SELECT 
    a.order_item_id,
    a.order_id,
    a.ProductCode,
    b.ProductName,
    b.ProductFullName,
    a.quantity,
    a.mrp,
    a.centralSalesTax,
    a.localSalesTax,
    a.effectiveTaxPercentage,
    a.tax_amount,
    a.taxable_amount,
    a.total_price,

    CASE 
        WHEN r.product_review_id IS NULL THEN CAST(0 AS BIT)
        ELSE CAST(1 AS BIT)
    END AS is_reviewed,

    COALESCE(rv.avg_rating, 0)  AS avg_rating,
    COALESCE(rv.review_count, 0) AS review_count

FROM {Tbl.order_items} AS a

LEFT JOIN {Tbl.product} AS b
    ON a.ProductCode = b.ProductCode

INNER JOIN {Tbl.orders} AS o
    ON o.order_id = a.order_id
   AND o.is_active = 1

LEFT JOIN {Tbl.product_order_review} AS r
    ON r.order_id = a.order_id
   AND r.ProductCode = a.ProductCode
   AND r.created_by = o.patient_id
   AND r.is_active = 1

OUTER APPLY (
    SELECT
        CAST(AVG(CAST(ISNULL(pr.product_ratings, 0) AS FLOAT)) AS DECIMAL(10,2)) AS avg_rating,
        COUNT(pr.product_review_id) AS review_count
    FROM {Tbl.product_order_review} pr
    WHERE pr.is_active = 1
      AND TRY_CAST(LTRIM(RTRIM(pr.ProductCode)) AS BIGINT) = a.ProductCode
) rv

WHERE a.is_active = 1
  AND a.order_id = @order_id
";
        }

        #endregion
    }

    public class OrderClinicMessageDTO
    {
        public long order_id { get; set; }
        public long clinic_id { get; set; }
        public string clinic_name { get; set; }
        public string area_name { get; set; }
        public string wp_number { get; set; }

        #region Query
        internal static string OrderClinicMessageSelect()
        {
            return $@"
                    SELECT
                        o.order_id,
                        o.clinic_id,
                        c.clinic_name,
                        c.area_name,
                        c.wp_number
                    FROM {Tbl.orders} o
                    INNER JOIN {Tbl.clinic_master} c
                        ON o.clinic_id = c.clinic_id
                    WHERE o.order_id = @order_id";
        }
        #endregion
    }

    public class CardReqDTO
    {
        public long cart_id { get; set; }
        public long? patient_id { get; set; }
        public long ProductCode { get; set; }
        public int quantity { get; set; }
        public ProductList2ResDTO ProductList { get; set; }

        internal static string cart_select()
        {
            return $@"SELECT cart_id, patient_id, ProductCode, quantity 
                    FROM {Tbl.cart}
                    WHERE patient_id = @patient_id;";
        }
        internal static string cart_check_select()
        {
            return $@"SELECT cart_id, patient_id, ProductCode, quantity 
                    FROM {Tbl.cart}
                    WHERE patient_id = @patient_id
                    AND ProductCode  = @ProductCode;";
        }

        internal static string cart_insert()
        {
            return $@"INSERT INTO {Tbl.cart}
                    (patient_id, ProductCode, quantity)
                    VALUES(@patient_id, @ProductCode, @quantity)";
        }

        internal static string cart_delete()
        {
            return $@"DELETE {Tbl.cart}
                    WHERE cart_id = @cart_id;";
        }
        internal static string cart_update()
        {
            return $@"UPDATE {Tbl.cart}
                    SET quantity = @quantity
                    WHERE cart_id = @cart_id;";
        }

        internal static string clearCart_delete()
        {
            return $@"DELETE {Tbl.cart}
                    WHERE patient_id = @patient_id";
        }
    }

    public class DeliveryReqDTO
    {
        public long delivery_id { get; set; }
        public long clinic_id { get; set; }
        public long emp_id { get; set; }
        public long order_id { get; set; }
        public string phone_no { get; set; }
        public string start_location { get; set; }
        public string location_latitude { get; set; }
        public string location_longitude { get; set; }
        public string delivery_status { get; set; }
        public string payment_type { get; set; }
        public DateTime taking_datetime { get; set; }
        public DateTime completed_datetime { get; set; }
        public DateTime canceled_datetime { get; set; }
        public DateTime created_datetime { get; set; }
        public DateTime deleted_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query

        internal static string delivery_details_select()
        {
            return $@" SELECT delivery_id,
                    clinic_id,
                    emp_id,
                    order_id,
                    phone_no,
                    start_location,
                    location_latitude,
                    location_longitude,
                    delivery_status,
                    payment_type,
                    taking_datetime,
                    completed_datetime,
                    canceled_datetime,
                    created_datetime,
                    deleted_datetime,
                    is_active 
                    FROM {Tbl.delivery_details}
                    WHERE (@delivery_id = 0 OR delivery_id = @delivery_id) 
                    AND (@order_id = 0 OR order_id = @order_id) 
                    AND (@emp_id = 0 OR emp_id = @emp_id) 
                    AND (@clinic_id = 0 OR clinic_id = @clinic_id) ;";
        }

        internal static string delivery_details_insert()
        {
            return $@"INSERT INTO {Tbl.delivery_details}
                    (clinic_id, emp_id, order_id, phone_no, start_location, location_latitude, location_longitude, delivery_status, taking_datetime)
                    VALUES(@clinic_id, @emp_id, @order_id, @phone_no, @start_location, @location_latitude, @location_longitude, @delivery_status, @taking_datetime);";
        }

        internal static string delivery_details_update()
        {
            return $@"UPDATE {Tbl.delivery_details}
                    SET clinic_id = @clinic_id, emp_id = @emp_id, order_id = @order_id, phone_no = @phone_no, start_location = @start_location, location_latitude = @location_latitude,
                    location_longitude = @location_longitude, delivery_status = @delivery_status, taking_datetime = @taking_datetime
                    WHERE delivery_id = @delivery_id;";
        }

        #endregion
    }

    public class ReviewReqDTO
    {
        public long review_id { get; set; }
        public long? order_id { get; set; }
        public long? patient_id { get; set; }
        public long? delivery_id { get; set; }
        public int order_ratings { get; set; }
        public int delivery_ratings { get; set; }
        public string notes { get; set; }
        public DateTime created_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query

        internal static string tbl_review_select()
        {
            return $@"SELECT review_id 
                    FROM {Tbl.review}
                    WHERE review_id = @review_id 
                    OR (order_id = @order_id AND (patient_id = @patient_id OR delivery_id = @delivery_id));";
        }


        internal static string review_insert()
        {
            return $@"INSERT INTO {Tbl.review}
                    (order_id, patient_id, delivery_id, order_ratings, delivery_ratings, notes)
                    VALUES (@order_id, @patient_id, @delivery_id, @order_ratings, @delivery_ratings, @notes);";
        }

        internal static string review_update()
        {
            return $@"UPDATE {Tbl.review}
                    SET order_id = @order_id, patient_id = @patient_id, delivery_id = @delivery_id, 
                    order_ratings = @order_ratings, delivery_ratings = @delivery_ratings, notes = @notes
                    WHERE review_id = @review_id
                    OR order_id = @order_id;";
        }

        internal static string review_select()
        {
            return $@"SELECT review_id,
                    order_id,
                    patient_id,
                    delivery_id,
                    order_ratings,
                    delivery_ratings,
                    notes,
                    created_datetime,
                    is_active
                    FROM {Tbl.review}
                    WHERE (@review_id = 0 OR review_id = @review_id)
                    AND (@order_id = 0 OR order_id = @order_id)
                    AND (@patient_id = 0 OR patient_id = @patient_id)
                    AND (@delivery_id = 0 OR delivery_id = @delivery_id);";
        }

        #endregion
    }

    //Product Order Review 
    public class AddUpdateProductReviewReqDTO
    {
        public long? order_id { get; set; }
        public long? ProductCode { get; set; }
        public long? product_review_id { get; set; }
        public int? product_ratings { get; set; }
        public string review_title { get; set; }
        public string review_description { get; set; }
        public bool? purchase_verified { get; set; }
        public long? created_by { get; set; }
        public List<IFormFile> product_review_images { get; set; }


        internal static string review_exists()
        {
            return $@"SELECT product_review_id
          FROM {Tbl.product_order_review}
          WHERE ProductCode = @ProductCode
            AND created_by = @created_by
            AND is_active = 1";
        }

        internal static string review_insert()
        {
            return $@"INSERT INTO {Tbl.product_order_review}
                        (
                            order_id,
                            ProductCode,
                            product_ratings,
                            review_title,
                            review_description,
                            purchase_verified,
                            review_datetime,
                            is_active,
                                created_by
                            )
                            VALUES
                            (
                                @order_id,
                                @ProductCode,
                                @product_ratings,
                                @review_title,
                                @review_description,
                                1,
                                GETDATE(),
                                1,
                                @created_by
                            );
                            SELECT CAST(SCOPE_IDENTITY() AS BIGINT);";
        }


        internal static string review_update()
        {
            return $@"UPDATE {Tbl.product_order_review}
                        SET
                            product_ratings    = @product_ratings,
                            review_title       = @review_title,
                            review_description = @review_description,
                            purchase_verified  = 1   
                        WHERE product_review_id = @product_review_id
                          AND is_active = 1";
        }


    }
    public class ProductReviewReqDTO
    {
        public long? order_id { get; set; }
        public long? ProductCode { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }


        internal static string product_review_get(ProductReviewReqDTO obj)
        {
            string query = $@"
                        SELECT COUNT(1)
                        FROM {Tbl.product_order_review} a
                        WHERE a.is_active = 1
                          AND (@ProductCode = 0 OR a.ProductCode = @ProductCode)
                          AND (@order_id = 0 OR a.order_id = @order_id);
                       
                        SELECT
                            a.product_review_id,
                            a.order_id,
                            a.ProductCode,
                            a.product_ratings,
                            a.review_title,
                            a.review_description,
                            a.purchase_verified,
                            a.review_datetime,
                            c.patient_name,
                            c.profile_img
                        FROM {Tbl.product_order_review} a
                        LEFT JOIN {Tbl.orders} b ON a.order_id = b.order_id
                        LEFT JOIN {Tbl.patients} c ON b.patient_id = c.patient_id
                        WHERE a.is_active = 1
                          AND (@ProductCode = 0 OR a.ProductCode = @ProductCode)
                          AND (@order_id = 0 OR a.order_id = @order_id)
                        ORDER BY {obj.sortColumn} {obj.orderBy}";

            return query += (obj.pageSize == 0) ? " ; " : " OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }

    }

    public class ProductReviewResDTO
    {
        public long product_review_id { get; set; }
        public long? order_id { get; set; }
        public long? ProductCode { get; set; }

        public int product_ratings { get; set; }
        public string review_title { get; set; }
        public string review_description { get; set; }
        public bool purchase_verified { get; set; }
        public DateTime? review_datetime { get; set; }

        public string patient_name { get; set; }
        public string profile_img { get; set; }

        public List<ProductReviewImgResDTO> review_product_images { get; set; }



        internal static string product_review_image_get()
        {
            return $@"
    SELECT
        product_review_img_id,
        product_review_id,
        file_name
    FROM {Tbl.product_reivew_img}
    WHERE is_active = 1
      AND is_visible = 1";
        }

    }

    public class ProductReviewImgResDTO
    {
        public long product_review_img_id { get; set; }
        public long product_review_id { get; set; }
        public string file_name { get; set; }

        #region Query
        internal static string review_image_insert()
        {
            return $@"
    INSERT INTO {Tbl.product_reivew_img}
    (
        product_review_id,
        file_name,
        is_visible,
        is_active
    )
    VALUES
    (
        @product_review_id,
        @file_name,
        1,
        1
    )";
        }





        #endregion
    }


    public class OrderDetailsReqDTO
    {
        public long order_id { get; set; }
        public string patient_name { get; set; }
        public string order_status { get; set; }
        public long clinic_id { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }

        internal static string orders_select(OrderDetailsReqDTO obj)
        {
            string condition = $@" a.is_active = 1
                    AND (@order_id = 0 OR order_id = @order_id)
                    AND (@patient_name IS NULL OR patient_name LIKE '%'+@patient_name+'%')
                    AND (@order_status = 'ALL' OR order_status = @order_status)
                    AND (@clinic_id = 0 OR a.clinic_id = @clinic_id)
                    AND  (@from_date IS NULL OR @to_date IS NULL OR
                    (order_datetime BETWEEN CAST(@from_date AS DATETIME)  AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME))) ))";



            return $@"SELECT COUNT(1)  as totalRecord 
               FROM {Tbl.orders} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id
                    Left Join {Tbl.clinic_master} as c
                    on c.clinic_id = a.clinic_id
                WHERE {condition};
                SELECT order_id, a.patient_id, b.patient_name, a.phone_no, net_payable, order_datetime, order_status,payment_status,a.clinic_id, distance_km,    shipped_datetime,
                    delivered_datetime,c.area_name,
                    confirmed_datetime
                    FROM {Tbl.orders} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id
                    Left Join {Tbl.clinic_master} as c
                    on c.clinic_id = a.clinic_id
                    WHERE {condition}
                    ORDER BY {obj.sortColumn} {obj.orderBy}
                    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";
        }

        internal static string orders_select()
        {
            return $@"SELECT a.order_id,order_datetime,a.prescription_img, b.patient_id, patient_name,a.phone_no,a.alt_phone_no, a.remarks, a.delivered_by_id, a.hold_reason_id, a.hold_reason, a.amount, a.discount_price,
                    c.address_id,address_name,c.house_no_and_name,c.street_name,c.area_name,c.city, d.state_name,c.postal_code,distance_km,
                    placed_datetime, confirmed_datetime, shipped_datetime,delivered_datetime, a.canceled_datetime,order_status,
                    sub_total_amount, delivery_charges, used_hw_coins, net_payable, payment_status,
                    delivery_id,e.emp_id,e.phone_no as delivery_boy_phone_no,f.location_latitude as delivery_boy_latitude, f.location_longitude as delivery_boy_longitude,p.transaction_id
                    FROM {Tbl.orders} AS a
                    LEFT JOIN {Tbl.patients} AS b
                    ON a.patient_id = b.patient_id
                    LEFT JOIN {Tbl.address} AS c
                    ON a.address_id = c.address_id
                    LEFT JOIN {Tbl.state} AS d
                    ON c.state_id = d.state_id
                    LEFT JOIN {Tbl.delivery_details} AS e
                    ON a.order_id = e.order_id
                    LEFT JOIN {Tbl.employee_master} AS f
					ON e.emp_id = f.emp_id  
                    LEFT JOIN (
                        SELECT order_id, MAX(transaction_id) AS transaction_id
                        FROM tbl_payment_details
                        WHERE is_active = 1
                        GROUP BY order_id
                    ) AS p
                ON a.order_id = p.order_id
                    where a.is_active = 1 AND a.order_id = @order_id";
        }

        internal static string order_items_select()
        {
            return $@"
                    SELECT
                        a.order_item_id,
                        a.ProductCode,
                        b.ProductName,
                        b.ProductFullName,
                        a.quantity,
                        a.mrp,
                        a.centralSalesTax,
                        a.localSalesTax,
                        a.effectiveTaxPercentage,
                        a.tax_amount,
                        a.taxable_amount,
                        a.total_price
                    FROM {Tbl.order_items} a
                    LEFT JOIN {Tbl.product} b
                        ON a.ProductCode = b.ProductCode
                       AND ISNULL(b.ProductFullName,'') <> ''
                    WHERE a.is_active = 1
                      AND a.order_id = @order_id";
        }

    }

    public class OrderDetailsResDTO
    {
        public long order_id { get; set; }
        public long? clinic_id { get; set; }
        public string? area_name { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public double? net_payable { get; set; }
        public DateTime? order_datetime { get; set; }
        public string order_status { get; set; }
        public string payment_status { get; set; }
        public double? distance_km { get; set; }

        public DateTime? shipped_datetime { get; set; }
        public DateTime? delivered_datetime { get; set; }
        public DateTime? confirmed_datetime { get; set; }
    }

    public class OrderDetailsResDTO2
    {
        public long order_id { get; set; }
        public DateTime? order_datetime { get; set; }
        public long? patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public string alt_phone_no { get; set; }
        public long? address_id { get; set; }
        public string address_name { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string state_name { get; set; }
        public string postal_code { get; set; }
        public string distance_km { get; set; }
        public DateTime? placed_datetime { get; set; }
        public DateTime? confirmed_datetime { get; set; }
        public DateTime? shipped_datetime { get; set; }
        public DateTime? delivered_datetime { get; set; }
        public DateTime? canceled_datetime { get; set; }
        public string order_status { get; set; }
        public int? delivered_by_id { get; set; }
        public int? hold_reason_id { get; set; }
        public string hold_reason { get; set; }

        public string? prescription_img { get; set; }

        public List<OrderItemDetails> orderItemDetails { get; set; }
        public double? amount { get; set; }
        public double? delivery_charges { get; set; }
        public double? discount_price { get; set; }
        public decimal? used_hw_coins { get; set; }
        public double? sub_total_amount { get; set; }
        public double? net_payable { get; set; }
        public string payment_status { get; set; }
        public string transaction_id { get; set; }
        public long? delivery_id { get; set; }
        public long? emp_id { get; set; }
        public string delivery_boy_phone_no { get; set; }
        public string delivery_boy_latitude { get; set; }
        public string delivery_boy_longitude { get; set; }
        public string remarks { get; set; }
    }

    public class OrderItemDetails
    {
        public long? order_item_id { get; set; }
        public long? ProductCode { get; set; }
        public string ProductName { get; set; }
        public string ProductFullName { get; set; }
        public int quantity { get; set; }
        public double mrp { get; set; }
        public double centralSalesTax { get; set; }
        public double localSalesTax { get; set; }
        public double effectiveTaxPercentage { get; set; }
        public double tax_amount { get; set; }
        public double taxable_amount { get; set; }
        public double total_price { get; set; }
        //public bool is_reviewed { get; set; }
    }

    public class UpdateOrderDetailsReqDTO
    {
        public long order_id { get; set; }
        public long? delivery_id { get; set; }
        public DateTime? past_datetime { get; set; }
        public long? emp_id { get; set; }
        public long? clinic_id { get; set; }
        public string delivery_boy_phone_no { get; set; }
        public string order_status { get; set; }
        public string payment_status { get; set; }
        public string remarks { get; set; }

        #region Query

        internal static string delivery_details_insert()
        {
            return $@"INSERT INTO {Tbl.delivery_details}
                    (clinic_id, emp_id, order_id, phone_no, delivery_status)
                    VALUES(@clinic_id, @emp_id, @order_id, @delivery_boy_phone_no, @order_status)";
        }

        internal static string delivery_details_update()
        {
            return $@"UPDATE {Tbl.delivery_details}
                    SET clinic_id = @clinic_id, emp_id = @emp_id, order_id = @order_id, phone_no = @delivery_boy_phone_no, delivery_status = @order_status
                    WHERE delivery_id = @delivery_id";
        }

        internal static string orders_update_confirmation()
        {
            return $@"UPDATE {Tbl.orders}
            SET order_status = @order_status, payment_status = @payment_status, confirmed_datetime = @past_datetime,remarks = @remarks, shipped_datetime = null, delivered_datetime = null, canceled_datetime = null
            WHERE order_id = @order_id";
        }
        internal static string orders_update_shipped()
        {
            return $@"UPDATE {Tbl.orders}
            SET order_status = @order_status, payment_status = @payment_status, remarks = @remarks, shipped_datetime = @past_datetime, delivered_datetime = null, canceled_datetime = null
            WHERE order_id = @order_id";
        }
        internal static string orders_update_delivered()
        {
            return $@"UPDATE {Tbl.orders}
            SET order_status = @order_status, payment_status = @payment_status, remarks = @remarks, delivered_datetime = @past_datetime, canceled_datetime = null
            WHERE order_id = @order_id";
        }
        internal static string orders_update_cancelled()
        {
            return $@"UPDATE {Tbl.orders}
            SET order_status = @order_status, payment_status = @payment_status, remarks = @remarks, canceled_datetime = @past_datetime
            WHERE order_id = @order_id";
        }
        internal static string orders_update_remarks()
        {
            return $@"UPDATE {Tbl.orders}
            SET payment_status = @payment_status, remarks = @remarks
            WHERE order_id = @order_id";
        }

        #endregion
    }

    public class OrderDetailsMessage
    {
        public long order_id { get; set; }
        public long? commitment_id { get; set; }
        public long? tele_order_id { get; set; }
        public long? bounce_id { get; set; }
        public int otp { get; set; }
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public long address_id { get; set; }
        public string house_no_and_name { get; set; }
        public string street_name { get; set; }
        public string area_name { get; set; }
        public string city { get; set; }
        public string postal_code { get; set; }
        public long clinic_id { get; set; }
        public string clinic_name { get; set; }
        public string clinic_location { get; set; }
        public string google_review_link { get; set; }
        public long? emp_id { get; set; }
        public string emp_phone_no { get; set; }
        public string emp_name { get; set; }
        public decimal net_payable { get; set; }
        public string phone_no { get; set; }
        public decimal? saved_coins { get; set; }
        public string product_provided_type { get; set; }
        public Guid? patient_gu_id { get; set; }
        public Guid? emp_gu_id { get; set; }
        public DateTime? sub_shipped_datetime { get; set; }
        public DateTime? shipped_datetime { get; set; }
        public DateTime? assigned_datetime { get; set; }
        public DateTime? sub_assigned_datetime { get; set; }
        public DateTime? sub_delivery_datetime { get; set; }

        #region Query
        internal static string orders_select()
        {
            return $@"SELECT a.order_id, a.patient_id, d.patient_name, c.address_id, c.house_no_and_name,c.street_name,c.area_name,c.city,a.verify_otp as otp, a.net_payable,a.saved_coins,
            c.postal_code,a.clinic_id,f.clinic_name,f.area_name as clinic_location, f.google_review_link,e.emp_id,e.emp_name,e.phone_no as emp_phone_no,a.phone_no, d.gu_id as patient_gu_id, e.gu_id as emp_gu_id
             FROM {Tbl.orders} AS a
            LEFT JOIN {Tbl.delivery_details} AS b
            ON a.order_id = b.order_id
            LEFT JOIN {Tbl.address} AS c
            ON a.address_id = c.address_id
            LEFT JOIN {Tbl.patients} AS d
            ON a.patient_id = d.patient_id
            LEFT JOIN {Tbl.employee_master} AS e
            ON b.emp_id = e.emp_id
            LEFT JOIN {Tbl.clinic_master} AS f
            ON a.clinic_id = f.clinic_id
            WHERE a.is_active = 1
            AND a.order_id = @order_id";
        }

        internal static string commitment_mast_select()
        {
            return $@"SELECT a.commitment_id, a.patient_id, a.phone_no, a.product_provided_type, a.sub_shipped_datetime, a.shipped_datetime, a.assigned_datetime, a.sub_assigned_datetime, a.sub_delivery_datetime,
                d.patient_name, c.address_id, c.house_no_and_name,c.street_name,c.area_name,c.city,a.verify_otp as otp,  c.postal_code,
                f.clinic_name,f.area_name as clinic_location, f.google_review_link,
                e.emp_id,e.emp_name, d.gu_id as patient_gu_id, e.gu_id as emp_gu_id
                FROM {Tbl.commitment_mast} AS a
                LEFT JOIN {Tbl.delivery_details} AS b
                ON a.commitment_id = b.commitment_id
                LEFT JOIN {Tbl.address} AS c
                ON a.address_id = c.address_id
                LEFT JOIN {Tbl.patients} AS d
                ON a.patient_id = d.patient_id
                LEFT JOIN {Tbl.employee_master} AS e
                ON b.emp_id = e.emp_id
                LEFT JOIN {Tbl.clinic_master} AS f
                ON a.clinic_id = f.clinic_id
                WHERE a.is_active = 1
                AND a.commitment_id = @commitment_id 
                AND b.delivery_id = @delivery_id
                ORDER BY delivery_id DESC;";
        }

        internal static string bounce_mast_select()
        {
            return $@"SELECT a.bounce_id, a.patient_id, a.phone_no, a.product_provided_type, a.shipped_datetime, a.assigned_datetime,
                d.patient_name, a.verify_otp as otp,
                f.clinic_name,f.area_name as clinic_location, f.google_review_link,
                e.emp_id,e.emp_name, d.gu_id as patient_gu_id, e.gu_id as emp_gu_id
                FROM {Tbl.bounce_mast} AS a
                LEFT JOIN {Tbl.delivery_details} AS b
                ON a.bounce_id = b.bounce_id
                LEFT JOIN {Tbl.patients} AS d
                ON a.patient_id = d.patient_id
                LEFT JOIN {Tbl.employee_master} AS e
                ON b.emp_id = e.emp_id
                LEFT JOIN {Tbl.clinic_master} AS f
                ON a.clinic_id = f.clinic_id
                WHERE a.is_active = 1
                AND a.bounce_id = @bounce_id 
                AND b.delivery_id = @delivery_id
                ORDER BY delivery_id DESC;";
        }
        internal static string tele_order_mast_select()
        {
            return $@"select a.tele_order_id,a.patient_id,a.patient_ph as phone_no,a.shipped_datetime,a.assigned_datetime,
p.patient_name,a.verify_otp as otp,c.clinic_name,c.area_name as clinic_location,c.google_review_link,
e.emp_id,e.emp_name,p.gu_id as patient_gu_id, e.gu_id as emp_gu_id,ad.address_id,ad.house_no_and_name,
ad.street_name,ad.area_name,ad.city
from {Tbl.tbl_tele_order_master} as a
left join {Tbl.patients} as p on a.patient_id=p.patient_id
left join {Tbl.clinic_master} as c on a.clinic_id=c.clinic_id
left join {Tbl.employee_master} as e on a.delivered_by_id=e.emp_id
left join {Tbl.delivery_details} as d on a.tele_order_id=d.tele_order_id
left join {Tbl.address} as ad on a.delivery_address_id = ad.address_id
WHERE a.is_active = 1
AND a.tele_order_id = @tele_order_id 
AND d.delivery_id = @delivery_id
ORDER BY delivery_id DESC";
        }


        #endregion
    }

    public class GetCheckOutSummaryReqDTO
    {
        public long? patient_id { get; set; }
        public string phone_no { get; set; }
        public double km_in_distance { get; set; }
        public bool? is_used_chc_coins { get; set; }

        #region Query

        //internal static string cart_select()
        //{
        //    return $@"SELECT a.ProductCode,  b.ProductName, b.DepartmentName, a.quantity, b.MRP, (b.MRP * a.quantity) as total_Amount
        //            FROM {Tbl.cart} AS a
        //            LEFT JOIN {Tbl.product} AS b
        //            ON a.ProductCode = b.ProductCode AND b.is_active = 1
        //            WHERE a.patient_id = @patient_id";
        //}
        internal static string cart_select()
        {
            return $@"
                    SELECT
                        a.ProductCode,
                        b.ProductName,
                        b.DepartmentName,
                        a.quantity,
                        b.MRP,
                        (b.MRP * a.quantity) AS total_Amount
                    FROM {Tbl.cart} AS a
                    LEFT JOIN
                    (
                        SELECT
                            ProductCode,
                            ProductName,
                            DepartmentName,
                            MRP,
                            ROW_NUMBER() OVER
                            (
                                PARTITION BY ProductCode
                                ORDER BY ProductId DESC
                            ) AS rn
                        FROM {Tbl.product}
                        WHERE is_active = 1
                    ) AS b
                        ON a.ProductCode = b.ProductCode
                       AND b.rn = 1
                    WHERE a.patient_id = @patient_id;";
        }

        internal static string discount_mast_select()
        {
            return $@"select discount_percentage from {Tbl.discount_mast}
                        where discount_type = @discount_type 
                        and departmentName = @departmentName 
                        and  min_price <= @amount 
                        and is_active = 1
                        order by min_price desc;";
        }

        internal static string patients_select()
        {
            return $@"select total_coins
                    from {Tbl.patients}
                    where patient_id = @patient_id";
        }

        #endregion

    }

    public class CartCheckOutSummery
    {
        public long? ProductCode { get; set; }
        public string ProductName { get; set; }
        public string DepartmentName { get; set; }
        public int? quantity { get; set; }
        public decimal MRP { get; set; }
        public decimal total_Amount { get; set; }

    }


    public class GetCheckOutSummaryResDTO
    {
        public string info_Message { get; set; }
        public List<CartCheckOutSummery> cartCheckOutSummeries { get; set; }
        public decimal total { get; set; }
        public decimal gst_charges { get; set; }
        public decimal delivery_charges { get; set; }
        public decimal chc_coins { get; set; }
        public decimal discount_price { get; set; }
        public decimal sub_total { get; set; }
        public decimal grand_total { get; set; }
        public double km_in_distance { get; set; }

    }


    public class Delivery_chargesResDTO
    {
        public long? delivery_charges_id { get; set; }
        public double from_kms { get; set; }
        public double to_kms { get; set; }
        public double free_delivery_applicable_above { get; set; }
        public double min_order_value { get; set; }
        public double delivery_charge { get; set; }
        public long? created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public long? modified_by { get; set; }
        public DateTime? modified_datetime { get; set; }
        public bool? is_active { get; set; }


        #region Query
        internal static string tbl_delivery_charges_select()
        {
            return $@"SELECT delivery_charges_id, from_kms, to_kms, free_delivery_applicable_above, min_order_value, delivery_charge, created_by, created_datetime, modified_by, modified_datetime, is_active
                    FROM {Tbl.tbl_delivery_charges}
                    WHERE (from_kms <= @total_distance AND to_kms > @total_distance);";
        }


        #endregion


    }


}
