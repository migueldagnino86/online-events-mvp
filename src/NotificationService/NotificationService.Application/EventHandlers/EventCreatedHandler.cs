using NotificationService.Application.Abstractions;
using NotificationService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Application.EventHandlers
{
    public sealed class EventCreatedHandler
    {
        private readonly IProcessedMessageStore _store;
        private readonly INotificationSender _sender;

        public EventCreatedHandler(IProcessedMessageStore store, INotificationSender sender)
        {
            _store = store;
            _sender = sender;
        }

        public async Task HandleAsync(string messageId, EventCreatedMessage evt, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(messageId))
                throw new ArgumentException("messageId is required.");

            if (await _store.WasProcessedAsync(messageId, ct))
                return;

            // MVP "notification" (log). Later: email/SMS/whatsapp provider.
            await _sender.SendEventCreatedAsync(evt.EventId, evt.Title, ct);

            await _store.MarkProcessedAsync(messageId, ct);
        }
    }
}
