# Contoso Pizza Web API

An ASP.NET Core Web API (`.NET 10.0`) with **Entity Framework Core**, **SQL Server LocalDB**, and a lightweight **HTML/CSS/JavaScript** UI for managing pizzas.

## Features

- **RESTful API** (`Controllers/PizzaController.cs`) with full CRUD operations:
  - `GET /pizza` — Get all pizzas
  - `GET /pizza/{id}` — Get a pizza by ID
  - `POST /pizza` — Add a new pizza
  - `PUT /pizza/{id}` — Update an existing pizza
  - `DELETE /pizza/{id}` — Delete a pizza
- **SQL Server Persistence** via **Entity Framework Core** (`Data/PizzaDbContext.cs`)
- **Interactive Web UI** (`wwwroot/index.html`) served at the root URL (`/`)

## Tech Stack

- **.NET 10.0** / **ASP.NET Core Web API** (C#)
- **Entity Framework Core 10** (`Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Tools`)
- **SQL Server LocalDB** (Windows Authentication)
- **HTML / CSS / JavaScript** (`fetch` API)

## Getting Started

1. **Clone the repository:**
   ```powershell
   git clone https://github.com/vidhi1412/ContosPizaa.git
   cd ContosPizaa
   ```

2. **Apply the database migration:**
   In Visual Studio **Package Manager Console** (or CLI with `dotnet ef database update`):
   ```powershell
   Update-Database
   ```

3. **Run the application:**
   ```powershell
   dotnet run
   ```

4. **Open in browser:**
   - **UI:** `http://localhost:5284/`
   - **API:** `http://localhost:5284/pizza`
