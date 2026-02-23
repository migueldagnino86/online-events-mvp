using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Domain.Entities
{
    public sealed class ProcessedMessage
    {
        public string MessageId { get; set; } = default!;
        public DateTimeOffset ProcessedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    }
}
