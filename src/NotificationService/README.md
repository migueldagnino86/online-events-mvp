# NotificationService

Background worker that consumes EventCreated messages from SQS.

---

# Responsibilities

- Poll SQS queue
- Deserialize EventCreated message
- Ensure idempotent processing
- Persist processed message
- Log notification (MVP)

---

# Database

Database: `notifications_db`

Contains:

- processed_messages (idempotency tracking)

---

# Flow

SNS → SQS → NotificationService

---

# Idempotency

Each messageId is stored in processed_messages.

Duplicate messages are ignored.

---

# Running Standalone

dotnet run --project src/NotificationService/NotificationService.Worker

---

# Queue Configuration

Queue URL provided via: Aws__SqsQueueUrl

# IAM Task Role must allow:

- sqs:ReceiveMessage
- sqs:DeleteMessage
- sqs:GetQueueAttributes