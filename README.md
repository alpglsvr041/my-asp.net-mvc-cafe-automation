# Cafe Management System (ASP.NET MVC)

This project is a full-featured **Cafe Automation System** developed with **ASP.NET MVC**. It supports **User** and **Admin** roles, enabling menu browsing, order creation, table management, and full administrative control.

## 🚀 Features

### 👤 User Features

* Login system
* Browse menu items
* Add products to cart
* Create orders
* View table status
* Simple and responsive UI

### 🛠 Admin Features

* Product management (add, update, delete)
* Category management
* Table management (empty, full, reserved)
* Order tracking and status updates
* User management
* Dashboard with summary statistics

## 🧱 Tech Stack

* **ASP.NET MVC 5**
* **Entity Framework** (Code First / DB First depending on structure)
* **MSSQL Database**
* **Bootstrap 5**
* **Role-based Authorization**
* **Session & Cookie login system**

## 🔧 Architecture Overview

* Users log in using the authentication system.
* Customers browse the menu and create orders.
* Orders are stored in the database using Entity Framework.
* Admin can manage all resources via a dedicated control panel.
* Authorization restricts access based on user roles.

## 📦 Setup

### 1. Clone the repository

```bash
git clone <repo-link>
```

### 2. Configure the database

* Open `Web.config` or `appsettings.json` (if using Core)
* Set your SQL Server connection string

### 3. Run the database migrations (if applicable)

```bash
Update-Database
```

### 4. Run the project

* Open solution in Visual Studio
* Press **F5** or run via IIS Express

## 🔐 Security

* Role-based authentication
* Admin and User areas separated
* Passwords stored securely using hashing

## 🖼 Screenshots

(Add UI screenshots here)

## 📄 License

This project is created for educational and automation purposes.

---

If you want to add screenshots, diagrams, database model, or extra features, I can update the README instantly!
