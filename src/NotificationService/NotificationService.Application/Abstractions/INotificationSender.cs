using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Application.Abstractions
{
    public interface INotificationSender
    {
        Task SendEventCreatedAsync(long eventId, string title, CancellationToken ct);
    }
}
