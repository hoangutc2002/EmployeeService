using EmployeeService.Application.Interfaces;
using Microsoft.Extensions.Caching.Distributed;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EmployeeService.Infrastructure.Services
{
    public class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache)
        {
            _cache = cache;
        }

        public async Task<T?> GetAsync<T>(string key, CancellationToken ct)
        {
            var raw = await _cache.GetStringAsync(key, ct);
            if (string.IsNullOrWhiteSpace(raw)) return default;
            return JsonSerializer.Deserialize<T>(raw);
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken ct)
        {
            var raw = JsonSerializer.Serialize(value);
            await _cache.SetStringAsync(
                key,
                raw,
                new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = ttl },
                ct
            );
        }

        public Task RemoveAsync(string key, CancellationToken ct)
            => _cache.RemoveAsync(key, ct);
    }
}
