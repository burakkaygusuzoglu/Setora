Setora — Gym Management System

Setora is a Windows desktop application, built with .NET MAUI, for managing a gym: members, membership plans and daily check-ins, with a dashboard of key statistics.

Developed by Burak Kaygusuzoğlu (Student ID 1007418, Computer Engineering, International Balkan University) for the Visual Programming course.

Features
Page	What it does
Dashboard	Total, active and expired members, today's check-ins, memberships expiring in 7 days, a bar chart of check-ins for the last 7 days and a chart of members per plan
Members	Search by name, phone or email; filter by plan and status; sort by name, end date or join date; add, edit and delete members; export to CSV or JSON; import from JSON
Member form	Validated form; the membership end date is calculated from the start date and the plan
Plans	Create, edit and delete membership plans (a plan with members cannot be deleted)
Check-ins	Record a member's visit (expired or inactive members and second visits on the same day are refused) and view any day's check-ins
About & Help	App information, usage help and the database location
Technology
C#, .NET 11, .NET MAUI with XAML (Windows target)
MVVM with CommunityToolkit.Mvvm ([ObservableProperty], [RelayCommand])
SQLite with Entity Framework Core (Microsoft.EntityFrameworkCore.Sqlite)
Shell navigation and dependency injection
CSV and JSON export/import with System.Text.Json
Architecture
Views (XAML pages)
   │  data binding + commands
ViewModels (CommunityToolkit.Mvvm)
   │  async method calls
Services (PlanService, MemberService, CheckInService, DashboardService, ExportService)
   │  LINQ queries
Data: AppDbContext (Entity Framework Core)
   │  SQL
SQLite database file (setora.db)

Data model: MembershipPlan 1 → n Member 1 → n CheckIn

A plan that still has members cannot be deleted (restrict).
Deleting a member also deletes their check-ins (cascade).
Project structure
Setora/
├── Models/          Member, MembershipPlan, CheckIn, ChartBar
├── Data/            AppDbContext, DemoDataSeeder
├── Services/        Plan, Member, CheckIn, Dashboard and Export services
├── ViewModels/      one ViewModel per page
├── Views/           XAML pages (Dashboard, Members, MemberDetail, Plans, CheckIns, About)
├── AppShell.xaml    side menu and routes
└── MauiProgram.cs   startup, dependency injection, database creation
Getting started

Requirements: Windows 10 or 11, Visual Studio 2026 with the .NET Multi-platform App UI development workload and the .NET 11 SDK.

Clone the repository: git clone https://github.com/burakkaygusuzoglu/Setora.git
Open Setora.slnx in Visual Studio.
Select Windows Machine and press F5.

On first launch the app creates its SQLite database and adds sample data (3 plans, 8 members and check-ins for the last 7 days). Data is kept between sessions. To reset to fresh sample data, close the app and delete setora.db (its path is shown on the About page).

Documentation
Project Overview
User Guide
Code Explanation
Author

Burak Kaygusuzoğlu Computer Engineering, International Balkan University github.com/burakkaygusuzoglu · bkaygusuzoglu@hotmail.com
