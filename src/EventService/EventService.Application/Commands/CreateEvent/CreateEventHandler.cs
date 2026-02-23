using EventService.Application.Abstractions;
using EventService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.Commands.CreateEvent
{
    public sealed class CreateEventHandler : IRequestHandler<CreateEventCommand, long>
    {
        private readonly DbContext _db;
        private readonly IEventPublisher _publisher;
        private readonly ICacheService? _cache; // null si Redis disabled

        private const string CacheVersionKey = "events:cacheVersion";
        private static readonly TimeSpan CacheVersionTtl = TimeSpan.FromDays(7);

        public CreateEventHandler(DbContext db, IEventPublisher publisher, ICacheService? cache)
        {
            _db = db;
            _publisher = publisher;
            _cache = cache;
        }

        public async Task<long> Handle(CreateEventCommand request, CancellationToken ct)
        {
            var req = request.Request;

            if (string.IsNullOrWhiteSpace(req.Title))
                throw new ArgumentException("Title is required.");

            if (req.EndsAtUtc <= req.StartsAtUtc)
                throw new ArgumentException("EndsAtUtc must be greater than StartsAtUtc.");

            var ev = new Event
            {
                Title = req.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(req.Description) ? null : req.Description.Trim(),
                StartsAtUtc = req.StartsAtUtc,
                EndsAtUtc = req.EndsAtUtc,
                VenueName = string.IsNullOrWhiteSpace(req.VenueName) ? null : req.VenueName.Trim(),
                City = string.IsNullOrWhiteSpace(req.City) ? null : req.City.Trim(),
                Country = string.IsNullOrWhiteSpace(req.Country) ? null : req.Country.Trim(),
                Zones = req.Zones.Select(z => new EventZone
                {
                    Name = z.Name.Trim(),
                    Capacity = z.Capacity,
                    PriceAmount = z.PriceAmount,
                    PriceCurrency = z.PriceCurrency.Trim().ToUpperInvariant()
                }).ToList()
            };

            _db.Set<Event>().Add(ev);
            await _db.SaveChangesAsync(ct);

            await _publisher.PublishEventCreatedAsync(
                new EventCreatedMessage(ev.Id, ev.Title, ev.StartsAtUtc, ev.EndsAtUtc, ev.CreatedAtUtc),
                ct);

            // Invalidate cached pages (simple global version bump)
            if (_cache is not null)
            {
                var current = await _cache.GetLongAsync(CacheVersionKey, defaultValue: 1, ct);
                await _cache.SetLongAsync(CacheVersionKey, current + 1, CacheVersionTtl, ct);
            }

            return ev.Id;
        }
    }
}
