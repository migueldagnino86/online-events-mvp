using EventService.Application.Abstractions;
using Microsoft.Extensions.Caching.Distributed;

namespace EventService.Infrastructure.Caching
{
    public sealed class RedisCacheService : ICacheService
    {
        private readonly IDistributedCache _cache;

        public RedisCacheService(IDistributedCache cache) => _cache = cache;

        public Task<string?> GetStringAsync(string key, CancellationToken ct)
            => _cache.GetStringAsync(key, ct);

        public Task SetStringAsync(string key, string value, TimeSpan ttl, CancellationToken ct)
            => _cache.SetStringAsync(key, value, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = ttl
            }, ct);

        public async Task<long> GetLongAsync(string key, long defaultValue, CancellationToken ct)
        {
            var s = await _cache.GetStringAsync(key, ct);
            return long.TryParse(s, out var v) ? v : defaultValue;
        }

        public Task SetLongAsync(string key, long value, TimeSpan ttl, CancellationToken ct)
            => SetStringAsync(key, value.ToString(), ttl, ct);
    }
}
