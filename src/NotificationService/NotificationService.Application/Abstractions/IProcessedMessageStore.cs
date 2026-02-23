using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Application.Abstractions
{
    public interface IProcessedMessageStore
    {
        Task<bool> WasProcessedAsync(string messageId, CancellationToken ct);
        Task MarkProcessedAsync(string messageId, CancellationToken ct);
    }
}
