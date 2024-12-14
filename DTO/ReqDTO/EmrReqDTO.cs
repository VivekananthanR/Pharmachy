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
        public bool is_active{ get; set; }

        #region
        internal static string EMR_bill_prescriptions_insert()
        {
            return $@"INSERT INTO {Tbl.EMR_bill_prescriptions}
(bill_id,product_id,product_name,mrp,quantity,gst_percentage,taxable_amount,total_amount)
VALUES(@bill_id,@product_id,@product_name,@mrp,@quantity,@gst_percentage,@taxable_amount,@total_amount)";
        }
        #endregion
    }


}
