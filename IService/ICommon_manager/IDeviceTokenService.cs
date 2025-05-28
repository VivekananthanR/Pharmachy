namespace chc_pharma_API.IService.ICommon_manager
{
    public interface IDeviceTokenService
    {
        Task AddToken(string userId, string token, string appName);
        Task RemoveToken(string token, string appName);
        Task<List<string>> GetTokensForUser(string userId, string appName);
    }
}
