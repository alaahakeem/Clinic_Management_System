# 🏥 MediCare — Clinic Management System (نظام إدارة العيادات الطبية)

[![.NET 8.0](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-blue?logo=dotnet&logoColor=white)](https://learn.microsoft.com/en-us/aspnet/core/)
[![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-8.0-68217A?logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/ef/core/)
[![Microsoft SQL Server](https://img.shields.io/badge/Database-SQL%20Server-CC292B?logo=microsoft-sql-server&logoColor=white)](https://www.microsoft.com/sql-server)
[![Bootstrap 5](https://img.shields.io/badge/UI-Bootstrap%205-7952B3?logo=bootstrap&logoColor=white)](https://getbootstrap.com/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

> A modern, full-featured web-based **Clinic & Healthcare Management System** built with **ASP.NET Core 8.0 MVC**, **Entity Framework Core**, and **ASP.NET Core Identity**.  
> The system streamlines doctor scheduling, patient appointment bookings, departmental browsing, and administrative workflows in a secure, role-based environment.

---

## 📋 Table of Contents

- [Key Features](#-key-features)
- [System Roles & Capabilities](#-system-roles--capabilities)
- [Medical Specialties](#-medical-specialties)
- [Architecture & Tech Stack](#-architecture--tech-stack)
- [Database Schema & Entity Model](#-database-schema--entity-model)
- [Project Structure](#-project-structure)
- [Getting Started & Installation](#-getting-started--installation)
- [Default Seed Accounts & Credentials](#-default-seed-accounts--credentials)
- [Security & Validation](#-security--validation)
- [Screenshots & UI Showcase](#-screenshots--ui-showcase)
- [Contributing & License](#-contributing--license)

---

## ✨ Key Features

- 🔐 **Role-Based Authentication & Authorization**: Distinct portals and permissions for **Admin**, **Doctor**, and **Patient** using ASP.NET Core Identity.
- 📅 **Interactive Appointment Booking**: Patients can select medical departments, find available doctors, and choose consultation time slots with instant confirmation feedback.
- 🩺 **Doctor Schedule & Practice Management**: Dedicated doctor portal to review scheduled appointments, view patient contact details, and update booking statuses (`Pending`, `Confirmed`, `Cancelled`).
- 📊 **Executive Admin Dashboard**: Comprehensive management console displaying live operational metrics (doctor counts, total reservations, patient engagement) and quick data control actions.
- 🎨 **Modern Responsive UI**: Built with custom CSS themes, responsive mobile drawer navigation, Glassmorphism accents, and animated state interactions.
- ⚡ **Automated Database Seeding**: Pre-configured database initializer creating standard roles, default administrator credentials, and 120+ doctors across 6 medical specialties on initial launch.

---

## 👥 System Roles & Capabilities

### 1. 🧑‍💼 System Administrator (`Admin`)
* **Live Analytics & KPIs**: Tracks active doctors, registered patients, completed/pending bookings, and specialty distributions.
* **Doctor Roster Management**: Full CRUD capabilities — add new specialists, update clinic addresses, modify phone numbers, and configure availability schedules.
* **Bookings Overview**: Complete audit trail of all patient reservations across all clinics.
* **Maintenance & System Controls**: One-click actions to purge historical bookings, clean inactive accounts, or reset doctor datasets.

### 2. 👨‍⚕️ Doctor / Specialist (`Doctor`)
* **Personalized Dashboard (`/DoctorDashboard`)**: Immediate overview of daily schedule and incoming consultation requests.
* **Booking Workflow**:
  - Review patient name, phone number, and requested appointment date/time.
  - One-click **Confirm** (`Confirmed`) or **Decline/Cancel** (`Cancelled`).
* **Profile & Clinic Presence**: Showcase specialty, address, and office working hours.

### 3. 🧑‍🤝‍🧑 Patient / Public User (`Patient`)
* **Frictionless Authentication**: Fast registration and phone-number based sign-in.
* **Department Discovery**: Browse medical specialties with detailed descriptions and sub-disciplinary tags.
* **Find a Specialist**: View doctor directories filtered by department with clinic addresses and available working days/hours.
* **Self-Service Bookings**: Book consultation appointments and track approval status in real-time under **"My Bookings"**.
* **Direct Communication**: Reach out to clinic administration via the integrated Contact & Support page.

---

## 🏥 Medical Specialties

The clinic provides dedicated departments with pre-configured specialist availability:

| Specialty | Sub-Disciplines / Focus Areas |
| :--- | :--- |
| **Internal Medicine** | Cardiology, Gastroenterology, Endocrinology |
| **General & Laparoscopic Surgery** | General Surgery, Minimally Invasive Laparoscopic, Vascular Surgery |
| **Cosmetic & Dermatology** | Aesthetic Medicine, Skin Treatments, Reconstructive Care |
| **Neurology** | Central & Peripheral Nervous System, Neurological Diagnostics |
| **Psychiatry** | Mental Health, Psychotherapy, Behavioral Health Support |
| **Ophthalmology** | Vision Diagnostics, Refractive & Cataract Surgeries, Eye Care |

---

## 🛠️ Architecture & Tech Stack

```
MediCareMVC (Presentation Layer)
  ├── Controllers (MVC Controllers with Role-Based Authorize Filters)
  ├── Models (Domain Entities: ApplicationUser, Doctor, Booking)
  ├── ViewModels (Data Transfer & Form Validation Objects)
  ├── Views (Razor Pages with Layout Hierarchies)
  ├── Data (ApplicationDbContext & Fluent API Mappings)
  └── wwwroot (Custom CSS styles, responsive JS scripts, Vendor Libraries)
```

| Component | Technology | Description |
| :--- | :--- | :--- |
| **Runtime / SDK** | **.NET 8.0 (C# 12)** | High-performance, cross-platform enterprise runtime |
| **Framework** | **ASP.NET Core MVC** | Model-View-Controller pattern with built-in DI & Middleware |
| **ORM** | **Entity Framework Core 8** | Code-First database modeling with migrations |
| **Database** | **Microsoft SQL Server** | Enterprise relational database storage |
| **Security & Identity** | **ASP.NET Core Identity** | Secure password hashing, cookie authentication & RBAC |
| **Frontend Styling** | **Bootstrap 5 + Custom CSS** | Bespoke dark/light glassmorphic UI system |
| **Icons & Typography** | **FontAwesome 6 + Google Fonts** | Professional healthcare typography (`DM Sans`, `Cormorant Garamond`) |
| **Client Scripting** | **JavaScript & jQuery** | Unobtrusive form validation, mobile navigation, toast alerts |

---

## 🗄️ Database Schema & Entity Model

```mermaid
erDiagram
    APPLICATION_USER ||--o{ BOOKING : "places"
    APPLICATION_USER ||--o| DOCTOR : "linked to"
    DOCTOR ||--o{ BOOKING : "has scheduled"

    APPLICATION_USER {
        string Id PK
        string FullName
        string UserName
        string Email
        string PhoneNumber
        string PasswordHash
    }

    DOCTOR {
        int Id PK
        string Name
        string Specialty
        string Phone
        string Address
        string AvailableTimes
        string ApplicationUserId FK
    }

    BOOKING {
        int Id PK
        string PatientId FK
        int DoctorId FK
        string Day
        string Time
        enum Status "Pending | Confirmed | Cancelled"
        datetime BookedAt
    }
```

### Entity Highlights:
- **`ApplicationUser`**: Extends `IdentityUser` with additional profile properties like `FullName`. The user's phone number acts as the primary login identifier.
- **`Doctor`**: Encapsulates clinical profile attributes, working schedule string, specialty metadata, and an optional 1-to-1 link to an `ApplicationUser` account for doctor dashboard access.
- **`Booking`**: Junction record managing the life-cycle of a patient's consultation with a doctor, tracking requested day/time and state transitions (`Pending` ➔ `Confirmed` / `Cancelled`).

---

## 📂 Project Structure

```
MediCareMVC/
│
├── Controllers/                   # Application Request Handlers
│   ├── AccountController.cs       # Authentication, Login, Register, Logout
│   ├── AdminController.cs         # Admin dashboard, Doctor CRUD, Booking management
│   ├── BookingController.cs       # Patient appointment booking & cancellation
│   ├── DoctorController.cs        # Public doctor listing & specialty filters
│   ├── DoctorDashboardController.cs # Doctor portal & appointment status workflows
│   └── HomeController.cs          # Landing page, Specialties, Contact
│
├── Data/                          # Persistence Layer
│   ├── ApplicationDbContext.cs    # EF Core DbContext with relationship configurations
│   └── Migrations/                # EF Core database migration snapshots
│
├── Models/                        # Domain Entities
│   ├── ApplicationUser.cs         # Identity user extension
│   ├── Booking.cs                 # Appointment entity & BookingStatus enum
│   └── Doctor.cs                  # Doctor profile entity
│
├── ViewModels/                    # Form Binding & Presentation Models
│   ├── LoginViewModel.cs          # Login credentials validation
│   └── RegisterViewModel.cs       # Patient account registration validation
│
├── Views/                         # Razor UI Templates
│   ├── Account/                   # Login, Register, AccessDenied
│   ├── Admin/                     # Dashboard overview, Doctor management, Settings
│   ├── Booking/                   # Patient bookings management
│   ├── Doctor/                    # Doctor cards by specialty
│   ├── DoctorDashboard/           # Doctor schedule & requests
│   ├── Home/                      # Landing page, Specialties catalog, Contact
│   └── Shared/                    # Master layouts (_Layout, _AdminLayout, _AuthLayout)
│
├── wwwroot/                       # Static Assets
│   ├── css/                       # Custom modular styles & admin themes
│   ├── js/                        # Interactive scripts & validation logic
│   └── lib/                       # Bootstrap, jQuery, and FontAwesome
│
├── appsettings.json               # Environment configuration & Connection Strings
├── Program.cs                     # DI container, pipeline, seed logic, and entry point
└── MediCareMVC.csproj             # Project configuration & NuGet dependencies
```

---

## 🚀 Getting Started & Installation

Follow these steps to set up and run the project locally on your machine.

### Prerequisites

1. **[.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)** or higher installed.
2. **[Microsoft SQL Server](https://www.microsoft.com/sql-server)** (LocalDB, Express, or full SQL Server instance).
3. **[Visual Studio 2022](https://visualstudio.microsoft.com/)** (with ASP.NET & Web Development workload) or **[Visual Studio Code](https://code.visualstudio.com/)**.

### Step 1: Clone the Repository

```bash
git clone https://github.com/alaahakeem/Clinic_Management_System.git
cd Clinic_Management_System
```

### Step 2: Configure Database Connection

Open `appsettings.json` and adjust the connection string to target your local SQL Server instance:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=MediCareClinicDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

> **Note:** If you are using SQL Server Authentication, use:
> `Server=localhost;Database=MediCareClinicDB;User Id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True;`

### Step 3: Apply Database Migrations

Apply the Entity Framework Core migrations to create the database schema:

Using **.NET CLI**:
```bash
dotnet tool install --global dotnet-ef  # If not already installed
dotnet ef database update
```

Or using **Package Manager Console (Visual Studio)**:
```powershell
Update-Database
```

### Step 4: Run the Application

Execute the project via terminal:

```bash
dotnet run
```

Or run with hot-reload enabled:
```bash
dotnet watch run
```

Navigate to `https://localhost:5001` or `http://localhost:5000` in your browser.

---

## 🔑 Default Seed Accounts & Credentials

Upon the initial application startup, `Program.cs` automatically seeds essential roles and default accounts if they do not already exist:

| Role | Username / Identifier | Email | Password | Access Level |
| :--- | :--- | :--- | :--- | :--- |
| **System Administrator** | `01000000000` | `admin@medicare.com` | `Admin@123` | Full access to `/Admin` |
| **Doctor Account (Sample)** | *(Seeded Doctor Phone)* | `dr{name}@medicare.com` | `Doctor@123` | Access to `/DoctorDashboard` |
| **Patient Account** | *(Any registered phone)* | *(Registered email)* | *(User chosen)* | Patient Portal & Bookings |

> 💡 **Tip:** To test the Doctor portal, either login with one of the seeded doctor accounts created during DB initialization or create a doctor via the Admin dashboard.

---

## 🔒 Security & Validation

- **Anti-Forgery Token Protection**: All POST endpoints enforce `[ValidateAntiForgeryToken]` to guard against Cross-Site Request Forgery (CSRF).
- **Authentication Cookies**: Secure application cookie settings with designated paths for `/Account/Login`, `/Account/Logout`, and `/Account/AccessDenied`.
- **Role-Based Guards**: Controller endpoints are strictly guarded using `[Authorize(Roles = "Admin")]`, `[Authorize(Roles = "Doctor")]`, and `[Authorize]`.
- **Model Validation**: Strict server-side and client-side validation attributes (`[Required]`, `[StringLength]`, `[EmailAddress]`, `[Phone]`) preventing malformed inputs.
- **SQL Injection Prevention**: Entity Framework Core parameterized LINQ queries prevent SQL injection vulnerabilities.

---

## 🤝 Contributing

Contributions are welcome! If you'd like to improve the project:

1. Fork the Project (`git checkout -b feature/AmazingFeature`)
2. Commit your Changes (`git commit -m 'Add some AmazingFeature'`)
3. Push to the Branch (`git push origin feature/AmazingFeature`)
4. Open a Pull Request

---

## 📄 License

Distributed under the **MIT License**. See `LICENSE` for more information.

---

<div align="center">
  <sub>Developed with ❤️ using ASP.NET Core 8 & Entity Framework Core.</sub>
</div>
