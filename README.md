# BulkyBook

A full-featured e-commerce bookstore built with **ASP.NET Core MVC** using **N-tier architecture**, **Entity Framework Core**, **Stripe** payments, **Mailjet** email notifications, and deployment support for **Microsoft Azure** and **IIS**.

## Features
- **Authentication & Authorization:** ASP.NET Core Identity with role-based access (`Admin`, `Employee`, `Customer`) and custom user fields
- **E-Commerce & Cart:** Dynamic AJAX shopping cart, session handling, and full checkout workflow[cite: 3]
- **Payments:** Stripe integration for credit card payment processing[cite: 3]
- **Email Notifications:** Automated transactional emails via Mailjet[cite: 3]
- **Admin Dashboard:** Product management with image uploads[cite: 3]
- **Database:** Entity Framework Core with Code-First migrations and automatic database seeding[cite: 3]
- **ASP.NET Core MVC Patterns:** Dependency Injection, Repository Pattern, View Components, Custom Tag Helpers, Partial Views, and `TempData`[cite: 1, 3]

## Architecture
The solution is separated into multiple projects following N-tier architecture[cite: 1, 3]:
- **Data Access Layer** — EF Core `DbContext`, migrations, and Repository Pattern implementation[cite: 3]
- **Models Project** — Domain models and view models[cite: 3]
- **MVC Presentation Layer** — Controllers, views, Bootstrap v5 UI, and application startup/DI wiring[cite: 3]

## Tech Stack
- **Framework:** ASP.NET Core MVC (.NET 11 / .NET 10 / .NET 9 — *update to match your `.csproj`*)[cite: 1, 3, 4]
- **Database:** SQL Server (Entity Framework Core, Code-First)[cite: 3, 4]
- **UI:** Bootstrap v5, HTML/CSS, AJAX[cite: 3]
- **Integrations:** Stripe, Mailjet[cite: 3]
- **Hosting:** Microsoft Azure & IIS[cite: 1, 3]

## Prerequisites
- Visual Studio 2022
- .NET SDK (matching your solution version)[cite: 1, 4]
- SQL Server / SQL Server Management Studio[cite: 4]

## Running Locally
1. Clone the repository:
   ```bash
   git clone [https://github.com/imsahil73/BulkyBook.git](https://github.com/imsahil73/BulkyBook.git)
   cd BulkyBook
