# EventService

EventService is the HTTP API responsible for managing events.

---

# Responsibilities

- Create events
- Query events (paginated)
- Publish EventCreated messages to SNS
- Optional Redis caching

---

# Database

Database: `events_db`

Owned exclusively by EventService.

---

# Endpoints

## POST /events
Creates a new event.

## GET /events?pageNumber=&pageSize=
Returns paginated events.

## GET /events/{id}
Returns event details.

---

# Architecture

Clean Architecture layers:

- Domain
- Application
- Infrastructure
- API

---

# Event Publishing

After creating an event:

1. Persist to DB
2. Publish EventCreated to SNS

SNS Topic configured via: Aws__SnsTopicArn

# Caching

GET /events is cached using Redis if: Redis__Enabled=true


TTL configured via: Redis__DefaultTtlSeconds

# Running Standalone

dotnet run --project src/EventService/EventService.Api

Swagger:

http://localhost:8080/swagger