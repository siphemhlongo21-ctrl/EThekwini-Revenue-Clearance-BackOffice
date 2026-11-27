# EThekwini Revenue Clearance Back-Office

**A web application for the eThekwini Municipality Revenue Clearance System (RCS).** 
This back-office portal allows municipal staff to process property rates clearance certificate (RCC) applications submitted by conveyancers. It features automated cross-departmental validation (Water, Electricity, Real Estate, Accounts), round-robin assignment, escalations, communication, and document management.

---

## 🎯 Current Developer Roadmap & Core Tasks

This repository is currently undergoing a technical evaluation and modernization phase. My core tasks as the assigned developer are:

1. **System Assessment:** Conduct a comprehensive audit of the existing legacy codebase against the **eThekwini Phungela Coding Standards**. (See `RCS_BackOffice_Assessment_Simple.xlsx` in the `docs/` folder for the detailed findings, which highlight issues in security, architecture, naming conventions, and code maintainability).
2. **Approval Process:** Present the assessment findings (High/Medium/Low risks) to the Technical Lead and Architecture team to secure approval for the remediation and refactoring plan.
3. **Modernization:** Refactor and upgrade the identified legacy patterns to align with the current technology stack, improving security (e.g., removing hardcoded secrets), maintainability (e.g., breaking down 3,000-line controllers), and performance (e.g., implementing proper async/await and DI), while ensuring the business logic remains intact.

---

## 🛠️ Tech Stack (Legacy / Current State)
- **Framework:** ASP.NET MVC 5 (.NET Framework 4.7.2)
- **Database ORM:** Entity Framework 6 (Database-First, IRCAM + Cesar models)
- **Authentication:** ASP.NET Identity 2 + OWIN
- **Frontend:** Bootstrap, jQuery, DataTables, Razor Views
- **Integrations:** iTextSharp (PDF generation), SharePoint CSOM, RestSharp
- **Security:** AES Encryption, Custom CAPTCHA, OWIN Auth

## 📁 Repository Structure
- `RCS_BackOffice/` - Main Visual Studio Solution and source code.
- `docs/` - Assessment documentation (Excel) and coding standards (PDF).
- `tree.txt` - Folder structure reference.

## 🚀 Getting Started (Local Development)
1. Open `RCS_BackOffice/RCS_BackOffice.sln` in **Visual Studio 2022**.
2. Ensure the **.NET Framework 4.7.2** developer pack is installed.
3. Restore NuGet packages (the `packages/` folder is included in the repo).
4. Configure the database connection strings in `Web.config` (requires the IRCAM SQL Server database).
5. Build and run the solution (F5).

## 🛡️ Security Notice
This repository contains proprietary source code for eThekwini Municipality. It is **Private** and intended for authorized developers only. Do not distribute or make public. (Note: As identified in the assessment, hardcoded secrets currently exist in this legacy codebase and are scheduled for remediation).
