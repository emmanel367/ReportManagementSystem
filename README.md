# Report Management System

A web-based application for configuring and generating business reports. Users can select a company, report, and reporting periods, then view generated reports in the application. The project also includes administration pages for managing users and report-related settings.

## Features

- Sign in and sign out
- Dashboard with charts and summary visualizations
- Select a company, report, and reporting periods to load a report
- View reports through the integrated report viewer
- Create, edit, and remove company and query entries
- Configure report consolidations
- Manage users, user groups, and access rights

## Technology

- ASP.NET MVC 5 with C# and Razor
- .NET Framework 4.7.2
- Crystal Reports
- jQuery, Bootstrap, DataTables, and Chart.js

## Project Layout

- `Controllers/` - MVC controllers and application actions
- `Models/` - application models
- `Views/` - Razor pages and shared layouts
- `Reports/` - report definitions and report viewer files
- `Content/` - stylesheets
- `Scripts/` - client-side scripts and libraries
- `App_Start/` - application startup configuration

## Run Locally

1. Open `ReportManagementSystem.sln` in Visual Studio.
2. Restore the NuGet packages.
3. Ensure the required .NET Framework and Crystal Reports runtime are available.
4. Build and run the web project with IIS Express.

## License

This project is licensed under the MIT License. See [LICENSE](LICENSE) for details.
