namespace chc_pharma_API.DTO.ResDTO
{
    public class SignInResDTO
    {
    }

    // Root myDeserializedClass = JsonConvert.DeserializeObject<Root>(myJsonResponse);
    public class PatientLoginResDTO
    {
        public long patient_id { get; set; }
        public long CustomerCode {  get; set; }
        public Guid gu_id { get; set; }
        public string patient_name { get; set; }
        public string profile_img { get; set; }
        public string phone_no { get; set; }
        public string email_id { get; set; }
        public string gender { get; set; }
        public DateTime? date_of_birth { get; set; }
        public bool notifications { get; set; }
        public DateTime? created_datetime { get; set; }
        public DateTime? expiry_datetime { get; set; }
        public string token { get; set; }
        public decimal total_coins { get; set; }
        public int expiryTime { get; set; }
    }


}
