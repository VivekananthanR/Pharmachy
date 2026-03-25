using   chc_pharma_API.Common;
using Google.Apis.Http;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class NotificationsReqDTO
    {
    }

    public class GetDeliveryBoyNotificationListReqDTO
    {
        public string to_gu_id { get; set; }
        public DateTime? from_date { get; set; }
        public DateTime? to_date { get; set; }
        public int pageNumber { get; set; }
        public int pageSize { get; set; }
        public int offset => (pageNumber - 1) * pageSize;       

        #region Query


        internal static string push_notification_select()
        {

            string condition = $@" to_gu_id = @to_gu_id
                                and  (@from_date IS NULL OR @to_date IS NULL OR 
                                (created_date BETWEEN CAST(@from_date AS DATETIME)  AND DATEADD(SECOND, -1, DATEADD(DAY, 1, CAST(@to_date AS DATETIME))) ))
                                and is_active = 1";

            return $@"SELECT COUNT(1)  as totalRecord 
               FROM  {Tbl.push_notification}
                    where {condition};
                    SELECT
                    notification_id, title, body, data, is_read, created_date
                    FROM {Tbl.push_notification}
                    where {condition}
                    ORDER BY notification_id DESC
                    OFFSET @offset ROWS FETCH NEXT @pageSize ROWS ONLY;
";
        }

        #endregion
    }

    public class GetDeliveryBoyNotificationListResDTO
    {
        public long notification_id { get; set; }
        public string title { get; set; }
        public string body { get; set; }
        public string data { get; set; }
        public bool is_read { get; set; }
        public DateTime? created_date { get; set; }
    }

    
}
