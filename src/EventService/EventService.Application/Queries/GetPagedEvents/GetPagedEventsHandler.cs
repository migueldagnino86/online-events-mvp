using EventService.Application.Abstractions;
using EventService.Application.DTOs;
using EventService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace EventService.Application.Queries.GetPagedEvents
{
    public sealed class GetPagedEventsHandler : IRequestHandler<GetPagedEventsQuery, PagedResult<EventListItemDto>>
    {
        private readonly DbContext _db;
        private readonly ICacheService? _cache;

        private const int MaxPageSize = 100;

        private const string CacheVersionKey = "events:cacheVersion";
        private static readonly TimeSpan CacheVersionTtl = TimeSpan.FromDays(7);

        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public GetPagedEventsHandler(DbContext db, ICacheService? cache)
        {
            _db = db;
            _cache = cache;
        }

        public async Task<PagedResult<EventListItemDto>> Handle(GetPagedEventsQuery request, CancellationToken ct)
        {
            var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
            var pageSize = request.PageSize is < 1 or > MaxPageSize ? 20 : request.PageSize;

            // Cache key depends on cacheVersion
            if (_cache is not null)
            {
                var v = await _cache.GetLongAsync(CacheVersionKey, defaultValue: 1, ct);
                // Ensure version key stays alive (best effort)
                await _cache.SetLongAsync(CacheVersionKey, v, CacheVersionTtl, ct);

                var key = $"events:v{v}:p{pageNumber}:s{pageSize}";
                var cached = await _cache.GetStringAsync(key, ct);
                if (!string.IsNullOrWhiteSpace(cached))
                {
                    var fromCache = JsonSerializer.Deserialize<PagedResult<EventListItemDto>>(cached, JsonOpts);
                    if (fromCache is not null) return fromCache;
                }

                var fresh = await LoadFromDbAsync(pageNumber, pageSize, ct);

                var json = JsonSerializer.Serialize(fresh, JsonOpts);
                await _cache.SetStringAsync(key, json, ttl: TimeSpan.FromSeconds(30), ct);

                return fresh;
            }

            return await LoadFromDbAsync(pageNumber, pageSize, ct);
        }

        private async Task<PagedResult<EventListItemDto>> LoadFromDbAsync(int pageNumber, int pageSize, CancellationToken ct)
        {
            var baseQuery = _db.Set<Event>().AsNoTracking();

            var total = await baseQuery.CountAsync(ct);

            var items = await baseQuery
                .OrderByDescending(x => x.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(x => new EventListItemDto(
                    x.Id,
                    x.Title,
                    x.StartsAtUtc,
                    x.EndsAtUtc,
                    x.VenueName,
                    x.City,
                    x.Country,
                    x.CreatedAtUtc))
                .ToListAsync(ct);

            return new PagedResult<EventListItemDto>(items, pageNumber, pageSize, total);
        }
    }
}
