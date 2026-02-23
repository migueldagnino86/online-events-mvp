# Infrastructure

This folder contains AWS-related deployment artifacts.

---

# Includes

- ECS Task Definitions
- SNS + SQS creation scripts
- Docker Compose for local development

---

# AWS Components

- SNS Topic
- SQS Queue + DLQ
- ECS Fargate
- RDS (PostgreSQL)
- ElastiCache (Redis)

---

# Local Infra

Start local environment:

docker compose -f docker-compose.local.yml up -d

---

# Production Deployment

1. Push images to ECR
2. Register Task Definitions
3. Deploy ECS services
4. Attach IAM Task Roles
