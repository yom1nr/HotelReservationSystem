# 🏨 Logic Grand Hotel — Hotel Reservation System

A Windows Forms desktop application for managing hotel operations including guest registration, room management, reservations, payments, services, and staff administration.

---

## 📋 Table of Contents

- [Features](#-features)
- [Screenshots](#-screenshots)
- [Tech Stack](#-tech-stack)
- [Database Schema](#-database-schema)
- [Prerequisites](#-prerequisites)
- [Installation & Setup](#-installation--setup)
- [Default Login Credentials](#-default-login-credentials)
- [Project Structure](#-project-structure)
- [License](#-license)

---

## ✨ Features

### 🔐 Authentication & Authorization
- Staff login with StaffID and password
- **Role-based access control** — Admin, Receptionist, Housekeeping
- Admin-only access to Staff management module

### 📊 Dashboard
- Real-time statistics overview with 8 metric cards:
  - Available / Occupied / Maintenance rooms
  - Today's check-ins & pending reservations
  - Total registered guests
  - Active staff count
  - Monthly revenue summary
- Welcome banner with current date display

### 👥 Guest Management (CRUD)
- Register, update, and delete guest records
- Search & filter guests in real time
- PDPA consent tracking

### 🛏️ Room Management (CRUD)
- Manage rooms with status tracking (Available / Occupied / Maintenance)
- Link rooms to room types

### 🏷️ Room Type Management (CRUD)
- Define room categories (Standard, Deluxe, Suite, etc.)
- Set price per night and capacity

### 📅 Reservation Management (CRUD)
- Create reservations linking guest → room → staff
- Status workflow: **Pending → Confirmed → Checked-In → Checked-Out / Cancelled**
- Filter by reservation status

### 💳 Payment Management (CRUD)
- Record payments tied to reservations
- Multiple payment methods (Credit Card, Cash, Transfer, etc.)
- Payment status tracking (Paid / Waiting / Refund)

### 🛎️ Service Management (CRUD)
- Manage hotel services (Breakfast buffet, Laundry, Airport shuttle, etc.)
- Toggle active/inactive status
- Set pricing per service

### 👨‍💼 Staff Management (CRUD) — Admin Only
- Manage employee records and assign roles
- Activate/deactivate staff accounts

### 🔎 Universal Search
- Every module includes a search bar for instant filtering across all columns

---

## 📸 Screenshots

| Dashboard | Guests | Rooms |
|:---------:|:------:|:-----:|
| ![Dashboard](dashboard.png) | ![Guests](guests.png) | ![Room](room.png) |

| Reservations | Payments | Services |
|:------------:|:--------:|:--------:|
| ![Reservations](reservationall.png) | ![Payments](payment.png) | ![Services](services.png) |

| Room Types | Staff |
|:----------:|:-----:|
| ![Room Types](roomtype.png) | ![Staff](staff.png) |

---

## 🛠️ Tech Stack

| Component | Technology |
|-----------|-----------|
| **Language** | C# (.NET 10) |
| **UI Framework** | Windows Forms (WinForms) |
| **Database** | MySQL / MariaDB |
| **DB Connector** | MySql.Data (v9.6.0) |
| **IDE** | Visual Studio 2022+ |

---

## 🗄️ Database Schema

The system uses a **MySQL** database named `hotel_management` with the following tables:

```
┌──────────────┐     ┌──────────────┐     ┌──────────────┐
│    guest     │     │  reservation │     │    room      │
├──────────────┤     ├──────────────┤     ├──────────────┤
│ GuestID (PK) │◄────│ GuestID (FK) │     │ RoomID  (PK) │
│ FirstName    │     │ ResID   (PK) │────►│ Status       │
│ LastName     │     │ CheckInDate  │     │ TypeID  (FK) │──┐
│ Phone        │     │ CheckOutDate │     └──────────────┘  │
│ Email        │     │ ResStatus    │                       │
│ Consent      │     │ StaffID (FK) │──┐  ┌──────────────┐  │
└──────────────┘     │ RoomID  (FK) │  │  │  roomtype    │  │
                     └──────┬───────┘  │  ├──────────────┤  │
                            │          │  │ TypeID  (PK) │◄─┘
                     ┌──────┴───────┐  │  │ TypeName     │
                     │   payment    │  │  │ PricePerNight│
                     ├──────────────┤  │  │ Capacity     │
                     │ PaymentID(PK)│  │  └──────────────┘
                     │ Amount       │  │
                     │ Method       │  │  ┌──────────────┐
                     │ Status       │  └─►│    staff     │
                     │ ResID  (FK)  │     ├──────────────┤
                     └──────────────┘     │ StaffID (PK) │
                                          │ FirstName    │
┌──────────────────────┐                  │ LastName     │
│ reservation_has_     │                  │ PasswordHash │
│      service         │                  │ IsActive     │
├──────────────────────┤                  │ RoleID (FK)  │──┐
│ ResID     (PK, FK)   │                  └──────────────┘  │
│ ServiceID (PK, FK)   │──┐                                 │
│ OrderTime            │  │  ┌──────────────┐  ┌────────────┴─┐
└──────────────────────┘  │  │   service    │  │    role       │
                          │  ├──────────────┤  ├──────────────┤
                          └─►│ ServiceID(PK)│  │ RoleID  (PK) │
                             │ ServiceName  │  │ RoleName     │
                             │ Price        │  │ Description  │
                             │ IsActive     │  └──────────────┘
                             └──────────────┘
```

---

## 📌 Prerequisites

- **Windows 10/11**
- **.NET 10 SDK** — [Download](https://dotnet.microsoft.com/download)
- **MySQL 8.x** or **MariaDB 10.x** — running on `localhost:3307`
- **Visual Studio 2022** (or later) with **.NET desktop development** workload

---

## 🚀 Installation & Setup

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/HotelReservationSystem.git
cd HotelReservationSystem
```

### 2. Set up the database

Import the SQL dump into your MySQL server:

```bash
mysql -u root -p < database.sql
```

> **Note:** The script creates the `hotel_management` database with sample data.

### 3. Configure the connection string

Edit `HotelApp/HotelApp/DBConfig.cs` to match your MySQL server settings:

```csharp
public static string ConnectionString =>
    "server=localhost;port=3307;user=YOUR_USER;password=YOUR_PASSWORD;database=hotel_management;";
```

### 4. Build & Run

```bash
cd HotelApp
dotnet restore
dotnet run --project HotelApp
```

Or open `HotelApp/HotelApp.sln` in **Visual Studio** and press **F5**.

---

## 🔑 Default Login Credentials

| StaffID | Password | Role |
|---------|----------|------|
| `ST01` | `hashed_pw_123` | Admin |
| `ST02` | `hashed_pw_456` | Receptionist |

> ⚠️ **Note:** Passwords are stored as plain text in the sample data. In production, use a proper hashing algorithm (BCrypt, Argon2, etc.).

---

## 📁 Project Structure

```
HotelReservationSystem/
├── database.sql                  # MySQL database dump with schema + sample data
├── README.md                     # This file
│
└── HotelApp/
    └── HotelApp/
        ├── HotelApp.csproj       # Project config (.NET 10 WinForms)
        ├── Program.cs            # Entry point — Login → Dashboard
        ├── DBConfig.cs           # Centralized DB connection string
        │
        ├── FormLogin.cs          # 🔐 Login form with authentication
        ├── MainDashboard.cs      # 📊 Dashboard + sidebar navigation
        ├── MainDashboard.Designer.cs
        │
        ├── BaseHotelForm.cs      # 🧩 Base class for all CRUD modules
        ├── FormGuest.cs          # 👥 Guest management
        ├── FormAddGuest.cs       # ➕ Add/Edit guest dialog
        ├── FormRoom.cs           # 🛏️ Room management
        ├── FormRoomType.cs       # 🏷️ Room type management
        ├── FormReservation.cs    # 📅 Reservation management
        ├── FormPayment.cs        # 💳 Payment management
        ├── FormService.cs        # 🛎️ Service management
        └── FormStaff.cs          # 👨‍💼 Staff management (Admin only)
```

---

## 📄 License

This project is developed for educational purposes as part of a university coursework project.

---

> **Logic Grand Hotel** — Hotel Management System  
> Built with ❤️ using C# Windows Forms + MySQL
