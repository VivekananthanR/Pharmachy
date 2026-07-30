using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class PaymentDetails
    {
        public string Id { get; set; }
        public string Entity { get; set; }
        public long Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public string OrderId { get; set; }
        public string InvoiceId { get; set; }
        public string Method { get; set; } // This is the property you're interested in
        public long AmountRefunded { get; set; }
        public bool Captured { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string Description { get; set; }
        public long CreatedAt { get; set; }
    }

    public class PaymentReqDTO
    {
        public long payment_id { get; set; }
        public long? order_id { get; set; }
        public long? patient_id { get; set; }
        public long? doctors_id { get; set; }
        public long? consultation_bookings_id { get; set; }
        public long? physiotheraphy_bookings_id { get; set; }
        public long? lab_test_booking_id { get; set; }  
        public string payment_method { get; set; }
        public DateTime? payment_datetime { get; set; }
        public string payment_status { get; set; }
        public string transaction_id { get; set; }
        public double amount { get; set; }
        public DateTime? created_datetime { get; set; }
        public long modified_by { get; set; }
        public DateTime? modified_datetime { get; set; }
        public bool is_active { get; set; }

        #region Query

        internal static string payment_details_insert()
        {
            return $@"INSERT INTO {Tbl.payment_details}
                    (order_id, patient_id, doctors_id, consultation_bookings_id,physiotheraphy_bookings_id,lab_test_booking_id, payment_method, payment_datetime, payment_status, transaction_id, amount)
                    VALUES(@order_id, @patient_id, @doctors_id, @consultation_bookings_id,@physiotheraphy_bookings_id,@lab_test_booking_id, @payment_method, @payment_datetime, @payment_status, @transaction_id, @amount);";
        }

        internal static string payment_details_update()
        {
            return $@"UPDATE {Tbl.payment_details}
                    SET order_id = @order_id, patient_id = @patient_id, doctors_id = @doctors_id, consultation_bookings_id = @consultation_bookings_id,physiotheraphy_bookings_id=@physiotheraphy_bookings_id,lab_test_booking_id =@lab_test_booking_id, payment_method = @payment_method, 
                    payment_datetime = @payment_datetime, payment_status = @payment_status, transaction_id = @transaction_id, amount = @amount
                    WHERE payment_id = @payment_id;";
        }

        internal static string payment_details_select()
        {
            return $@"SELECT payment_id,
                    order_id,
                    patient_id,
                    doctors_id,
                    consultation_bookings_id,
                    physiotheraphy_bookings_id,
                    lab_test_booking_id,
                    payment_method,
                    payment_datetime,
                    payment_status,
                    transaction_id,
                    amount,
                    created_datetime,
                    modified_by,
                    modified_datetime,
                    is_active
                    FROM {Tbl.payment_details}
                    WHERE (@payment_id = 0 OR payment_id = @payment_id)
                    AND (@order_id = 0 OR order_id = @order_id)
                    AND (@patient_id = 0 OR patient_id = @payment_id)
                    AND (@doctors_id = 0 OR doctors_id = @doctors_id)
                    AND (@consultation_bookings_id = 0 OR consultation_bookings_id = @consultation_bookings_id)
                    AND (@lab_test_booking_id = 0 OR lab_test_booking_id = @lab_test_booking_id)
                    AND (physiotheraphy_bookings_id = 0 OR physiotheraphy_bookings_id = physiotheraphy_bookings_id);";
        }

        internal static string transaction_duplicate()
        {
            return $@"SELECT transaction_id FROM {Tbl.payment_details} 
                    WHERE transaction_id = @transaction_id 
                    AND is_active = 1";
        }
        #endregion
    }
}
