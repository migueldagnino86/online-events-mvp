using Microsoft.Extensions.Logging;
using NotificationService.Application.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Infrastructure.Sending
{
    public sealed class ConsoleNotificationSender : INotificationSender
    {
        private readonly ILogger<ConsoleNotificationSender> _log;

        public ConsoleNotificationSender(ILogger<ConsoleNotificationSender> log) => _log = log;

        public Task SendEventCreatedAsync(long eventId, string title, CancellationToken ct)
        {
            _log.LogInformation("NOTIFY (MVP): EventCreated eventId={EventId}, title={Title}", eventId, title);
            return Task.CompletedTask;
        }
    }
}
