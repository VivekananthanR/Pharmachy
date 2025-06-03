using chc_pharma_API.Common;
using chc_pharma_API.IService.ICommon_manager;
using System.Collections.Concurrent;
using System.Text.Json;

namespace chc_pharma_API.Service.Common_manager
{
    public class DeviceTokenService : IDeviceTokenService
    {
        private readonly string _filePath = "deviceTokens.json";
        private readonly object _lock = new();

        public async Task AddToken(string userId, string token, string appName)
        {
            try
            {
                var data = await ReadData(appName);

                if (!data.ContainsKey(userId))
                    data[userId] = new List<string>();

                if (!data[userId].Contains(token))
                {
                    data[userId].Clear();
                    data[userId].Add(token);
                }

                await WriteData(data, appName);
            }
            catch (Exception ex)
            {
                CommonFunctions.ILoging(new { userId, token }, ex.ToString());
            }
        }

        public async Task RemoveToken(string token, string appName)
        {
            var data = await ReadData(appName);

            foreach (var userId in data.Keys.ToList())
                data[userId].Remove(token);

            await WriteData(data, appName);
        }

        public async Task<List<string>> GetTokensForUser(string userId, string appName)
        {
            var data = await ReadData(appName);
            return data.ContainsKey(userId) ? new List<string>(data[userId]) : new List<string>();
        }

        public async Task<Dictionary<string, List<string>>> ReadData(string appName)
        {
            string filePath = CommonFunctions.deviceToken_GetFilePath(appName);

            if (!File.Exists(filePath))
            {
                // Return a new dictionary if file doesn't exist
                return new Dictionary<string, List<string>>();
            }

            var jsonString = await File.ReadAllTextAsync(filePath);

            if (string.IsNullOrWhiteSpace(jsonString))
            {
                // Return an empty dictionary if file is empty
                return new Dictionary<string, List<string>>();
            }

            try
            {
                var data = JsonSerializer.Deserialize<Dictionary<string, List<string>>>(jsonString);
                return data ?? new Dictionary<string, List<string>>();
            }
            catch (JsonException ex)
            {
                // Optionally log the issue
                Console.WriteLine("Failed to parse device tokens JSON: " + ex.Message);
                return new Dictionary<string, List<string>>();
            }
        }




        public async Task WriteData(Dictionary<string, List<string>> data, string appName)
        {
            string filePath = CommonFunctions.deviceToken_GetFilePath(appName); ;

            var jsonString = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            await File.WriteAllTextAsync(filePath, jsonString);
        }

    }
}
