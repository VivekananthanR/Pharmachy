using chc_pharma_API.Common;
using System;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class OrderReqDTO
    {
        public long order_id { get; set; }
        public long patient_id { get; set; }
        public long doctor_id { get; set; }
        public long address_id { get; set; }
        public string phone_no { get; set; }
        public string alt_phone_no { get; set; }
        public DateTime? order_datetime { get; set; }
        public double amount { get; set; }
        public double total_Tax_Percentage { get; set; }
        public double total_Tax_Amount { get; set; }
        public double delivery_charges { get; set; }
        public int used_hw_coins { get; set; }
        public double sub_total_amount { get; set; }
        public double net_payable { get; set; }
        public string order_by { get; set; }
        public string order_status { get; set; }
        public string payment_status { get; set; }
        public int verify_otp { get; set; }
        public DateTime? expected_arrival { get; set; }
        public DateTime? placed_datetime { get; set; }
        public DateTime? shipped_datetime { get; set; }
        public DateTime? delivered_datetime { get; set; }
        public DateTime? canceled_datetime { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public bool is_active { get; set; }
        public List<OrderItemsReqDTO> orderItemsReqDTOs { get; set; }


        #region Query

        internal static string orders_insert()
        {
            return $@"INSERT INTO {Tbl.orders}
                    ( patient_id, doctor_id, address_id, phone_no, alt_phone_no, amount, total_Tax_Percentage, total_Tax_Amount,
                    delivery_charges, used_hw_coins, sub_total_amount, net_payable, order_by, order_status, payment_status,
                    verify_otp, expected_arrival)
                    VALUES( @patient_id, @doctor_id, @address_id, @phone_no, @alt_phone_no, @amount, @total_Tax_Percentage, @total_Tax_Amount,
                    @delivery_charges, @used_hw_coins, @sub_total_amount, @net_payable, @order_by, @order_status, @payment_status,
                    @verify_otp, DATEADD(MINUTE, 30, GETDATE()));";
        }

        internal static string orders_select()
        {
            string condition = $@" WHERE (@patient_id= 0 OR patient_id = @patient_id)
                                AND (@doctor_id = 0 OR doctor_id = @doctor_id) ";
            return $@"SELECT order_id,
                    patient_id,
                    doctor_id,
                    address_id,
                    phone_no,
                    alt_phone_no,
                    order_datetime,
                    amount,
                    total_Tax_Percentage,
                    total_Tax_Amount,
                    delivery_charges,
                    used_hw_coins,
                    sub_total_amount,
                    net_payable,
                    order_by,
                    order_status,
                    payment_status,
                    verify_otp,
                    expected_arrival,
                    placed_datetime,
                    shipped_datetime,
                    delivered_datetime,
                    canceled_datetime,
                    deleted_datetime,
                    is_active
                    FROM {Tbl.orders + condition}
                     ORDER BY order_id DESC;";
        }


        #endregion

    }

    public class OrderItemsReqDTO
    {
        public long order_item_id { get; set; }
        public long order_id { get; set; }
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
    }
}
