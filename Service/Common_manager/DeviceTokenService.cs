using chc_pharma_API.IService.ICommon_manager;
using System.Collections.Concurrent;
using System.Text.Json;

namespace chc_pharma_API.Service.Common_manager
{
    public class DeviceTokenService : IDeviceTokenService
    {
        private readonly string _filePath = "deviceTokens.json";
        private readonly object _lock = new();

        public async Task AddToken(string userId, string token)
        {
            var data = await ReadData();
            if (!data.ContainsKey(userId))
                data[userId] = new List<string>();

            if (!data[userId].Contains(token))
                data[userId].Add(token);

            await WriteData(data);
        }

        public async Task RemoveToken(string token)
        {
            var data = await ReadData();

            foreach (var userId in data.Keys.ToList())
                data[userId].Remove(token);

            await WriteData(data);
        }

        public async Task<List<string>> GetTokensForUser(string userId)
        {
            var data = await ReadData();
            return data.ContainsKey(userId) ? new List<string>(data[userId]) : new List<string>();
        }

        private async Task<Dictionary<string, List<string>>> ReadData()
        {
            if (!File.Exists(_filePath)) return new Dictionary<string, List<string>>();

            var json = await File.ReadAllTextAsync(_filePath);
            return JsonSerializer.Deserialize<Dictionary<string, List<string>>>(json)
                   ?? new Dictionary<string, List<string>>();
        }

        private async Task WriteData(Dictionary<string, List<string>> data)
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(_filePath, json);
        }
    }
}
