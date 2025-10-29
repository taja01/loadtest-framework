using System.Text.Json;

namespace LoadTestFramework.Configuration
{
    public static class ConfigLoader
    {
        public static async Task<LoadTestConfig> LoadAsync(string filePath)
        {
            using var stream = File.OpenRead(filePath);
            var config = await JsonSerializer.DeserializeAsync<LoadTestConfig>(stream, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return config;
        }
    }
}
