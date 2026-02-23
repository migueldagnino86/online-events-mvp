using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.DTOs
{
    public sealed record EventListItemDto(
        long Id,
        string Title,
        DateTimeOffset StartsAtUtc,
        DateTimeOffset EndsAtUtc,
        string? VenueName,
        string? City,
        string? Country,
        DateTimeOffset CreatedAtUtc
    );
}
