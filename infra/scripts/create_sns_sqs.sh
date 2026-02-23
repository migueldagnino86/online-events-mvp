#!/usr/bin/env bash
set -euo pipefail

REGION="${1:-us-east-1}"
PREFIX="${2:-event-mvp}"
ACCOUNT_ID="$(aws sts get-caller-identity --query Account --output text)"
echo "Using REGION=$REGION PREFIX=$PREFIX ACCOUNT_ID=$ACCOUNT_ID"

TOPIC_NAME="${PREFIX}-event-created-topic"
QUEUE_NAME="${PREFIX}-event-created-queue"
DLQ_NAME="${PREFIX}-event-created-dlq"

echo "1) Create SNS topic..."
TOPIC_ARN="$(aws sns create-topic \
  --name "$TOPIC_NAME" \
  --region "$REGION" \
  --query TopicArn --output text)"
echo "TOPIC_ARN=$TOPIC_ARN"

echo "2) Create SQS DLQ..."
DLQ_URL="$(aws sqs create-queue \
  --queue-name "$DLQ_NAME" \
  --region "$REGION" \
  --query QueueUrl --output text)"
DLQ_ARN="$(aws sqs get-queue-attributes \
  --queue-url "$DLQ_URL" \
  --attribute-names QueueArn \
  --region "$REGION" \
  --query Attributes.QueueArn --output text)"
echo "DLQ_URL=$DLQ_URL"
echo "DLQ_ARN=$DLQ_ARN"

echo "3) Create SQS main queue with redrive policy (DLQ)..."
REDRIVE_POLICY=$(cat <<EOF
{"deadLetterTargetArn":"$DLQ_ARN","maxReceiveCount":"5"}
EOF
)

QUEUE_URL="$(aws sqs create-queue \
  --queue-name "$QUEUE_NAME" \
  --attributes RedrivePolicy="$REDRIVE_POLICY" \
  --region "$REGION" \
  --query QueueUrl --output text)"
QUEUE_ARN="$(aws sqs get-queue-attributes \
  --queue-url "$QUEUE_URL" \
  --attribute-names QueueArn \
  --region "$REGION" \
  --query Attributes.QueueArn --output text)"
echo "QUEUE_URL=$QUEUE_URL"
echo "QUEUE_ARN=$QUEUE_ARN"

echo "4) Allow SNS topic to publish to SQS (Queue Policy)..."
POLICY=$(cat <<EOF
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Sid": "Allow-SNS-SendMessage",
      "Effect": "Allow",
      "Principal": { "Service": "sns.amazonaws.com" },
      "Action": "sqs:SendMessage",
      "Resource": "$QUEUE_ARN",
      "Condition": {
        "ArnEquals": { "aws:SourceArn": "$TOPIC_ARN" }
      }
    }
  ]
}
EOF
)

aws sqs set-queue-attributes \
  --queue-url "$QUEUE_URL" \
  --attributes Policy="$POLICY" \
  --region "$REGION"

echo "5) Subscribe SQS to SNS topic..."
SUB_ARN="$(aws sns subscribe \
  --topic-arn "$TOPIC_ARN" \
  --protocol sqs \
  --notification-endpoint "$QUEUE_ARN" \
  --region "$REGION" \
  --query SubscriptionArn --output text)"
echo "SUBSCRIPTION_ARN=$SUB_ARN"

echo
echo "DONE ✅"
echo "Export these values:"
echo "SNS_TOPIC_ARN=$TOPIC_ARN"
echo "SQS_QUEUE_URL=$QUEUE_URL"
echo "SQS_QUEUE_ARN=$QUEUE_ARN"
echo "SQS_DLQ_URL=$DLQ_URL"
echo "SQS_DLQ_ARN=$DLQ_ARN"