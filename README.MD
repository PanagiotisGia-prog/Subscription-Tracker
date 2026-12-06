# SubscriptionTracker

SubscriptionTracker is an ASP.NET Core MVC web application for organizing and tracking recurring subscriptions. It allows users to record subscription details, billing cycles, active status, auto-renewal status, and next billing dates.

## Features

- Create, view, edit, and delete subscriptions
- Track subscription amounts and categories
- Support for multiple billing cycles:
  - Weekly
  - Monthly
  - Quarterly
  - Semiannual
  - Yearly
- Automatically calculate the next billing date
- Track active and auto-renewal status
- Add notes to subscriptions
- View subscriptions ordered by next billing date
- Display subscription totals by category using Chart.js
- SQLite database storage
- Automatic database migration at application startup
- Server-side validation and anti-forgery protection

## Built With

- C# 14
- .NET 10
- ASP.NET Core MVC
- Entity Framework Core 10
- SQLite
- Razor Views
- Bootstrap
- Chart.js

## Subscription Information

Each subscription includes:

- Service name
- Category
- Amount
- Billing cycle
- Start date
- Next billing date
- Active status
- Auto-renewal status
- Notes

## Categories

- Entertainment
- Education
- Utilities
- Health
- Software
- Other

## Prerequisites

Make sure the following tools are installed:

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- A SQLite-compatible database viewer, such as [DB Browser for SQLite](https://sqlitebrowser.org/), which is optional
- Git, if cloning the repository

## Getting Started

### 1. Clone the repository

```bash
git clone https://github.com/PanagiotisGia-prog/Subscription-Tracker.git
cd Subscription-Tracker/SubscriptionTracker
dotnet restore
dotnet run
```

### 2. Restore dependencies

```bash
dotnet restore
```

### 3. Run the application

```bash
dotnet run
```

## License

This project is licensed under the MIT License.

## Credits

This project was made by Panagiotis Giannou
