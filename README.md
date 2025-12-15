# Employee Management System

A Windows desktop application for managing a company's employees and payroll, built with **C# WinForms** on **.NET Framework 4.7.2** and backed by **Microsoft SQL Server**. Built as the final project for the Visual Programming course at Karabük University.

<!-- Add a screenshot: put an image in a docs/ folder and uncomment the line below -->
<!-- ![Dashboard](docs/dashboard.png) -->

## Features

- **Authentication**: user registration and login (parameterized SQL queries), with a show/hide password toggle
- **Dashboard**: live counts of total, active and inactive employees
- **Employee management**: add, update and remove employees, including a profile photo; removals are soft deletes (`delete_date`), so records are never lost
- **Salary management**: view active employees and update their salaries

## Tech stack

| Layer | Technology |
|---|---|
| UI | Windows Forms (C#) |
| Runtime | .NET Framework 4.7.2 |
| Database | Microsoft SQL Server (`System.Data.SqlClient`) |

## Getting started

### Prerequisites

- Windows with Visual Studio 2019 or later (".NET desktop development" workload)
- SQL Server (Express or Developer edition) and SQL Server Management Studio

### Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/IhebMessaadia/EmployeeManagementSystem.git
   ```
2. Restore the database: in SSMS, right-click **Databases → Restore Database…** and pick `EmployeeDB.bak`. Name it `EmployeeDB`.
3. Update the connection string in `src/EmployeeManagementSystem/App.config` (and in the forms that create a `SqlConnection`) to match your SQL Server instance. The default is:
   ```
   Server=localhost\MSSQLSERVER01;Database=EmployeeDB;Trusted_Connection=True;TrustServerCertificate=True
   ```
4. Open `src/EmployeeManagementSystem.sln` in Visual Studio and press **F5**.

## Project structure

```
src/
├── EmployeeManagementSystem.sln
└── EmployeeManagementSystem/
    ├── Form1.cs            # Login screen
    ├── RegisterForm.cs     # Sign-up screen
    ├── MainForm.cs         # Main window and navigation
    ├── Dashboard.cs        # Employee statistics
    ├── AddEmployee.cs      # Employee CRUD
    ├── EmployeeData.cs     # Employee data access
    ├── Salary.cs           # Salary screen
    ├── SalaryData.cs       # Salary data access
    └── Resources/          # Icons and images
```

## Author

**Iheb Messaadia**: [GitHub](https://github.com/IhebMessaadia)
