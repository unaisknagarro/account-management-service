# Account Management API

A container-ready ASP.NET Core microservice for account deposits, withdrawals, balance/details retrieval, and account deletion. The API separates controllers, DTOs, services, repositories, and its customer-service HTTP client.

## Run locally

Start the Customer Management API first. Its default address is `http://localhost:5245/`. Then, from this project directory, run:

```powershell
dotnet run
```

Swagger UI is at `/swagger`, the OpenAPI document is at `/swagger/v1/swagger.json`, and `/health` is the health endpoint.

## Endpoints

| Method | Route | Description |
| --- | --- | --- |
| `POST` | `/api/accounts/deposit` | Validate customer and deposit funds; creates that customer's account on the first deposit |
| `POST` | `/api/accounts/{accountId}/withdraw` | Validate customer and withdraw funds |
| `GET` | `/api/accounts/{accountId}` | Get account balance and the validated customer details |
| `DELETE` | `/api/accounts/{accountId}` | Delete account |

Deposit and withdrawal bodies contain `customer` (`id`, `name`, `email`, and optional `phone`) and a positive `amount` (up to two decimal places). The account service calls `GET /api/customers/{id}` on Customer Management before every deposit or withdrawal. It rejects missing customers and details that differ from the customer service record. Only one account per customer is supported; a deleted account can be recreated by depositing again. Insufficient funds return `409 Conflict`; a customer-service outage returns `503 Service Unavailable`.

## Customer service address

Configure `CustomerService:BaseUrl` in `appsettings.json` or use the environment variable `CustomerService__BaseUrl`. For containers on the same Docker network, set it to the customer service's network address, for example `http://customer-management-service:8080/`. Keep it as an absolute URL ending with `/`.

## Container

Build and run from this directory:

```powershell
docker build -t account-management-service .
docker run --rm -p 8080:8080 -e CustomerService__BaseUrl=http://customer-management-service:8080/ account-management-service
```

The image listens on port `8080` and runs as the non-root application user. Configure the API gateway to route `/api/accounts` and `/swagger` to this service.

## Storage

The included repository is thread-safe in-memory storage for a runnable example. Accounts and balances are lost when the process restarts; replace it with a persistent repository implementation for production use.
