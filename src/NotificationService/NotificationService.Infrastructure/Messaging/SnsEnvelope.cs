using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationService.Infrastructure.Messaging
{
    // SNS -> SQS wraps the original message in this JSON envelope.
    // We only need a few fields.
    public sealed record SnsEnvelope(
        string Type,
        string MessageId,
        string TopicArn,
        string Message,
        string Timestamp
    );
}
