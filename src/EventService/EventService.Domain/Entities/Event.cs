using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Domain.Entities
{
    public sealed class Event
    {
        public long Id { get; set; }

        public string Title { get; set; } = default!;
        public string? Description { get; set; }

        public DateTimeOffset StartsAtUtc { get; set; }
        public DateTimeOffset EndsAtUtc { get; set; }

        public string? VenueName { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

        public List<EventZone> Zones { get; set; } = new();
    }
}
