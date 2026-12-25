# Report Management System

### Business Reporting and Administration Platform

## About the Project

The **Report Management System** is a web-based application developed to simplify the configuration, generation, and management of business reports.

The application allows users to select a company, choose a report, specify reporting periods, and view generated reports directly within the system.

It also provides administrative functionality for managing users, user groups, access rights, company records, report queries, and report consolidation settings.

The project demonstrates the use of ASP.NET MVC 5 and Crystal Reports to build a structured business reporting solution.

## Features

### Reporting and Dashboard
- Interactive dashboard with charts and summary visualizations.
- Select companies and reports.
- Specify reporting periods.
- Generate and view reports through the integrated Crystal Reports viewer.

### Administration and Configuration
- Create, edit, and delete company records.
- Manage report query entries.
- Configure report consolidations.
- Manage user accounts.
- Manage user groups.
- Configure access rights and permissions.

### Authentication
- User sign-in and sign-out functionality.

## Technology Stack

The application is built using Microsoft technologies and supporting frontend libraries.

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| ASP.NET MVC 5 | Web application framework |
| .NET Framework 4.7.2 | Application runtime |
| Razor | Server-side view rendering |
| Crystal Reports | Report generation and viewing |
| jQuery | Client-side interactions |
| Bootstrap | Responsive interface styling |
| DataTables | Interactive data tables |
| Chart.js | Dashboard charts and visualizations |

## Project Structure

The application follows the ASP.NET MVC 5 architectural pattern.

```text
ReportManagementSystem/
├── Controllers/         # MVC controllers and application actions
├── Models/              # Application data models
├── Views/               # Razor views and shared layouts
├── Reports/             # Report definitions and viewer files
├── Content/             # CSS files and stylesheets
├── Scripts/             # JavaScript files and libraries
├── App_Start/           # Application startup configuration
├── App_Data/            # Application data files, if configured
├── Web.config           # Application configuration
├── Global.asax          # Application entry point
└── ReportManagementSystem.sln
```

*Note: The structure above is based on the supplied project layout. Adjust it to match the actual repository.*

## Getting Started

Follow the instructions below to run the application locally.

### Prerequisites

Before setting up the project, ensure you have:

- Windows operating system.
- Microsoft Visual Studio with ASP.NET and web development support.
- .NET Framework 4.7.2 Developer Pack or targeting pack.
- Crystal Reports for Visual Studio.
- Compatible Crystal Reports runtime.
- IIS Express.
- NuGet package restoration support.

### Installation and Setup

**1. Clone the repository**

```bash
git clone <github.com/emmanel367/ReportManagementSystem>
```

**2. Open the solution**

Navigate to the project directory and open:

```text
ReportManagementSystem.sln
```

using Microsoft Visual Studio.

**3. Restore NuGet packages**

In Visual Studio:

- Open the solution.
- Right-click the solution in Solution Explorer.
- Select Restore NuGet Packages.

**4. Configure the application**

Review the application's `Web.config` file and configure any required connection strings and environment-specific settings.

Ensure that the necessary database and reporting dependencies are available.

**5. Configure Crystal Reports**

Install the compatible Crystal Reports for Visual Studio components and runtime required by the application.

**6. Build and run**

- Select the web project as the startup project.
- Build the solution.
- Run the application using IIS Express.

The application should open in your default browser.

## Reporting

The application integrates Crystal Reports to display business reports based on the selected company, report configuration, and reporting periods.

The report viewer provides users with access to generated reports within the application.

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for more information.

---

**Report Management System**  
A business reporting solution built with ASP.NET MVC 5, C#, and Crystal Reports.
