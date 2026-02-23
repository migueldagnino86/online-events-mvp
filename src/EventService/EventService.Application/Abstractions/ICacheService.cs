using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.Abstractions
{
    public interface ICacheService
    {
        Task<string?> GetStringAsync(string key, CancellationToken ct);
        Task SetStringAsync(string key, string value, TimeSpan ttl, CancellationToken ct);
        Task<long> GetLongAsync(string key, long defaultValue, CancellationToken ct);
        Task SetLongAsync(string key, long value, TimeSpan ttl, CancellationToken ct);
    }
}
