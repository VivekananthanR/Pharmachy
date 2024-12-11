using chc_pharma_API.DTO.ResDTO.Token;

namespace chc_pharma_API.IService.IToken
{
    public interface ITokenService
    {
        public TokenResDTO GetToken(string patient_id, string gu_id, string phone_no, string token_type);
    }
}
