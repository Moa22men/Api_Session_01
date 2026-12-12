using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Caching.Distributed;
using ServiceAbstraction;
using System.Text.Json;

namespace Service
{
    public class CacheService(IDistributedCache _cache) : ICacheService
    {
        public async Task SetAsync(string cacheKey, object response, TimeSpan timeToLive)
        {
            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await _cache.SetStringAsync(cacheKey, json, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = timeToLive
            });
        }

        public async Task<string?> GetAsync(string cacheKey)
            => await _cache.GetStringAsync(cacheKey);
    }
}
