# 🍕 ContosPizza — ASP.NET Core Web API

A RESTful Web API and interactive web UI for managing pizza records, built with **ASP.NET Core (.NET 10.0)**, **Entity Framework Core**, and **SQL Server LocalDB**. All changes persist in a SQL Server database across application restarts.

## 📌 Project Overview

ContosPizza demonstrates how to build a full-stack Web API using ASP.NET Core and Entity Framework Core. Pizza records are stored in **SQL Server LocalDB** (`ContosPizzaDb`) and can be managed either through the REST API or the built-in HTML/CSS/JavaScript UI.

## 🚀 Features

- RESTful API endpoints for pizza management (`GET`, `POST`, `PUT`, `DELETE`).
- Persistent **SQL Server LocalDB** storage using **Entity Framework Core** and migrations.
- Interactive web UI (`wwwroot/index.html`) to view, add, toggle gluten-free status, and delete pizzas.
- OpenAPI endpoint documentation in development.

## 🛠️ Technologies Used

| Technology | Purpose |
|---|---|
| C# / .NET 10.0 | Programming language & runtime |
| ASP.NET Core Web API | Web API framework |
| Entity Framework Core 10 | ORM & database migrations |
| SQL Server LocalDB | Relational database |
| HTML / CSS / JavaScript | Interactive frontend UI |
| Visual Studio | Development environment |
| Git and GitHub | Version control and hosting |

## 📂 Project Structure

```text
ContosPizza/
├── Controllers/
│   └── PizzaController.cs
├── Data/
│   └── PizzaDbContext.cs
├── Migrations/
├── Models/
│   └── Pizza.cs
├── Properties/
│   └── launchSettings.json
├── Services/
│   └── PizzaService.cs
├── wwwroot/
│   └── index.html
├── .gitignore
├── appsettings.json
├── ContosPizza.csproj
├── ContosPizza.http
├── Program.cs
└── README.md
```

## ⚙️ Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio](https://visualstudio.microsoft.com/) (with SQL Server LocalDB) or Visual Studio Code

## 📥 Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/vidhi1412/ContosPizaa.git
cd ContosPizaa
```

### 2. Apply the database migration

In Visual Studio **Package Manager Console** (or CLI with `dotnet ef database update`):

```powershell
Update-Database
```

### 3. Restore dependencies and run the application

```bash
dotnet restore
dotnet run
```

Open your browser to:
- **Interactive UI:** `http://localhost:5284/`
- **JSON API:** `http://localhost:5284/pizza`

## 🔗 API Endpoints

The base route is `/pizza`.

| Method | Endpoint | Description | Expected success status |
|---|---|---|---|
| GET | `/pizza` | Retrieve all pizzas | `200 OK` |
| GET | `/pizza/{id}` | Retrieve a pizza by ID | `200 OK` |
| POST | `/pizza` | Create a pizza | `201 Created` |
| PUT | `/pizza/{id}` | Update an existing pizza | `204 No Content` |
| DELETE | `/pizza/{id}` | Delete a pizza | `204 No Content` |

The API also returns `400 Bad Request` for invalid input or an ID mismatch, and `404 Not Found` when a pizza does not exist.

## 🧪 Testing the API

You can test the endpoints using the built-in UI at `http://localhost:5284/`, `ContosPizza.http` in Visual Studio, or PowerShell:

### 1. Get all pizzas

```powershell
Invoke-RestMethod http://localhost:5284/pizza | Format-Table
```

### 2. Create a pizza

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5284/pizza -ContentType "application/json" -Body '{"name":"Classic Italian","isGlutenFree":false}'
```

### 3. Update a pizza

Replace `1` with the ID of the pizza you want to update:

```powershell
Invoke-RestMethod -Method Put -Uri http://localhost:5284/pizza/1 -ContentType "application/json" -Body '{"id":1,"name":"Margherita","isGlutenFree":true}'
```

### 4. Delete a pizza

```powershell
Invoke-RestMethod -Method Delete -Uri http://localhost:5284/pizza/1
```

## 🍕 Pizza Data

The `Pizza` model represents a pizza with an integer `Id`, an optional `Name`, and an `IsGlutenFree` flag. `PizzaDbContext` maps `Pizza` to the `Pizzas` table in SQL Server LocalDB (`ContosPizzaDb`).

## 🎯 Learning Outcomes

Through this project, I practised:

- Creating RESTful APIs using ASP.NET Core.
- Implementing CRUD operations with Entity Framework Core and SQL Server.
- Managing database schemas with EF Core Migrations.
- Configuring Dependency Injection (`AddDbContext`).
- Building a lightweight HTML/CSS/JavaScript UI connected to a .NET backend.
- Using Git and GitHub for version control.

## 👩‍💻 Author

**Vidhi Srivastava**

- GitHub: [vidhi1412](https://github.com/vidhi1412)

## 📄 License

This project was developed for learning and training purposes.
