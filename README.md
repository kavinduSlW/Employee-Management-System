# Employee Management System

A simple **Windows Forms Application** built with **C# (.NET Framework)** and **SQL Server** to manage employees.  
This project was developed as part of an internship assignment to demonstrate CRUD operations, reporting, and OOP principles.

---

## 🚀 Features
- Add, Edit, Delete employees
- Search and filter employees
- Sort employee list
- Export employee list to CSV
- Reporting: Total salary per department
- Repository pattern for data access (abstraction)

---

## 🛠️ How to Build and Run the Application

1. **Clone the repository**
   ```bash
   git clone https://github.com/kavinduSlW/Employee-Management-System.git
   cd Employee-Management-System
2. Open in Visual Studio

   - Open EmployeeManagementSystem.sln in Visual Studio (2019/2022).

3. Restore NuGet Packages

   - Visual Studio usually restores packages automatically when you build.

4. Build and Run

   - In Visual Studio, go to **Build → Build Solution** (or press `Ctrl+Shift+B`).
   - Then press `F5` or click **Start** to launch the application.

## 🗄️ Database Setup

1. Open **SQL Server Management Studio (SSMS)**.

2. Create a new database, e.g. `EmployeeDB`.

3. Run the following script:
   ```sql
   CREATE TABLE Employee (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL,
    Department NVARCHAR(50),
    JoiningDate DATE NOT NULL,
    Salary DECIMAL(18,2) NOT NULL
   );

   CREATE TABLE Department (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL
   );
4. Update connection string in `App.config`
   - In **Solution Explorer** (right side of Visual Studio), expand your project.  
   - You will see a file named **App.config** under the project.  
   - Open it and replace the connection string with your own:
   
   ```xml
   <connectionStrings>
     <add name="EmployeeDB"
       connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=EmployeeDB;Integrated Security=True"
       providerName="System.Data.SqlClient"/>
   </connectionStrings>
Replace `YOUR_SERVER_NAME` with your SQL Server instance (for example: `DESKTOP-1234\SQLEXPRESS`).

## 💡 OOP Concepts Applied

- **Encapsulation**
   - Employee properties (Id, Name, Email, etc.) are private fields with public getters/setters.

- **Inheritance**

   - `Employee` is the base class.

   - `FullTimeEmployee` and `PartTimeEmployee` inherit from Employee and override salary calculation.

- **Polymorphism**
   - `CalculateSalary()` is overridden in subclasses to compute pay differently.

- **Abstraction**

   - `IEmployeeRepository` defines CRUD operations.

   - `EmployeeRepository` implements the interface using ADO.NET.

   - The UI layer does not directly talk to the database.

## ✅ Assumptions Made

- Salary is stored directly in the Employee table.

- Each employee belongs to one department.

- Authentication/Login was not part of the requirements, so it is not implemented.

- CSV export and reporting are done using in-memory DataTable.

- Database connection uses Windows Authentication (can be switched to SQL Authentication if needed).
