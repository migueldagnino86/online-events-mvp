using EventService.Application.DTOs;
using EventService.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.Queries.GetEventById
{
    public sealed class GetEventByIdHandler : IRequestHandler<GetEventByIdQuery, EventDetailsDto?>
    {
        private readonly DbContext _db;

        public GetEventByIdHandler(DbContext db) => _db = db;

        public async Task<EventDetailsDto?> Handle(GetEventByIdQuery request, CancellationToken ct)
        {
            var ev = await _db.Set<Event>()
                .AsNoTracking()
                .Include(x => x.Zones)
                .FirstOrDefaultAsync(x => x.Id == request.Id, ct);

            if (ev is null) return null;

            return new EventDetailsDto(
                ev.Id,
                ev.Title,
                ev.Description,
                ev.StartsAtUtc,
                ev.EndsAtUtc,
                ev.VenueName,
                ev.City,
                ev.Country,
                ev.CreatedAtUtc,
                ev.Zones
                  .OrderBy(z => z.Id)
                  .Select(z => new EventZoneDto(z.Id, z.Name, z.Capacity, z.PriceAmount, z.PriceCurrency))
                  .ToList());
        }
    }
}
