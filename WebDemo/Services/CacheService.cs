using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Caching.Distributed;

namespace WebDemo.Services
{
    public class CacheService
    {
        private readonly IDistributedCache _distributedCache;
        private readonly JsonSerializerOptions _jsonSerializerOptions;

        public CacheService(IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
            _jsonSerializerOptions = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles
            };
        }

        public async Task SetAsync<T>(string key, T value, int minutes)
        {
            string jsonValue = JsonSerializer.Serialize(value, _jsonSerializerOptions);

            DistributedCacheEntryOptions options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(minutes)
            };

            await _distributedCache.SetStringAsync(key, jsonValue, options);
        }

        public async Task<T?> GetAsync<T>(string key)
        {
            string? jsonValue = await _distributedCache.GetStringAsync(key);

            if (string.IsNullOrEmpty(jsonValue))
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(jsonValue, _jsonSerializerOptions);
        }

        public async Task RemoveAsync(string key)
        {
            await _distributedCache.RemoveAsync(key);
        }
    }
}
