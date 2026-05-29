# TaskLite — Simple Task Manager

A beginner-friendly, visually stunning task management web application built with ASP.NET Core MVC. TaskLite demonstrates the Model-View-Controller pattern with a clean, modern UI, SQLite database, and full CRUD functionality — perfect for learning .NET web development.

---

## Screenshots

> Screenshots will be added after the first run.

---

## Features

- **Create, Edit, Delete tasks** — full CRUD operations with form validation
- **Status tracking** — tasks can be Pending, Completed, or Overdue
- **Dashboard with KPI cards** — see total, completed, pending, and overdue counts at a glance
- **Search** — instantly filter tasks by title
- **Filter by status** — dropdown to show only Completed, Pending, or Overdue tasks
- **Overdue auto-detection** — tasks past their due date are automatically shown as Overdue (without modifying the database)
- **Toast notifications** — success messages after create, edit, and delete operations
- **Responsive design** — works on desktop and mobile devices

---

## Tech Stack

| Technology | Purpose |
|---|---|
| ASP.NET Core MVC 8 | Web framework (Model-View-Controller) |
| C# 12 | Programming language |
| Entity Framework Core 8 | ORM (database access) |
| SQLite | Lightweight file-based database |
| Bootstrap 5 | CSS framework (CDN) |
| Google Fonts (Inter) | Typography |
| Vanilla JavaScript | Toast notifications and interactivity |

---

## Prerequisites

- **.NET 8 SDK** — [Download here](https://dotnet.microsoft.com/download/dotnet/8.0)

That's it! No SQL Server, no Node.js, no other tools needed.

---

## Setup

```bash
# 1. Clone the repository
git clone https://github.com/your-username/TaskLite.git

# 2. Navigate to the project folder
cd TaskLite

# 3. Restore NuGet packages
dotnet restore

# 4. Create the database (EF Core migrations)
dotnet ef migrations add InitialCreate
dotnet ef database update

# 5. Run the application
dotnet run
```

Then open your browser to **http://localhost:5000** (or the URL shown in the terminal).

> **Note:** On the first run in Development mode, the database is automatically seeded with 8 sample tasks — no manual migration step is strictly required because `EnsureCreated()` is called in the seed method.

---

## Project Structure

```
TaskLite/
├── Controllers/          # MVC controllers (HomeController, TaskController)
├── Models/               # Domain models (TaskItem) and enums (TaskItemStatus)
│   └── ViewModels/       # View-specific models (DashboardViewModel, TaskFormViewModel)
├── Data/                 # Database context (AppDbContext) and seed data
├── Views/                # Razor views organized by controller
│   ├── Shared/           # Layout and sidebar partials
│   ├── Home/             # Dashboard page
│   └── Task/             # CRUD pages (list, create, edit, delete)
├── wwwroot/css/          # Custom CSS design system
├── Program.cs            # Application entry point and configuration
├── appsettings.json      # Connection string and logging settings
└── README.md             # This file
```

---

## How It Works

TaskLite follows the **MVC (Model-View-Controller)** pattern:

1. **Models** define the data structure. `TaskItem` represents a task with a title, description, due date, and status. The `DisplayStatus` computed property detects overdue tasks at runtime.

2. **Views** are Razor templates (`.cshtml` files) that render HTML. The layout provides a consistent sidebar and navbar, while individual views handle dashboard display, forms, and confirmations.

3. **Controllers** handle HTTP requests. `HomeController` loads the dashboard with KPI stats. `TaskController` handles creating, editing, and deleting tasks. Both pass data to views via strongly-typed ViewModels.

4. **Entity Framework Core** talks to the SQLite database. The `AppDbContext` maps C# objects to database tables. Task status is stored as a readable string (not a number) using `HasConversion<string>()`.

---

## Possible Improvements

- [ ] Add user authentication (ASP.NET Core Identity)
- [ ] Task categories / labels with color coding
- [ ] Drag-and-drop task reordering
- [ ] Due date reminders and email notifications
- [ ] Dark mode toggle
- [ ] Task priority levels (Low, Medium, High)
- [ ] Pagination for large task lists
- [ ] Export tasks to CSV or PDF
- [ ] REST API endpoint for mobile app integration
- [ ] Unit tests with xUnit
