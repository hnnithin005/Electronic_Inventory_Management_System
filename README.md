# ⚡ Electronic Inventory Management System

A desktop inventory and sales management application built with **C# Windows Forms (.NET Framework 4.8)** and **Microsoft SQL Server Express**. It provides a centralized dashboard to manage electronic products, customers, orders, stock inventory, staff users, printable receipts, and customer feedback.

---

## ✨ Features

- **Splash Screen (`Progress`):** Animated loading screen on startup.
- **Authentication (`Form1` & `Signup`):** User login and account registration with show/hide password toggle and confirmation validation.
- **Main Dashboard (`Form2`):** Central navigation hub with sidebar buttons and a top menu bar.
- **Product Management (`Products`):** Add, update, delete, and view products (`ProductID`, `ProductName`, `Price`).
- **Customer Management (`Customer`):** Full CRUD operations for customer records (`CustomerID`, `CustomerName`, `Age`, `Address`).
- **Order Management (`Order`):** Track and manage customer orders (`OrderID`, `CustomerID`, `Quantity`, `Price`).
- **Inventory Tracking (`Inventory`):** Record and update stock entries with dates, plus live summary counters for total products, orders, and combined quantity.
- **User / Staff Management (`User`):** Manage staff records (`UserID`, `Name`, `Phone`, `Age`, `Position`).
- **Receipt & Print System (`Print`):** Format inventory/order details into a printable summary with built-in **Print Preview**.
- **User Feedback (`Feedback`):** Collect customer satisfaction ratings (`Very Satisfied` to `Very Unsatisfied`) and comments.

---

## 📂 Project Structure

```text
elecproject/
├── elecproject.sln             # Visual Studio solution file
└── elecproject/
    ├── elecproject.csproj      # Project configuration (.NET Framework 4.8)
    ├── Program.cs              # Application entry point (launches Progress form)
    ├── Progress.cs             # Startup splash screen
    ├── Form1.cs                # Login form
    ├── Signup.cs               # User registration form
    ├── Form2.cs                # Main dashboard
    ├── Products.cs             # Product CRUD module
    ├── Customer.cs             # Customer CRUD module
    ├── Order.cs                # Order CRUD module
    ├── Inventory.cs            # Inventory CRUD & summary module
    ├── User.cs                 # Staff/User CRUD module
    ├── Print.cs                # Receipt generator & print preview
    ├── Feedback.cs             # Customer feedback module
    └── app.config              # Runtime configuration
```

---

## ⚙️ Tech Stack

| Component | Technology |
|---|---|
| **Language** | C# |
| **UI Framework** | Windows Forms (WinForms) |
| **Runtime** | .NET Framework 4.8 |
| **Database** | Microsoft SQL Server Express (`SQLEXPRESS`, `inventorydb.mdf`) |
| **Data Access** | ADO.NET (`System.Data.SqlClient`) |

---

## 🗄️ Database Schema

Create a SQL Server database named `inventorydb.mdf` with the following tables:

| Table | Columns |
|---|---|
| `Logintab` | `Username`, `Password` |
| `protab` | `ProductID`, `ProductName`, `Price` |
| `custab` | `CustomerID`, `CustomerName`, `Age`, `Address` |
| `ordertab` | `OrderID`, `CustomerID`, `Quantity`, `Price` |
| `invtab` | `ProductID`, `ProductName`, `CustomerName`, `Price`, `Quantity`, `Date` |
| `usertab` | `UserID`, `Name`, `Phone`, `Age`, `Position` |
| `Feedtab` | `Name`, `PhoneNumber`, `Emailid`, `Satisfactionlevel`, `Comment` |

---

## 🚀 Getting Started

### Prerequisites
- **Windows OS**
- **Visual Studio** (with the *.NET desktop development* workload)
- **.NET Framework 4.8**
- **SQL Server Express (`.\SQLEXPRESS`)**

### Setup Steps
1. **Clone the repository:**
   ```bash
   git clone <your-repo-url>
   cd <your-repo-folder>
   ```
2. **Configure the Database Connection:**
   Update the SQL Server connection string in the `.cs` files (`Form1.cs`, `Signup.cs`, `Products.cs`, `Customer.cs`, `Order.cs`, `Inventory.cs`, `User.cs`, `Feedback.cs`) to point to the local path of your `inventorydb.mdf` file:
   ```csharp
   @"Data Source=.\SQLEXPRESS;AttachDbFilename=C:\path\to\your\inventorydb.mdf;Integrated Security=True;Connect Timeout=30;User Instance=True"
   ```
3. **Build & Run:**
   Open `elecproject.sln` in Visual Studio and press **F5** (or click **Start**).

---

## 👥 Authors

- **Harnesh Rao**
- **Nithin HN**
- **Punith Raj Naik**
