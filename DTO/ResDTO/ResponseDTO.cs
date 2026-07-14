using chc_pharma_API.Common;

namespace chc_pharma_API.DTO.ResDTO
{
    public class ResponseDTO
    {
        public bool Status { get; set; } = true;
        public string Message { get; set; } = string.Empty;
        public object Data { get; set; } = Array.Empty<object>();

        public ResponseDTO() { }

        public ResponseDTO(object data)
        {
            //Data = CommonFunctions.DataOnLive() ? ResponseEncrypt.EncryptData(data) : data;
            Data = ResponseEncrypt.EncryptData(data);
        }
        public ResponseDTO(object data, bool encrpt)
        {
            Data = data;
        }


        public ResponseDTO(bool status, string message, object data) : this(data)
        {
            Status = status;
            Message = message;
        }

        public ResponseDTO(bool status, string message)
        {
            Status = status;
            Message = message;
        }
    }

    public class StandardResDTO
    {
        public string Result { get; set; }
        public string? FailureReason { get; set; } = string.Empty;
        public dynamic? Data { get; set; } = Array.Empty<object>();
        public StandardResDTO() { }
        public StandardResDTO(string result, object data)
        {
            Result = result;
            Data = data;
        }
        public StandardResDTO(string result, string failureReason)
        {
            Result = result;
            FailureReason = failureReason;
        }
    }



}
