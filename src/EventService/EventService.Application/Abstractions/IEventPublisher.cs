using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventService.Application.Abstractions
{
    public interface IEventPublisher
    {
        Task PublishEventCreatedAsync(EventCreatedMessage message, CancellationToken ct);
    }

    public sealed record EventCreatedMessage(
        long EventId,
        string Title,
        DateTimeOffset StartsAtUtc,
        DateTimeOffset EndsAtUtc,
        DateTimeOffset CreatedAtUtc
    );
}
