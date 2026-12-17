# Sanelisiwe Zibuyile Mvula — Portfolio

[![Build ASP.NET MVC portfolio](https://github.com/uzibuyile/Personal-Portfolio/actions/workflows/build.yml/badge.svg)](https://github.com/uzibuyile/Personal-Portfolio/actions/workflows/build.yml)

A personal portfolio presenting academic and practical work across business analysis, information systems, software development and data analysis.

## Overview

The portfolio is an ASP.NET MVC 5 web application built with C# and the .NET Framework 4.8. It uses Razor views, Bootstrap, HTML, CSS and JavaScript.

The site is designed to communicate both the business context behind each project and the technical work involved.

## Featured work

### Reservoir Hills Clinic Management System

A collaborative clinic management solution presented as a case study. The showcased system combines a C# Windows Forms desktop application, an ASP.NET Web Forms patient portal and a SQL Server database.

The portfolio case study covers the project context, system objectives, application features, database design, architecture, testing and my contribution. My documented contribution focused on the Appointment Management module, SQL Server database work, testing and debugging.

### Deloitte Data Analytics Job Simulation

A case study reflecting the data analysis and forensic technology themes of the completed Deloitte Data Analytics Job Simulation through Forage.

The downloadable CSV files are fictional, illustrative practice datasets created for this portfolio. They are not Deloitte client data, original simulation resources or the original submitted work.

## Technology

**Portfolio website**
- C#
- ASP.NET MVC 5
- .NET Framework 4.8
- Razor
- HTML5, CSS3 and JavaScript
- Bootstrap

**Project work represented**
- C# Windows Forms
- ASP.NET Web Forms
- SQL Server
- Excel
- Tableau

## Run locally

1. Install Visual Studio 2022 with the ASP.NET and web development workload.
2. Install the .NET Framework 4.8 Developer Pack.
3. Open `SanelisiweZibuyile Portfolio/SanelisiweZibuyilePortfolio/SanelisiweZibuyilePortfolio.sln`.
4. Allow NuGet package restore to complete.
5. Set `SanelisiweZibuyilePortfolio` as the startup project.
6. Run with IIS Express.

The portfolio website itself is a presentation site; the clinic management system is a separate project documented within it.

## Automated checks

GitHub Actions runs on pushes and pull requests to `main`. It verifies that explicitly included project content files exist, restores NuGet packages, builds the Release configuration and compiles the Razor views.

## Repository structure

```text
SanelisiweZibuyile Portfolio/
└── SanelisiweZibuyilePortfolio/
├── Controllers/
├── Views/
│   ├── Home/
│   ├── Projects/
│   └── Shared/
├── Content/
├── Scripts/
├── Images/
│   └── Clinic Screenshots/
└── Analytics/
    ├── Deloitte_Telemetry_Practice.csv
    └── Deloitte_Equality_Practice.csv
```

## Security

Do not commit passwords, saved publish-profile user files, local Visual Studio settings or environment-specific credentials. These are excluded through `.gitignore`.
