# CSF Enrollment System
**Colegio de San Francisco (Gen. Trias Cavite) Inc.**  
A.Y. 2025–2026 — C# WinForms Enrollment System

---

## Requirements
| Tool | Version |
|------|---------|
| Visual Studio | 2019 or 2022 |
| .NET Framework | 4.8 |
| MySQL Server | 8.0+ |
| MySql.Data NuGet | 8.0.33 |

---

## Setup Steps

### 1. Database
1. Open **MySQL Workbench** (or any MySQL client)
2. Open the file `database_setup.sql`
3. Run the entire script — it creates the `csf_enrollment` database, all tables, and seed data
4. Default login accounts created:
   | Username | Password | Role |
   |----------|----------|------|
   | admin | Admin@CSF2025 | Admin |
   | registrar | Registrar@2025 | Registrar |
   | cashier1 | Cashier@2025 | Cashier |

### 2. Connection String
Open `App.config` and update the connection string:
```xml
<add name="CSFDatabase"
     connectionString="Server=localhost;Port=3306;Database=csf_enrollment;User Id=root;Password=YOUR_PASSWORD;CharSet=utf8mb4;"
     providerName="MySql.Data.MySqlClient" />
```
Change `YOUR_PASSWORD` to your MySQL root password (or use another MySQL user).

### 3. NuGet Package
In Visual Studio, open **Tools → NuGet Package Manager → Package Manager Console** and run:
```
Install-Package MySql.Data -Version 8.0.33
```
Or right-click the project → **Manage NuGet Packages** → search for `MySql.Data` and install version 8.0.33.

### 4. Run
Press **F5** to build and run. The Login screen will appear.

---

## Screens / Stages
| Screen | Description |
|--------|-------------|
| Login | Role-based login (Student, Staff, Registrar) |
| Stage 1 — Application | Student personal info, enrollment details, guardian contact |
| Stage 2 — Testing | Exam process steps, result entry for guidance/registrar |
| Stage 3 — Requirements | Checklist of required documents (A–J) |
| Stage 4 — Payment | Fee assessment, payment method, OR number, ESC deduction |
| Stage 5 — Uniform & ID | Uniform sizing, ID photo schedule, library card |

---

## Project Structure
```
CSFEnrollmentSystem/
├── App.config                  ← Database connection string
├── Program.cs                  ← Entry point
├── database_setup.sql          ← Paste this into MySQL
│
├── Models/
│   ├── User.cs
│   ├── Student.cs
│   ├── Enrollment.cs
│   └── Payment.cs              ← Also contains UniformOrder, FeeItem, IdPhotoSchedule
│
├── DAL/                        ← Data Access Layer (all SQL queries)
│   ├── DatabaseHelper.cs
│   ├── StudentDAL.cs           ← Login + student CRUD
│   ├── EnrollmentDAL.cs        ← Enrollment, requirements, testing
│   ├── PaymentDAL.cs
│   └── UniformDAL.cs
│
├── Helpers/
│   ├── Palette.cs              ← All colors and fonts (matches HTML CSS variables)
│   └── UIHelper.cs             ← Factory methods for styled controls
│
└── Forms/
    ├── LoginForm.cs / .Designer.cs
    ├── MainForm.cs / .Designer.cs  ← Shell: sidebar + topbar + content area
    ├── ApplicationPanel.cs         ← Stage 1
    ├── TestingPanel.cs             ← Stage 2
    ├── RequirementsPanel.cs        ← Stage 3
    ├── PaymentPanel.cs             ← Stage 4
    └── UniformPanel.cs             ← Stage 5
```

---

## Push to GitHub (first time)
```bash
# Inside the project folder
git init
git add .
git commit -m "Initial commit — CSF Enrollment System"
git remote add origin https://github.com/YOUR_USERNAME/csf-enrollment-system.git
git push -u origin main
```
Then your team can clone with:
```bash
git clone https://github.com/YOUR_USERNAME/csf-enrollment-system.git
```
And open `CSFEnrollmentSystem.csproj` in Visual Studio.
