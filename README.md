<div align="center">

# 🏟️ TurfMate

**A full-stack, multi-role sports turf discovery, scheduling, and slot-booking platform.**

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-Backend-239120?style=for-the-badge&logo=csharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-Stored%20Procs-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Tailwind CSS](https://img.shields.io/badge/Tailwind_CSS-UI-06B6D4?style=for-the-badge&logo=tailwindcss&logoColor=white)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?style=for-the-badge&logo=bootstrap&logoColor=white)

</div>

---

## ✨ Overview

**TurfMate** connects sports enthusiasts with local turf owners through an intuitive booking workflow backed by strict server-side slot validation and role-based portals for **Customers**, **Turf Owners**, and **Administrators**.

---

## 🚀 Key Features

### 🔐 Security & Access Control
- **Cookie & Claims Authentication** via `CookieAuthenticationDefaults` with dedicated login & access-denied handling
- **3-Tier Role Authorization** (`[Authorize(Roles = "Admin" | "Owner" | "Customer")]`)
- **Password Security** using `Microsoft.Extensions.Identity.Core` (`PasswordHasher<Usercls>`)
- **CSRF Protection** across state-changing forms with `[ValidateAntiForgeryToken]`

### ⚽ Role-Based Portals

| Portal | Capabilities |
| :--- | :--- |
| **Customer** (`/Customer`) | • Browse active turfs with sport type, location, hourly rates & primary thumbnails<br>• Inspect full turf details, owner contact info, and photo galleries<br>• Book slots with server-side validation (weekly availability, slot duration alignment, owner-blocked dates & overlap checks)<br>• Automatic server-side total price calculation & booking status tracking<br>• Submit 1–5 star ratings and reviews for eligible bookings |
| **Turf Owner** (`/Owner`) | • Create, view, edit & delete turf listings (`MyTurfs`, `AddTurf`, `EditTurf`, `DeleteTurf`)<br>• Upload multiple turf photos saved to `wwwroot/TurfImages` with primary image support<br>• Define recurring day-of-week operating hours & slot durations<br>• Accept, reject, or mark customer booking requests as completed<br>• Monitor customer ratings and feedback across owned turfs |
| **Admin** (`/Admin`) | • View all registered Turf Owners and Customers<br>• Activate or deactivate user accounts across the platform |

---

## 🛠️ Tech Stack

| Layer | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core MVC (`.NET 9.0`) |
| **Language** | C#, Razor (`.cshtml`), JavaScript, HTML5 |
| **Data Access** | ADO.NET (`System.Data.SqlClient` `4.8.6`) |
| **Database** | Microsoft SQL Server (`core_mvc_turfproject`) + Stored Procedures |
| **Authentication** | Cookie Authentication, Claims Authorization, `Microsoft.Extensions.Identity.Core` (`9.0.0`) |
| **Styling & Client** | Tailwind CSS, Bootstrap 5, jQuery |

---

## 📂 Architecture & Project Structure

```text
core_mvc_project(turfmate)/
├── Controllers/
│   ├── AccountController.cs      # Registration, Login, Logout, Access Denied
│   ├── AdminController.cs        # Owner/Customer oversight & status toggles
│   ├── CustomerController.cs     # Turf browsing, slot validation, bookings & reviews
│   ├── HomeController.cs         # Error & privacy endpoints
│   └── OwnerController.cs        # Turf CRUD, image uploads, availability & approvals
├── Models/
│   ├── Usercls.cs / Userdb.cs    # User entity, auth hashing & stored-proc calls
│   ├── Turfcls.cs / Turfdb.cs    # Turf, booking, availability & review data access
│   ├── TurfDetailscls.cs         # Combined turf, owner & gallery view model
│   ├── Availabilitycls.cs        # Weekly schedule & slot duration configuration
│   ├── BlockedDatecls.cs         # Owner-defined blackout dates
│   ├── Bookingcls.cs             # Reservation & pricing model
│   └── Reviewcls.cs              # 1–5 star rating & review model
├── Views/                        # Dark-themed Razor views per role
├── wwwroot/                      # Static assets & uploaded TurfImages
└── Program.cs                    # Auth middleware & MVC routing setup
```

---

## 🗄️ Stored Procedures Reference

<details>
<summary><strong>View all SQL Server stored procedures used by the data layer</strong></summary>

| Domain | Stored Procedures |
| :--- | :--- |
| **Users & Auth** | `sp_RegisterUser`, `sp_UserLogin`, `sp_ViewOwners`, `sp_ViewCustomers`, `sp_UpdateUserStatus` |
| **Turfs & Gallery** | `sp_AddTurf`, `sp_AddTurfImage`, `sp_ViewOwnerTurfs`, `sp_UpdateTurf`, `sp_ViewTurfById`, `sp_DeleteTurf`, `sp_ViewAllTurfs`, `sp_ViewTurfDetails`, `sp_ViewTurfImages` |
| **Availability & Blocking** | `sp_AddAvailability`, `sp_ViewAvailability`, `sp_ViewBlockedDates` |
| **Bookings** | `sp_CheckBookingOverlap`, `sp_AddBooking`, `sp_ViewCustomerBookings`, `sp_ViewOwnerBookings`, `sp_UpdateBookingStatus` |
| **Reviews** | `sp_AddReview`, `sp_ViewTurfReviews`, `sp_ViewBookingsForReview`, `sp_ViewOwnerReviews` |

</details>

---

## ⚙️ Getting Started

### Prerequisites
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- Microsoft SQL Server / SQL Server Express

### Installation & Run

1. **Clone the repository**
   ```bash
   git clone <your-repo-url>
   cd core_mvc_project(turfmate)
   ```

2. **Configure SQL Server**
   - Create the `core_mvc_turfproject` database along with its tables and stored procedures.
   - Update the connection string in `Models/Userdb.cs` and `Models/Turfdb.cs` to point to your SQL Server instance.

3. **Run the application**
   ```bash
   dotnet restore
   dotnet run --project "core_mvc_project(turfmate)/core_mvc_project(turfmate).csproj"
   ```

