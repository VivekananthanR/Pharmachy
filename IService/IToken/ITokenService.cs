using chc_pharma_API.DTO.ResDTO.Token;

namespace chc_pharma_API.IService.IToken
{
    public interface ITokenService
    {
        public TokenResDTO GetToken(string UserID, string UserName, string Password);
    }
}
