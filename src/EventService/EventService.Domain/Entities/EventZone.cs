using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Domain.Entities
{
    public sealed class EventZone
    {
        public long Id { get; set; }

        public long EventId { get; set; }

        public string Name { get; set; } = default!;
        public int Capacity { get; set; }

        public decimal PriceAmount { get; set; }
        public string PriceCurrency { get; set; } = "USD";

        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    }
}
