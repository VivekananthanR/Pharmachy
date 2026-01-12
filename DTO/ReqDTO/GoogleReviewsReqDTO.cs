namespace chc_pharma_API.DTO.ReqDTO
{
    public class GoogleReviewsReqDTO
    {

        public int PageNumber { get; set; } 
        public int PageSize { get; set; } 

        public string SortColumn { get; set; } = "Rating"; 
        public string OrderBy { get; set; } 

        public string BranchName { get; set; }

    }

}
