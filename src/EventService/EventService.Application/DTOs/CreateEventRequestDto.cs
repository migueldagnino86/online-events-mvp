using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.DTOs
{
    public sealed record CreateEventRequestDto(
        string Title,
        string? Description,
        DateTimeOffset StartsAtUtc,
        DateTimeOffset EndsAtUtc,
        string? VenueName,
        string? City,
        string? Country,
        List<CreateZoneRequestDto> Zones
    );
}
