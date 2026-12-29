# BulkyBook

A full-featured e-commerce bookstore built with **ASP.NET Core MVC** using **N-tier architecture**, **Entity Framework Core**, **Stripe** payments, **Mailjet** email notifications, and deployment support for **Microsoft Azure** and **IIS**.

## Features
- **Authentication & Authorization:** ASP.NET Core Identity with role-based access (`Admin`, `Employee`, `Customer`) and custom user fields
- **E-Commerce & Cart:** Dynamic AJAX shopping cart, session handling, and full checkout workflow
- **Payments:** Stripe integration for credit card payment processing
- **Email Notifications:** Automated transactional emails via Mailjet
- **Admin Dashboard:** Product management with image uploads
- **Database:** Entity Framework Core with Code-First migrations and automatic database seeding
- **ASP.NET Core MVC Patterns:** Dependency Injection, Repository Pattern, View Components, Custom Tag Helpers, Partial Views, and `TempData`

## Architecture
The solution is separated into multiple projects following N-tier architecture:
- **Data Access Layer** — EF Core `DbContext`, migrations, and Repository Pattern implementation
- **Models Project** — Domain models and view models
- **MVC Presentation Layer** — Controllers, views, Bootstrap v5 UI, and application startup/DI wiring

## Tech Stack
- **Framework:** ASP.NET Core MVC (.NET 10)
- **Database:** SQL Server (Entity Framework Core, Code-First)
- **UI:** Bootstrap v5, HTML/CSS, AJAX
- **Integrations:** Stripe, Mailjet
- **Hosting:** Microsoft Azure & IIS

## Prerequisites
- Visual Studio 2022
- .NET SDK (matching your solution version)
- SQL Server / SQL Server Management Studio

## Running Locally
1. Clone the repository:
   ```bash
   git clone https://github.com/imsahil73/BulkyBook.git
   cd BulkyBook
