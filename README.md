
# Inventory Management System

This is a console-based Inventory Management System built using C# and SQLite.
The project focuses on managing products, tracking stock movement, and maintaining accurate inventory records with proper validation.

It was developed as a learning project to demonstrate core C# concepts, database operations, and basic software design practices.

---

## Project Overview

The system allows users to manage products and inventory in a structured way.
It prevents common issues such as negative stock, missing transaction history, and manual calculation errors.

All data is stored persistently using an SQLite database, which is created automatically when the application runs for the first time.

---

## Features

* Add, view, update, and delete products
* Stock in and stock out operations
* Validation to prevent stock from going negative
* Transaction history for all inventory movements
* Low stock report based on a user-defined threshold
* Inventory value calculation
* SQLite database for persistent storage
* Input validation and error handling

---

## Technologies Used

* C#
* .NET 6
* SQLite
* ADO.NET (Microsoft.Data.Sqlite)

---

## How to Run the Project

### Prerequisites

* .NET 6 SDK or later

### Steps

```bash
git clone https://github.com/yourusername/inventory-management-system.git
cd inventory-management-system
dotnet restore
dotnet run
```

The SQLite database will be created automatically on the first run.

---

## Application Flow

1. Add products with initial quantity and price
2. Increase stock when inventory is received
3. Reduce stock when items are sold (with validation)
4. View transaction history and reports
5. Monitor low stock items and total inventory value

---

## Why This Project

This project demonstrates:

* Object-oriented programming in C#
* CRUD operations with a relational database
* Input validation and defensive programming
* Basic separation of concerns between UI, logic, and data
* Real-world inventory handling scenarios

---

## Possible Enhancements

* User authentication and role-based access
* Export reports to Excel or PDF
* Web-based interface using ASP.NET Core
* REST API for external integrations
* Unit testing and logging

---

## Author

Rushi katti
GitHub: rushikatti
LinkedIn: https://www.linkedin.com/in/rushi-katti-73243432b/
