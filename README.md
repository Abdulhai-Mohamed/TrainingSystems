# 🚀 Training System App (Backend – .NET Core RESTful API)

The **Training System App** is a robust backend service built with **ASP.NET Core 6 Web API**, designed to manage **training courses, users, and enrollment workflows**.  
It focuses on **scalability, security, and clean architectural design**, leveraging modern .NET development practices and enterprise-grade patterns.

---

## 🚀 Tech Stack

.NET 6 · ASP.NET Core Web API · Entity Framework Core 6 · Microsoft SQL Server · NLog · JWT Authentication · Hangfire · Swagger · AutoMapper · IIS · Somee · MonsterASP

---

## 🚀 Architecture

Implements **Clean Architecture** principles with **Separation of Concerns**, **Repository Pattern** + **Unit of Work**, and **Dependency Injection** for managing object lifetimes and decoupled services.  

- **Repository + Specification Pattern** for flexible querying and encapsulated data access logic.  
- **DTOs (Data Transfer Objects)** for secure, efficient data exchange between layers.  
- **Action Filters** for applying shared logic across endpoints.  
- **Global Exception Handling** for centralized and consistent error responses.  
- **NLog** configured for structured logging with file-based and console outputs.  
- **Caching Layer** for improved performance and reduced database load.  
- **API Versioning** to maintain backward compatibility and support smooth evolution.  
- **Swagger UI** for automatic, interactive API documentation.  

---

## 🚀 Security & Identity

Security is a core aspect of the Training System App:

- **ASP.NET Core Identity Integration**  
- **JWT-based Authentication** (Login / Logout)  
- **Role-based & Claim-based Authorization**  
- **Custom Policies** for fine-grained access control  
- **Two-Factor Authentication (2FA)** support  
- **Input Validation** and ModelState protection against malformed data  

---

## 🚀 Core Features

- **Efficient Data Modeling:** Clean, normalized database schema with relationships managed via EF Core.  
- **Global Logging:** Centralized request/response logging using NLog.  
- **Background Jobs:** Integrated with **Hangfire** for asynchronous and scheduled tasks.  
- **Email & SMS Services:** For user notifications, verification, and password resets.  
- **Localization:** Supports multiple languages for dynamic content delivery.  
- **File Operations Service:** Handles uploads, downloads, and file management.  
- **Advanced Querying:** Filtering, searching, sorting, and pagination for large datasets.  
- **API Root Documents:** Provide entry points and summary for available resources.  
- **Deployed** to IIS, Somee, and MonsterASP hosting environments.  


---

## 🚀 How to Run

### 1. Clone the Repository

git clone https://github.com/Abdulhai-Mohamed/TrainingSystem.git


### 2. Setup Environment File

Update the following values in `.env` before running:

| Variable | Description | Example |
| -------- | ------------ | -------- |
| **SQL_CONNECTION** | Your local database connection string | `server=MyPcName\SQLEXPRESS;database=TrainingSystemDB;Trusted_Connection=true;Encrypt=false;` |
| **SMTP_USERNAME** | Your email used for sending system emails | `example@gmail.com` |
| **SENDER_EMAIL** | Same sender email used for outgoing messages | `example@gmail.com` |
| **SMTP_PASSWORD** | App password or SMTP password for that email | `abcd efgh ijkl mnop` |
| **JWT_SECRET** | Secret key used to sign JWT tokens | `YourOwnJWTSecretKey` |
| **TWILIO_ACCOUNT_SID** | Twilio Account SID for SMS service | `ACXXXXXXXXXXXXXXXXXXXXXXXXXXXX` |
| **TWILIO_AUTH_TOKEN** | Twilio Authentication Token | `YourTwilioAuthToken` |
| **TWILIO_PHONE_NUMBER** | Twilio registered phone number | `+1234567890` |

---

### 🖥️ 3. Apply Database Migrations

Make sure **Microsoft SQL Server** is running and accessible.  
Then apply migrations to initialize the database schema:


dotnet ef database update

---

## 🚀 API Endpoints

All endpoints are prefixed with `/api` unless otherwise specified.  
Protected routes require a valid **JWT token** in the `Authorization: Bearer <token>` header unless noted.

---

### v1 — TrainingSystemApis (version: 1)

#### Authentication (Public / Auth-related)

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `POST` | `/api/Authentication/Register` | Register new user | Public |
| `POST` | `/api/Authentication/Login` | Login (returns JWT) | Public |
| `GET`  | `/api/Authentication/ConfirmUserEmail` | Confirm user email (query: `userId`, `EmailConfirmationToken`, `TokenPropose`, `TokenProvider`) | Public |
| `GET`  | `/api/Authentication/ResetPassword` | Reset password (query: `userId`, `ResetToken`, `TokenPropose`, `TokenProvider`) | Public |
| `POST` | `/api/Authentication/ForgetPassword` | Request password reset | Public |
| `POST` | `/api/Authentication/LoginWith2F` | Login with 2FA code | Public |
| `POST` | `/api/Authentication/SetLoginWith2F` | Enable/Set 2FA for account | Auth likely required (user-specific) |
| `GET`  | `/api/Authentication/LogoutUser` | Logout user | Auth may be required |
| `GET`  | `/api/Authentication/refreshToken` | Refresh JWT token | Auth may be required |
| `POST` | `/api/Authentication/RevokeRefreshTokenAsync` | Revoke refresh token | Auth may be required |

---

#### Authorization (Role / Claim management)

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `POST` | `/api/Authorization/CreateRole` | Create role | Likely Protected (Admin) |
| `POST` | `/api/Authorization/GetRole` | Get a role by payload | Likely Protected |
| `GET`  | `/api/Authorization/GetRoleList` | List roles | Likely Protected |
| `POST` | `/api/Authorization/UpdateRole` | Update role | Likely Protected |
| `POST` | `/api/Authorization/DeleteRole` | Delete role | Likely Protected (Admin) |
| `POST` | `/api/Authorization/AddClaimToRole` | Add claim to role | Likely Protected |
| `POST` | `/api/Authorization/ClaimsListFromRole` | List claims for role | Likely Protected |
| `POST` | `/api/Authorization/RemoveClaimFromRole` | Remove claim from role | Likely Protected |
| `POST` | `/api/Authorization/AddUserToRole` | Add user to role | Likely Protected |
| `POST` | `/api/Authorization/RemoveUserFromRoleAsync` | Remove user from role | Likely Protected |
| `POST` | `/api/Authorization/ClaimsListOfUser` | Claims of user | Likely Protected |
| `POST` | `/api/Authorization/RolesListOfUser` | Roles of user | Likely Protected |
| `POST` | `/api/Authorization/GetMyId` | Get caller's id | Likely Protected |
| `GET`  | `/api/Authorization/SuperAdminorAdminWithEditClaim` | Test admin/edit claim policy | Likely Protected |
| `GET`  | `/api/Authorization/AdminPolicy` | Test Admin policy | Likely Protected |
| `GET`  | `/api/Authorization/DeletePolicy` | Test Delete policy | Likely Protected |

---

#### Companies

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `POST` | `/api/Companies` | Create company | Likely Protected (Admin) |
| `GET`  | `/api/Companies` | List all companies | Likely Protected |
| `OPTIONS` | `/api/Companies` | Options | Likely Protected |
| `POST` | `/api/Companies/collection` | Create companies collection (bulk) | Likely Protected |
| `GET`  | `/api/Companies/{companyId}` | Get company by ID | Likely Protected |
| `PUT`  | `/api/Companies/{companyId}` | Update company | Likely Protected (Admin) |
| `DELETE` | `/api/Companies/{companyId}` | Delete company | Likely Protected (Admin) |
| `GET`  | `/api/Companies/collection/({CompaniesIds})` | Get companies by IDs collection | Likely Protected |
| `GET`  | `/api/Companies/ActiveCompanies` | Active companies (specification) | Likely Protected |
| `GET`  | `/api/Companies/NotRichCompanies` | Not rich companies spec | Likely Protected |
| `GET`  | `/api/Companies/ActiveAndFANGCompanies` | AND spec | Likely Protected |
| `GET`  | `/api/Companies/ActiveOrFANGCompanies` | OR spec | Likely Protected |

---

#### Employees

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `POST` | `/api/companies/{companyId}/employees` | Add employee to company | Likely Protected (CompanyManagerPolicy) |
| `GET`  | `/api/companies/{companyId}/employees` | List employees (query: `MinAge`, `MaxAge`, `ValidRange`, `SearchTerm`, `pageNumber`, `pageSize`, `orderBy`, `api-version`) | Likely Protected |
| `HEAD` | `/api/companies/{companyId}/employees` | Head employees list | Likely Protected |
| `GET`  | `/api/companies/{companyId}/employees/{EmployeeId}` | Get specific employee | Likely Protected |
| `PUT`  | `/api/companies/{companyId}/employees/{EmployeeId}` | Update employee | Likely Protected (CompanyManagerPolicy) |
| `PATCH`| `/api/companies/{companyId}/employees/{EmployeeId}` | Patch employee | Likely Protected (CompanyManagerPolicy) |
| `DELETE`| `/api/companies/{companyId}/employees/{EmployeeId}` | Delete employee | Likely Protected (CompanyManagerPolicy) |

---

#### Services & Utilities

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `POST` | `/api/Services/sendEmail` | Send email (multipart/form-data allowed) | Likely Protected |
| `POST` | `/api/Services/welcomeEmail` | Send welcome email | Likely Protected |
| `POST` | `/api/Services/sendSMS` | Send SMS | Likely Protected |
| `POST` | `/api/Services/UploadFile` | Upload files | Likely Protected |
| `POST` | `/api/Services/DownloadFile` | Download file | Likely Protected |
| `POST` | `/api/Services/UploadedFilesByUser` | Uploaded files by user | Likely Protected |
| `POST` | `/api/Services/DownloadedFilesByUser` | Downloaded files by user | Likely Protected |
| `POST` | `/api/Services/AllUploadedFilesByAnyUser` | All uploaded files | Likely Protected |
| `GET`  | `/api/Services/HangfireImmediately` | Schedule immediate Hangfire job | Likely Protected |
| `GET`  | `/api/Services/HangfireOnceAfterMinute` | Schedule once after minute | Likely Protected |
| `GET`  | `/api/Services/HangfireReapeatdlyAfter` | Schedule repeating job | Likely Protected |
| `POST` | `/api/Services/localize` | Localize content | Likely Protected |
| `POST` | `/api/Services/WelcomeLocalize` | Localized welcome email | Likely Protected |
| `GET`  | `/api/Services/localizedStrings` | Get localized strings | Likely Protected |

---

#### Other

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `GET`  | `/WeatherForecast` | Example weather endpoint | Public / Demo |
| `GET`  | `/api` | Root entrypoint | Likely Protected or Public based on use |

---

### v2 — TrainingSystemApis (version: 2)

> **Note**: All v2 endpoints **require** `Authorization: Bearer <token>` by default (global security in `v2.json`).  
> Must include `?api-version=<version>` query parameter.

#### Companies (v2)

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `GET`  | `/api/companies?api-version=<version>` | List companies (requires `api-version` query param) | Bearer (Protected) |
| `GET`  | `/api/companies/{companyId}?api-version=<version>` | Get company by ID (`companyId` is UUID) | Bearer (Protected) |

#### Employees (v2)

| Method | Endpoint | Description | Auth Requirement |
|--------|----------|-------------|------------------|
| `GET`  | `/api/companies/{companyId}/employees?api-version=<version>&[MinAge,MaxAge,ValidRange,SearchTerm,pageNumber,pageSize,orderBy]` | List employees with filters/paging | Bearer (Protected) |
| `HEAD` | `/api/companies/{companyId}/employees?api-version=<version>&[...]` | Head employees list | Bearer (Protected) |
| `POST` | `/api/companies/{companyId}/employees?api-version=<version>` | Create employee (body: `POSTEmployeeDTO`) | Bearer (Protected) |
| `GET`  | `/api/companies/{companyId}/employees/{EmployeeId}?api-version=<version>` | Get employee by `EmployeeId` (UUID) | Bearer (Protected) |