using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using EventService.Application.Abstractions;
using Microsoft.Extensions.Configuration;
using System.Text.Json;


namespace EventService.Infrastructure.Messaging
{
    public sealed class SnsEventPublisher : IEventPublisher
    {
        private readonly IAmazonSimpleNotificationService _sns;
        private readonly string _topicArn;

        private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

        public SnsEventPublisher(IAmazonSimpleNotificationService sns, IConfiguration cfg)
        {
            _sns = sns;
            _topicArn = cfg["Aws:SnsTopicArn"] ?? throw new InvalidOperationException("Aws:SnsTopicArn missing.");
        }

        public async Task PublishEventCreatedAsync(EventCreatedMessage message, CancellationToken ct)
        {
            var json = JsonSerializer.Serialize(message, JsonOpts);

            var req = new PublishRequest
            {
                TopicArn = _topicArn,
                Message = json,
                MessageAttributes = new Dictionary<string, MessageAttributeValue>
                {
                    ["eventType"] = new() { DataType = "String", StringValue = "EventCreated" },
                    ["eventId"] = new() { DataType = "String", StringValue = message.EventId.ToString() }
                }
            };

            await _sns.PublishAsync(req, ct);
        }
    }
}
