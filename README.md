# Shopping Microservices Project

This project contains three independent ASP.NET Core Web API microservices for a shopping system:

- **ProductService**: Manages products (CRUD operations)
- **OrderService**: Handles orders (create, list, etc.)
- **CustomerService**: Manages customers (CRUD operations)

## How to Run

1. Open three terminals in the root project directory.
2. Start each service with:
   - `dotnet run --project ProductService/ProductService.csproj`
   - `dotnet run --project OrderService/OrderService.csproj`
   - `dotnet run --project CustomerService/CustomerService.csproj`

Each service will run on a different port (see launchSettings.json in each service for details).

## How to Test

- Use tools like Postman or curl to make HTTP requests to each service's endpoints.
- Example endpoints:
  - ProductService: `GET http://localhost:5000/api/products`
  - OrderService: `GET http://localhost:5001/api/orders`
  - CustomerService: `GET http://localhost:5002/api/customers`

## Next Steps

- Implement API endpoints for each service.
- Add service-to-service communication if needed (e.g., OrderService calls ProductService).
- Add authentication, database, etc. as required.
