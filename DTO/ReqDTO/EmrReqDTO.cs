using chc_pharma_API.Common;
using System;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class EmrReqDTO
    {
    }

    public class CreateBillReqDTO
    {
        public long bill_id { get; set; }
        public long patient_id { get; set; }
        public long doctor_id { get; set; }
        public float grand_total { get; set; }
        public float total_gst { get; set; }
        public float discount { get; set; }
        public float net_amount { get; set; }
        public int pay_mode_id { get; set; }
        public long created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public bool is_active { get; set; }
        public List<Presciprtions> prescriptions { get; set; }

        #region
        internal static string EMR_medical_bill_insert()
        {
            return $@"INSERT INTO {Tbl.EMR_medical_bill}
(patient_id,doctor_id,grand_total,total_gst,discount,net_amount,pay_mode_id,created_by)
VALUES(@patient_id,@doctor_id,@grand_total,@total_gst,@discount,@net_amount,@pay_mode_id,@created_by)";
        }

        #endregion


    }

    public class Presciprtions
    {
        public long id { get; set; }
        public long bill_id { get; set; }
        public long product_id { get; set; }
        public string product_name { get; set; }
        public float mrp { get; set; }
        public int quantity { get; set; }
        public float gst_percentage { get; set; }
        public float taxable_amount { get; set; }
        public float total_amount { get; set; }
        public bool is_active { get; set; }

        #region
        internal static string EMR_bill_prescriptions_insert()
        {
            return $@"INSERT INTO {Tbl.EMR_bill_prescriptions}
(bill_id,product_id,product_name,mrp,quantity,gst_percentage,taxable_amount,total_amount)
VALUES(@bill_id,@product_id,@product_name,@mrp,@quantity,@gst_percentage,@taxable_amount,@total_amount)";
        }
        #endregion
    }

    public class EMRBillDeleteReqDTO
    {
        public long? bill_id { get; set; }
        public long? deleted_by {  get; set; }
        public bool is_active { get; set; }

        internal static string EMR_medical_bill_update()
        {
            return $@"UPDATE {Tbl.EMR_medical_bill}
                        SET is_active=@is_active,deleted_by = @deleted_by,deleted_datetime=GETDATE() 
                        WHERE bill_id=@bill_id;";
        }
    }

    public class MedicalBillListReqDTO
    {
        public long? patient_id { get; set; }
        public long? bill_id { get; set; }
        public string? patient_name { get; set; }
        public string? phone_no { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;
        public string sortColumn { get; set; }
        public string orderBy { get; set; }
        public bool? is_active { get; set; } = true;


        internal static string MedicalBillList_select(MedicalBillListReqDTO obj)
        {
            string condition = $@" WHERE (@bill_id = 0 OR bill_id = @bill_id) 
                            AND  (@patient_id = 0 OR  m.patient_id = @patient_id) 
                            AND  (@patient_name IS NULL OR patient_name LIKE '%'+@patient_name+'%')     
                            AND  (@phone_no IS NULL OR phone_no LIKE '%'+@phone_no+'%')
                            AND m.is_active=@is_active
                            AND (@from_date IS NULL OR @to_date IS NULL OR 
                        ( m.created_datetime BETWEEN CAST(@from_date AS DATETIME) 
                                                AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME)))) )";

            string tableAndJoin = $@" FROM {Tbl.EMR_medical_bill} AS m
                            LEFT JOIN {Tbl.EMR_patients} AS p
                            ON m.patient_id = p.patient_id ";

            return $@"SELECT COUNT(1)  AS totalRecord, SUM(net_amount) AS totalAmount {tableAndJoin} {condition};
                            SELECT m.bill_id, m.patient_id,p.patient_name,phone_no,email_id, doctor_id, grand_total, 
                            total_gst, discount, net_amount, pay_mode_id, m.created_by, m.created_datetime, m.is_active 
                            {tableAndJoin} {condition}
                            ORDER BY {obj.sortColumn} {obj.orderBy}
                            OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;";

        }


        internal static string EMR_bill_prescriptions_select(long bill_id)
        {
            return $@"SELECT id,bill_id,product_id,product_name,mrp,quantity,taxable_amount,total_amount,is_active 
                    FROM {Tbl.EMR_bill_prescriptions}
                    WHERE bill_id={bill_id};";
        }



    }
    public class BillListResDTO
    {
        public long bill_id { get; set; }
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public long doctor_id { get; set; }
        public double grand_total { get; set; }
        public double total_gst { get; set; }
        public double discount { get; set; }
        public double net_amount { get; set; }
        public int pay_mode_id { get; set; }
        public long created_by { get; set; }
        public DateTime? created_datetime { get; set; }
        public bool? is_active { get; set; }
        public List<ProductListResDTO> productList { get; set; }
    }

    public class ProductListResDTO
    {
        public long id { get; set; }
        public long? bill_id { get; set; }
        public long? product_id { get; set; }
        public string product_name { get; set; }
        public double mrp { get; set; }
        public int? quantity { get; set; }
        public double? taxable_amount { get; set; }
        public double? total_amount { get; set; }
        public bool? is_active { get; set; }
    }


}
