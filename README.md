# Banking Customer Management API

A basic but professional **ASP.NET Core Web API** project for managing banking customers, accounts, and transaction records.

## Tech Stack

- C#
- ASP.NET Core Web API
- SQL Server
- Entity Framework Core
- LINQ
- Swagger
- Postman
- Git/GitHub

## Features

- Customer CRUD operations
- Account creation and status update
- Account balance checking
- Credit and debit transaction processing
- Transaction history by account
- Date-based transaction filtering
- Basic validation and exception handling
- Layered structure using Controllers and Services

## Run Locally

```bash
git clone https://github.com/passionateaspireddatascientist/banking-customer-management.git
cd banking-customer-management-api
dotnet restore
dotnet ef database update
dotnet run
```

Swagger:

```text
https://localhost:5001/swagger
```

## Update Connection String

Edit `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=BankingCustomerDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## Main API Endpoints

| Method | Endpoint                                | Description                     |
| ------ | --------------------------------------- | ------------------------------- |
| GET    | `/api/customers`                        | Get all customers               |
| POST   | `/api/customers`                        | Create customer                 |
| PUT    | `/api/customers/{id}`                   | Update customer                 |
| DELETE | `/api/customers/{id}`                   | Delete customer                 |
| POST   | `/api/accounts`                         | Create account                  |
| GET    | `/api/accounts/{id}/balance`            | Check balance                   |
| POST   | `/api/transactions`                     | Create credit/debit transaction |
| GET    | `/api/transactions/account/{accountId}` | Get account transaction history |
