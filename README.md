# InventoryHub

InventoryHub is a full-stack .NET 8 Blazor WebAssembly (ASP.NET Core Hosted) application. It demonstrates a complete e-commerce flow with product listing and shopping cart management, utilizing SQL Server and Entity Framework Core.

## Technologies Used
- **.NET 8 SDK**
- **Blazor WebAssembly** (Client)
- **ASP.NET Core Web API** (Server)
- **Entity Framework Core** (ORM)
- **SQL Server** (Database)
- **Bootstrap** (UI Styling)

## Project Structure
- **InventoryHub.Client**: Blazor WebAssembly frontend.
- **InventoryHub.Server**: ASP.NET Core Web API backend.
- **InventoryHub.Shared**: Shared library containing DTOs.

## Setup Instructions

1.  **Prerequisites**:
    - .NET 8 SDK
    - SQL Server (LocalDB or full instance)

2.  **Clone the repository**:
    ```bash
    git clone <repository-url>
    cd InventoryHub
    ```

3.  **Database Setup**:
    The project uses EF Core Migrations. The connection string is configured for `(localdb)\mssqllocaldb` in `InventoryHub.Server/appsettings.json`.
    
    To apply migrations and create the database:
    ```bash
    cd InventoryHub.Server
    dotnet ef database update
    ```
    *Note: The database will be automatically seeded with sample products.*

4.  **Run the Application**:
    Run the Server project (which hosts the Client):
    ```bash
    cd InventoryHub.Server
    dotnet run
    ```
    Open your browser to `https://localhost:7123` (or the port shown in the console).

## API Endpoints

### Products
- `GET /api/products`: Retrieves all available products.

### Cart
- `GET /api/cart`: Retrieves the current user's cart.
- `POST /api/cart`: Adds an item to the cart.
- `PUT /api/cart`: Updates item quantity (set to 0 to remove).
- `DELETE /api/cart`: Clears the entire cart.

## Performance Optimizations
- **AsNoTracking()**: Used for read-only queries (e.g., fetching products) to reduce EF Core change tracking overhead.
- **Projections**: Queries project directly to DTOs (`Select(p => new ProductDto ...)`), ensuring only necessary data is fetched from the database.
- **Async/Await**: Used throughout the entire call stack to ensure non-blocking I/O.
- **Combined Updates**: Cart operations return the updated `CartSummaryDto` immediately, avoiding a second round-trip to fetch the state.

## GitHub Repository Setup
1.  Initialize git: `git init`
2.  Create `.gitignore` (standard VisualStudio template).
3.  Commit code: `git add .` and `git commit -m "Initial commit"`.
4.  Push to GitHub: `git remote add origin <url>` and `git push -u origin main`.
