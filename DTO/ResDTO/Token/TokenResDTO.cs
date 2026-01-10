using System;

namespace chc_pharma_API.DTO.ResDTO.Token
{
    public class TokenResDTO
    {
        public string Token { get; set; }
        public int ExpiryTime { get; set; }
        public TokenResDTO(string token, int expiryTime)
        {
            Token = token;
            ExpiryTime = expiryTime;
        }
    }

    public class TokenClaim
    {
        
        public long id {  get; set; }
        public Guid gu_id { get; set; }
        public string phone_no { get; set; }
        public string token_type { get; set; }

    }
}
