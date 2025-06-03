using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ReqDTO
{
    public class CallsReqDTO
    {
        public long? call_id { get; set; }
        public Guid? gu_id { get; set; }
        public string channelName { get; set; }
        public string callerId { get; set; }
        public string receiverId { get; set; }
        public string status { get; set; } // "ringing", "ongoing", "ended"
        public string token { get; set; }
        public string caller_type { get; set; }
        public DateTime? startedAt { get; set; }
        public DateTime? acceptedAt { get; set; }
        public DateTime? endedAt { get; set; }

        #region Query

        internal static string call_insert()
        {
            return $@"INSERT INTO {Tbl.call}
            (channelName, callerId, receiverId, status, token, caller_type, startedAt)
            VALUES(@channelName, @callerId, @receiverId, @status, @token, @caller_type, @startedAt)";
        }

        internal static string call_update()
        {
            return $@"UPDATE {Tbl.call}
                    SET	status = @status, acceptedAt = @acceptedAt, endedAt = @endedAt
                    WHERE call_id = @call_id";
        }

        #endregion
    }



    public class AcceptCallReqDTO
    {
        public string channelName { get; set; }
        public long? call_id { get; set; }
        public string app_name { get; set; }

        #region Query

        internal static string call_select()
        {
            return $@"SELECT call_id, callerId, receiverId, caller_type, token, status, startedAt, acceptedAt, endedAt
                    FROM {Tbl.call}
                    WHERE call_id = @call_id
                    AND channelName = @channelName";
        }

        #endregion
    }


    public class EndCallReqDTO
    {
        public string channelName { get; set; }
        public long? call_id { get; set; }
        public string app_name { get; set; }
    }


    public class InitiateCallReqDTO
    {
        public string CallerId { get; set; }
        public long? consultation_bookings_id { get; set; }
        public string ReceiverId { get; set; }
        public string ChannelName { get; set; }
        public string CallerType { get; set; } // "patient" or "doctor"
        public string appName { get; set; }
        public string token { get; set; }
        public string caller_Name { get; set; }
    }

}
