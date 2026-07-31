# IoT Smart Access Control - Authentication API (Backend)

![.NET Core](https://img.shields.io/badge/.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Oracle](https://img.shields.io/badge/Oracle-F80000?style=for-the-badge&logo=oracle&logoColor=white)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)

> A robust backend API built with C# (.NET) to manage an IoT Access Control system, deeply integrated with ESP32 microcontrollers and RFID sensors.

## About the Project

This RESTful API acts as the brain of an IoT authentication ecosystem. It receives HTTP requests from edge microcontrollers over the network, processes RFID card validation, maintains an immutable audit trail of access attempts, and returns real-time authorization based on business rules.

## Key Features

* **Real-Time Authentication:** Instant validation of UIDs read by hardware RFID sensors.
* **API Key Security:** Endpoints are heavily shielded against anonymous access using HTTP Header keys.
* **Audit Trail & History:** Comprehensive logging of all access attempts (both granted and denied) directly into the database.
* **Object-Relational Mapping (ORM):** Powered by Entity Framework Core with automated Migrations.
* **Credential Isolation:** Database configurations and secrets are strictly managed via environment variables (`.env`).

## Tech Stack

* **Framework:** .NET (C#)
* **Database:** Oracle Database
* **ORM:** Entity Framework Core
* **Security/Config:** DotNetEnv
* **Documentation:** Swagger / OpenAPI

---

## How to Run Locally

### Prerequisites
* [.NET SDK](https://dotnet.microsoft.com/download) installed.
* Access to an **Oracle Database** instance.
* An API testing tool (Postman, Insomnia, or Swagger UI).

### 1. Clone the repository
```bash
git clone [https://github.com/LeonardoGarciaMelo/IOTAutenticacao.git](https://github.com/LeonardoGarciaMelo/IOTAutenticacao.git)
cd IOTAutenticacao/IOTAutenticacao
```

### 2. Configure Environment Variables
Create a .env file in the root directory of the C# project and fill in your credentials.
```
# Oracle Database Configuration
ORACLE_USER=your_username
ORACLE_PASSWORD=your_password
ORACLE_HOST=your_host_or_ip
ORACLE_PORT=1521
ORACLE_SID=your_sid_or_service_name

# API Security Key
API_KEY=YourKeyHere
```

### 3. Restore dependencies and update the Database
This API uses EF Core Migrations. To automatically generate the tables in your Oracle database, run:
```
dotnet restore
dotnet ef database update
```

### 4. Run the Application
```
dotnet run
```

The API will be available (usually at http://localhost:5000 or as configured in launchSettings.json).