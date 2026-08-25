# Enterprise Resource Planning (ERP) System

This repository contains both the backend Web API and the frontend Web Application for the Enterprise Resource Planning (ERP) system.

---

## 📁 Repository Structure

- **[ERP.API](ERP.API/)**: Backend Web API built with **ASP.NET Core** (.NET solution architecture including Domain, Application, Infrastructure, and Presentation modules).
- **[ERP.WEB](ERP.WEB/)**: Frontend Web application built with **Angular**.

---

## 🚀 Getting Started

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (v18+ recommended)
- [Angular CLI](https://angular.dev/)

---

### Backend Setup (`ERP.API`)

1. Navigate to the API folder:
   ```bash
   cd ERP.API
   ```
2. Restore NuGet dependencies & build:
   ```bash
   dotnet build ERP.API.sln
   ```
3. Run the API project:
   ```bash
   dotnet run --project WebService
   ```

---

### Frontend Setup (`ERP.WEB`)

1. Navigate to the Web folder:
   ```bash
   cd ERP.WEB
   ```
2. Install npm dependencies:
   ```bash
   npm install
   ```
3. Start the Angular development server:
   ```bash
   npm start
   ```
4. Access the web app at `http://localhost:4200/`.

---

## 📄 License & Notes
Confidential & Proprietary project.
