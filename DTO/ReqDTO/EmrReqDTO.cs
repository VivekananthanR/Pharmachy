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
        public long? deleted_by { get; set; }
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


    public class DeleteAppointment
    {

        public long appointment_id { get; set; }
        public long modified_by { get; set; }
        public bool is_active { get; set; }

        #region Query

        internal static string EMR_book_appointment_delete()
        {
            return $@"update {Tbl.EMR_book_appointment}
                    set is_active = @is_active, modified_by =  @modified_by
                    where appointment_id = @appointment_id";
        }

        #endregion
    }


    public class EMRDownLoadExcelAppointmentReqDTO
    {
        public DateTime from_date { get; set; }
        public DateTime to_date { get; set; }
        public long clinic_id { get; set; }

        #region Query

        internal static string AppointmentExcel_select()
        {
            return $@"WITH RankedAppointments AS (
    SELECT 
        appointment_id,
        appointment_date,
        appointment_time,
        ROW_NUMBER() OVER (PARTITION BY appointment_id ORDER BY id DESC) AS row_num
    FROM {Tbl.EMR_appointment_date}
    WHERE is_active = 1
)
SELECT  
    a.appointment_id,
    a.patient_id,
    b.patient_name,
    b.phone_no,
    a.doctors_id,
    CASE
        WHEN a.doctors_id = 1 THEN 'Dr. S. MOHAMED AKRAM'
        WHEN a.doctors_id = 2 THEN 'Dr. SHYAM VIGNESH KUMAR'
        WHEN a.doctors_id = 3 THEN 'Dr. P. Bharathi'
        ELSE '' -- Optionally handle other cases
    END AS 'doctors_name',
    FORMAT(c.appointment_date, 'dd/MM/yyyy') AS 'appointment_date',
    c.appointment_time ,
    a.patient_remarks AS 'reason',
    a.consult_fees AS 'consult_fees',
	a.injection_fee,
	a.only_antibiotic_or_single_IV_fee,
	a.iv_injection_fee,
	a.blood_pressure_fee,
	a.blood_sugar_fee,
	a.dr_home_consultation_fee,
	a.diet_consultation_fee,
	a.dressing_fee,
	a.ecg_fee,
	a.nebuliser_fee,
	a.pathology_fee,
	a.physiotheraphy_consultation_id,
	a.physiotheraphy_consultation_fee,
	a.sutures_charges_id,
	a.sutures_charges_fee,
	a.total_amount,
	a.balance_amount,
    a.fees AS 'fees',
    a.payed_amount AS 'payed_amount',
    FORMAT(a.created_datetime, 'dd/MM/yyyy hh:mm:ss') AS 'created_datetime',
    d.clinic_id,
    d.area_name AS clinic_location 
FROM  
    {Tbl.EMR_book_appointment} AS a
LEFT JOIN  
    {Tbl.EMR_patients} AS b 
    ON a.patient_id = b.patient_id
LEFT JOIN  
    RankedAppointments AS c 
    ON a.appointment_id = c.appointment_id AND c.row_num = 1
LEFT JOIN {Tbl.EMR_clinic_master} AS d
    ON a.clinic_id = d.clinic_id
WHERE  
    b.is_active = 1  
    AND (@clinic_id = 0 OR a.clinic_id = @clinic_id)
    AND a.is_active = 1
	AND (@from_date IS NULL OR @to_date IS NULL OR 
(
(c.appointment_date BETWEEN CAST(@from_date AS DATETIME) 
                        AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME))))
OR
(c.appointment_date is null AND (a.created_datetime BETWEEN CAST(@from_date AS DATETIME) AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME)))) )

)
)
;";
        }


      
        #endregion


    }

    public class EMRDownLoadExcelPatientReportResDTO
    {
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public string gender { get; set; }
        public string date_of_birth { get; set; }
        public int? age { get; set; }
        public string created_datetime { get; set; }
        public int? clinic_id { get; set; }
        public string area_name { get; set; }

        internal static string EMR_patients_select()
        {
            return $@"SELECT a.patient_name, a.phone_no, a.email_id,
                    CASE
                        WHEN a.gender = 'M' THEN 'Male'
                        WHEN a.gender = 'F' THEN 'Female'
                        ELSE NULL
                    END AS gender,
convert(varchar, a.date_of_birth, 105) as date_of_birth, a.age, convert(varchar, a.created_datetime, 105) as created_datetime,
                    c.clinic_id, c.area_name
                    FROM {Tbl.EMR_patients} AS a
                    LEFT JOIN {Tbl.EMR_user_master} AS b
                    ON a.created_by = b.user_id
                    LEFT JOIN {Tbl.EMR_clinic_master} AS c
                    ON b.clinic_id = c.clinic_id
                    where a.is_active = 1 AND @clinic_id IS NULL OR c.clinic_id = @clinic_id;";
        }


    }



    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class EMRDownLoadExcelAppointmentResDTO
    {
        public long appointment_id { get; set; }
        public long patient_id { get; set; }
        public string patient_name { get; set; }
        public string phone_no { get; set; }
        public long doctors_id { get; set; }
        public string doctors_name { get; set; }
        public string? appointment_date { get; set; }
        public TimeSpan? appointment_time { get; set; }
        public string reason { get; set; }
        public double consult_fees { get; set; }
        public double injection_fee { get; set; }
        public double only_antibiotic_or_single_IV_fee { get; set; }
        public double iv_injection_fee { get; set; }
        public double blood_pressure_fee { get; set; }
        public double blood_sugar_fee { get; set; }
        public double dr_home_consultation_fee { get; set; }
        public double diet_consultation_fee { get; set; }
        public double dressing_fee { get; set; }
        public double ecg_fee { get; set; }
        public double nebuliser_fee { get; set; }
        public double pathology_fee { get; set; }
        public string physiotheraphy_consultation_id { get; set; }
        public double physiotheraphy_consultation_fee { get; set; }
        public string sutures_charges_id { get; set; }
        public double sutures_charges_fee { get; set; }
        public double total_amount { get; set; }
        public double balance_amount { get; set; }
        public double fees { get; set; }
        public double payed_amount { get; set; }
        public long? clinic_id { get; set; }
        public string clinic_location { get; set; }
        public string? created_datetime { get; set; }
    }







}
