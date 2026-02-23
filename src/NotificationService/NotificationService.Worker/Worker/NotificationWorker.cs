using NotificationService.Application.EventHandlers;
using NotificationService.Infrastructure.Messaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Worker.Worker
{
    public sealed class NotificationWorker : BackgroundService
    {
        private readonly ILogger<NotificationWorker> _log;
        private readonly IConfiguration _cfg;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly SqsConsumer _consumer;

        public NotificationWorker(
            ILogger<NotificationWorker> log,
            IConfiguration cfg,
            IServiceScopeFactory scopeFactory,
            SqsConsumer consumer)
        {
            _log = log;
            _cfg = cfg;
            _scopeFactory = scopeFactory;
            _consumer = consumer;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var queueUrl = _cfg["Aws:SqsQueueUrl"];
            if (string.IsNullOrWhiteSpace(queueUrl))
                throw new InvalidOperationException("Aws:SqsQueueUrl missing.");

            _log.LogInformation("NotificationService started. Listening queue={QueueUrl}", queueUrl);

            while (!stoppingToken.IsCancellationRequested)
            {
                var batch = await _consumer.ReceiveEventCreatedBatchAsync(queueUrl, stoppingToken);

                if (batch.Count == 0)
                    continue;

                foreach (var msg in batch)
                {
                    try
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var handler = scope.ServiceProvider.GetRequiredService<EventCreatedHandler>();

                        await handler.HandleAsync(msg.MessageId, msg.Payload, stoppingToken);

                        // If processed ok, delete from queue
                        await _consumer.DeleteAsync(queueUrl, msg.ReceiptHandle, stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _log.LogError(ex, "Failed processing messageId={MessageId}. It will be retried / sent to DLQ.", msg.MessageId);
                        // Do NOT delete, let it retry
                    }
                }
            }
        }
    }
}
