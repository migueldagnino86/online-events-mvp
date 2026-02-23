using Amazon.SQS;
using Amazon.SQS.Model;
using Microsoft.Extensions.Logging;
using NotificationService.Application.DTOs;
using System.Text.Json;


namespace NotificationService.Infrastructure.Messaging
{
    public sealed class SqsConsumer
    {
        private readonly IAmazonSQS _sqs;
        private readonly ILogger<SqsConsumer> _log;

        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public SqsConsumer(IAmazonSQS sqs, ILogger<SqsConsumer> log)
        {
            _sqs = sqs;
            _log = log;
        }

        public async Task<IReadOnlyList<ConsumedMessage<EventCreatedMessage>>> ReceiveEventCreatedBatchAsync(
            string queueUrl,
            CancellationToken ct)
        {
            var resp = await _sqs.ReceiveMessageAsync(new ReceiveMessageRequest
            {
                QueueUrl = queueUrl,
                MaxNumberOfMessages = 10,
                WaitTimeSeconds = 20,
                VisibilityTimeout = 60
            }, ct);

            var list = new List<ConsumedMessage<EventCreatedMessage>>();

            foreach (var m in resp.Messages)
            {
                try
                {
                    // Handle SNS envelope
                    if (TryParseSnsEnvelope(m.Body, out var envelope))
                    {
                        var evt = JsonSerializer.Deserialize<EventCreatedMessage>(envelope!.Message, JsonOpts);
                        if (evt is not null)
                        {
                            list.Add(new ConsumedMessage<EventCreatedMessage>(
                                MessageId: envelope.MessageId, // SNS messageId -> idempotency
                                Payload: evt,
                                ReceiptHandle: m.ReceiptHandle
                            ));
                        }
                    }
                    else
                    {
                        // if direct SQS (without SNS), try deserialize directly
                        var evt = JsonSerializer.Deserialize<EventCreatedMessage>(m.Body, JsonOpts);
                        if (evt is not null)
                        {
                            list.Add(new ConsumedMessage<EventCreatedMessage>(
                                MessageId: m.MessageId,
                                Payload: evt,
                                ReceiptHandle: m.ReceiptHandle
                            ));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _log.LogError(ex, "Failed to parse message body. Leaving in queue for retry/DLQ.");
                }
            }

            return list;
        }

        public Task DeleteAsync(string queueUrl, string receiptHandle, CancellationToken ct)
            => _sqs.DeleteMessageAsync(queueUrl, receiptHandle, ct);

        private static bool TryParseSnsEnvelope(string body, out SnsEnvelope? envelope)
        {
            envelope = null;
            try
            {
                envelope = JsonSerializer.Deserialize<SnsEnvelope>(body, JsonOpts);
                return envelope is not null && !string.IsNullOrWhiteSpace(envelope.MessageId) && !string.IsNullOrWhiteSpace(envelope.Message);
            }
            catch
            {
                return false;
            }
        }
    }

    public sealed record ConsumedMessage<T>(
        string MessageId,
        T Payload,
        string ReceiptHandle
    );
}
