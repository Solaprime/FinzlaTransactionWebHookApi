# Transaction Webhook Service

## Overview

Transaction Webhook Service is an ASP.NET Core Web API that receives transaction webhook events from an external provider, persists transaction records into PostgreSQL, prevents duplicate processing through idempotency, and generates structured transaction summary records.

The service is designed to demonstrate reliable webhook processing with:

- Transaction ingestion
- Database persistence
- Duplicate event handling
- Derived business calculations
- Structured logging
- Containerized deployment readiness


---

# API Endpoint

## Receive Transaction Webhook

### Endpoint

```http
POST /webhooks/transactions
```

### Request Body

```json
{
  "transactionId": "TXN123",
  "amount": 10000,
  "currency": "NGN",
  "status": "SUCCESS"
}
```

### Successful Response

```json
{
  "message": "Processed successfully"
}
```

### Duplicate Transaction Response

```json
{
  "message": "Duplicate transaction ignored"
}
```

---

# Key Features

## Idempotent Transaction Processing

Webhook providers may send the same transaction multiple times due to retries or network failures.

The service prevents duplicate processing by enforcing a unique constraint on:

```
ExternalTransactionId
```

If a transaction with the same external identifier already exists, the request is safely ignored.

This ensures:

- No duplicate transaction records
- No duplicate fee calculations
- Safe webhook retries


---

## Derived Transaction Computation

For every transaction, the service generates a transaction summary containing:

- Transaction fee
- Net transaction amount


### Calculation Rule

```
Fee = Amount × 1%

Net Amount = Amount - Fee
```


### Example

Transaction Amount:

```
10,000 NGN
```

Fee:

```
10,000 × 1% = 100 NGN
```

Net Amount:

```
10,000 - 100 = 9,900 NGN
```


---

# Technology Stack

| Component | Technology |
|---|---|
| Backend | ASP.NET Core Web API |
| Language | C# |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Logging | Serilog |
| Testing | xUnit |
| Containerization | Docker |


---

# Database Design

## Transactions Table

Stores the original transaction received from the external provider.

| Column | Description |
|---|---|
| Id | Internal transaction identifier |
| ExternalTransactionId | Provider transaction identifier |
| Amount | Transaction amount |
| Currency | Transaction currency |
| Status | Transaction status |
| CreatedAt | Creation timestamp |


---

## TransactionSummaries Table

Stores calculated transaction results.

| Column | Description |
|---|---|
| Id | Internal identifier |
| TransactionId | Related transaction |
| Fee | Calculated transaction fee |
| NetAmount | Amount after fee deduction |
| CreatedAt | Creation timestamp |


---

# Logging

The application uses Serilog for structured logging.

The following events are captured:

- Transaction processing started
- Duplicate transaction detection
- Successful transaction processing
- Processing failures and exceptions


---

# Running Locally

## Prerequisites

Ensure the following are installed:

- .NET 8 SDK
- PostgreSQL
- Docker (optional)


---

## Run Application

```bash
dotnet run
```


---

## Run Automated Tests

```bash
dotnet test
```


---

## Run Using Docker

Build and start the application:

```bash
docker compose up --build
```


The API will be available at:

```
http://localhost:8080
```


---

# Project Structure

```
TransactionWebhookService

│
├── TransactionWebhook.Api
│   │
│   ├── Controllers
│   ├── Services
│   ├── Models
│   ├── Data
│   ├── Dockerfile
│   └── Program.cs
│
├── TransactionWebhook.Tests
│   │
│   └── TransactionServiceTests.cs
│
├── docker-compose.yml
│
└── README.md
```


---

# Automated Tests

The test suite covers:

## Transaction Processing

Verifies that:

- A valid transaction is stored
- A transaction summary is created
- Fee calculation is correct


## Idempotency

Verifies that:

- Sending the same transaction twice
- Does not create duplicate records


---

# Design Decisions

## 1. Database-Level Idempotency

A PostgreSQL unique constraint was selected for `ExternalTransactionId`.

This provides reliable duplicate protection even when multiple webhook requests are processed concurrently.


## 2. Separate Transaction Summary Storage

Derived transaction data is stored separately from the original transaction.

This keeps source transaction data immutable and allows business calculations to change independently.


---

# Rejected Alternative

## In-Memory Cache for Duplicate Detection

An in-memory cache was rejected because it does not provide reliable idempotency in distributed environments.

Multiple service instances or application restarts could result in duplicate processing.


---

# Failure Scenario

## Database Unavailable During Processing

If PostgreSQL becomes unavailable while processing a webhook:

1. The API fails the request.
2. An error is logged.
3. HTTP 500 is returned.
4. The external provider can retry the webhook.

Because idempotency is enforced at the database level, retries will not create duplicate transactions.


---

# AWS Deployment Approach

## Hosting

The application would be containerized using Docker and deployed using:

```
AWS ECS Fargate
```

ECS Fargate provides:

- Managed container execution
- Automatic scaling
- No server management


---

## PostgreSQL Setup

The database would be hosted using:

```
Amazon RDS PostgreSQL
```

Benefits:

- Automated backups
- Database maintenance
- High availability options
- Managed PostgreSQL infrastructure


---

## Secrets and Configuration Management

Sensitive configuration values would not be stored in source code.

Examples:

- Database credentials
- Webhook signing secrets
- External provider API keys

These would be stored using:

```
AWS Secrets Manager
```

and injected into the application during deployment.


---

## Logging and Monitoring

Application logging:

```
Serilog → CloudWatch Logs
```

Monitoring would include:

- API request count
- Error rate
- Response latency
- Database connectivity issues


---

## Webhook Security Considerations

The service should implement:

- HTTPS-only communication
- Webhook signature validation using HMAC
- Request payload validation
- Rate limiting
- Protection against replay attacks


---

# CI/CD Pipeline Outline

A simple deployment pipeline:

```
Developer Push
       |
       v
Build .NET Application
       |
       v
Run Automated Tests
       |
       v
Build Docker Image
       |
       v
Push Image to Container Registry
       |
       v
Deploy to AWS ECS Fargate
```

---

