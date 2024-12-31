using chc_pharma_API.DTO.ReqDTO;

namespace chc_pharma_API.DTO.ResDTO
{
    public class DiagnosticsResDTO
    {
        public long home_diagnostics_id { get; set; }
        public Guid gu_id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public List<DiagnosticsNotesResDTO> notes { get; set; }
        public List<DiagnosticsImgReqDTO> imgs { get; set; }
        public int priority { get; set; }
        public bool is_active { get; set; }
    }

    public class DiagnosticsNotesResDTO
    {
        public long notes_id { get; set; }
        public long home_diagnostics_id { get; set; }
        public string notes { get; set; }
        public int priority { get; set; }
        public DateTime created_datetime { get; set; }
        public bool is_active { get; set; }
    }


}
