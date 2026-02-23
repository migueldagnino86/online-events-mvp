# 🎟 Event-Driven MVP – AWS + .NET 9 + Next.js

This project demonstrates a production-ready microservices architecture using:

- .NET 9
- PostgreSQL (Database per microservice)
- Redis (Optional caching)
- AWS SNS + SQS (Event-driven communication)
- ECS Fargate ready
- Next.js (React + TypeScript) frontend

---

# 🏗 Architecture Overview

## Microservices

### 1️⃣ EventService (HTTP API)
- Handles event creation and querying
- Persists data in `events_db`
- Publishes `EventCreated` events to SNS
- Uses Redis for optional caching of GET /events

### 2️⃣ NotificationService (Worker)
- Listens to SQS queue
- Processes `EventCreated` events
- Ensures idempotency via `processed_messages`
- Persists data in `notifications_db`

---

## 🔄 Communication Model

### Synchronous (HTTP)

Frontend → EventService

### Asynchronous (Event-Driven)

EventService → SNS Topic → SQS Queue → NotificationService

---

# 📦 Project Structure
src/
├── EventService/
├── NotificationService/
└── webapp/

infra/
├── task-definitions/
└── scripts/

---

# 🚀 Running Locally

## 1️⃣ Start Infrastructure

From root:

```bash
docker compose -f docker-compose.local.yml up -d --build