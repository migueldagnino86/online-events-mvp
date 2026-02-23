using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.DTOs
{
    public sealed record EventDetailsDto(
        long Id,
        string Title,
        string? Description,
        DateTimeOffset StartsAtUtc,
        DateTimeOffset EndsAtUtc,
        string? VenueName,
        string? City,
        string? Country,
        DateTimeOffset CreatedAtUtc,
        IReadOnlyList<EventZoneDto> Zones
    );

    public sealed record EventZoneDto(
        long Id,
        string Name,
        int Capacity,
        decimal PriceAmount,
        string PriceCurrency
    );
}
