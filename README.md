# EThekwini Revenue Clearance Back-Office

**A web application for the eThekwini Municipality Revenue Clearance System (RCS).** 
This back-office portal allows municipal staff to process property rates clearance certificate (RCC) applications submitted by conveyancers. It features automated cross-departmental validation (Water, Electricity, Real Estate, Accounts), round-robin assignment, escalations, communication, and document management.

## 🛠️ Tech Stack
- **Framework:** ASP.NET MVC 5 (.NET Framework 4.7.2)
- **Database ORM:** Entity Framework 6 (Database-First, IRCAM + Cesar models)
- **Authentication:** ASP.NET Identity 2 + OWIN
- **Frontend:** Bootstrap, jQuery, DataTables, Razor Views
- **Integrations:** iTextSharp (PDF generation), SharePoint CSOM, RestSharp
- **Security:** AES Encryption, Custom CAPTCHA, OWIN Auth

## 📁 Repository Structure
- `RCS_BackOffice/` - Main Visual Studio Solution and source code.
- `docs/` - Assessment documentation and coding standards.
- `tree.txt` - Folder structure reference.

## 🚀 Getting Started (Local Development)
1. Open `RCS_BackOffice/RCS_BackOffice.sln` in **Visual Studio 2022**.
2. Ensure the **.NET Framework 4.7.2** developer pack is installed.
3. Restore NuGet packages (the `packages/` folder is included in the repo).
4. Configure the database connection strings in `Web.config` (requires the IRCAM SQL Server database).
5. Build and run the solution (F5).

## 🛡️ Security Notice
This repository contains proprietary source code for eThekwini Municipality. It is **Private** and intended for authorized developers only. Do not distribute or make public.
