namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IDeviceTokenService
    {
        Task AddToken(string userId, string token);
        Task RemoveToken(string token);
        Task<List<string>> GetTokensForUser(string userId);
    }
}
