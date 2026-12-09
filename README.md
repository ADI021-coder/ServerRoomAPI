# ServerRoomAPI

### A Full-Stack Server Room Monitoring & Management POC

ServerRoomAPI is a prototype server-room management application built using **ASP.NET Core Web API, Entity Framework Core, SQL Server, and Angular**.

The application provides a centralized interface for managing server-room infrastructure, including racks, servers, and monitoring sensors. It demonstrates backend API development, relational data management, CRUD operations, and frontend-to-backend integration.

The project was developed as a practical Proof of Concept (POC), with an emphasis on backend architecture and API functionality.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Objectives](#objectives)
- [Technology Stack](#technology-stack)
- [System Architecture](#system-architecture)
- [Core Modules](#core-modules)
- [Database Design](#database-design)
- [API Endpoints](#api-endpoints)
- [Application Workflow](#application-workflow)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [Current Scope and Limitations](#current-scope-and-limitations)
- [Future Enhancements](#future-enhancements)
- [Author](#author)

---

## Project Overview

Server rooms and small data-center environments require organized infrastructure management and continuous monitoring of operating conditions.

ServerRoomAPI is designed as a foundational prototype for managing this infrastructure through a simple dashboard.

The application organizes server-room components into three primary entities:

- **Racks:** Physical infrastructure units used to organize servers.
- **Servers:** Individual systems assigned to specific racks.
- **Sensors:** Monitoring devices associated with servers, recording values such as temperature, humidity, and power consumption.

The backend exposes RESTful API endpoints that allow the frontend to perform data operations and retrieve infrastructure information.

The application also includes basic threshold-based monitoring logic to identify readings that exceed configured limits.

## Objectives

The primary objectives of this project are:

- Develop a functional ASP.NET Core Web API.
- Implement CRUD operations for infrastructure entities.
- Establish relational database relationships using Entity Framework Core.
- Integrate the backend with a SQL Server database.
- Connect an Angular frontend to backend API endpoints.
- Implement basic sensor threshold evaluation.
- Demonstrate a practical full-stack application workflow.

## Technology Stack

| Component | Technology |
|---|---|
| Backend | ASP.NET Core Web API |
| Programming Language | C# |
| ORM | Entity Framework Core |
| Database | Microsoft SQL Server |
| Frontend | Angular |
| Frontend Language | TypeScript |
| API Communication | HTTP / REST |
| Development Environment | Visual Studio |
| Version Control | Git & GitHub |

## System Architecture

The application follows a client-server architecture.

```text
       Angular Frontend
       (Dashboard / UI)
              |
              | HTTP Requests
              | JSON Responses
              |
              v
      ASP.NET Core Web API
              |
       Controllers
              |
        AppDbContext
              |
      Entity Framework Core
              |
              v
        SQL Server
```

### Backend Responsibilities

The ASP.NET Core backend handles:

- Receiving HTTP requests.
- Processing CRUD operations.
- Managing application entities.
- Communicating with SQL Server through Entity Framework Core.
- Returning API responses to the frontend.
- Supporting basic infrastructure monitoring logic.

### Frontend Responsibilities

The Angular frontend provides:

- A centralized dashboard.
- Navigation between infrastructure modules.
- Forms for creating and editing records.
- Tables for displaying stored information.
- API integration for retrieving and modifying data.

The frontend acts as the presentation layer, while the backend manages the application's data and business logic.

## Core Modules

### 1. Rack Management

The Rack module manages physical rack records.

**Capabilities:**
- Retrieve registered racks.
- Create new racks.
- Update existing rack information.
- Delete rack records.
- Display rack information.
- Calculate rack-level power information using associated sensor readings.
- Determine basic rack status using sensor thresholds.

Each rack can contain multiple servers.

### 2. Server Management

The Server module manages individual server records and their rack assignments.

**Capabilities:**
- Retrieve registered servers.
- Register new servers.
- Update server information.
- Delete server records.
- Associate servers with existing racks.
- Display the rack assigned to each server.

Each server belongs to a rack and can have multiple associated sensors.

### 3. Sensor Management

The Sensor module manages monitoring devices associated with individual servers.

**Capabilities:**
- Retrieve registered sensors.
- Create sensor records.
- Update sensor information.
- Delete sensor records.
- Associate sensors with servers.
- Store sensor type, reading, unit, and threshold information.

Supported monitoring types in the prototype include:

- Temperature (°C)
- Humidity (%)
- Power (kW)

### 4. Threshold-Based Monitoring

The application includes basic threshold evaluation for sensor readings.

When a sensor reading exceeds its configured threshold, the associated rack can be identified as requiring maintenance.

This provides a foundation for more advanced monitoring and alert-management functionality in future versions.

---

## Database Design

The application uses Microsoft SQL Server as its relational database.

Entity Framework Core is used to manage database interactions and entity relationships.

### Main Entities

**Rack**

| Property | Description |
|---|---|
| Id | Unique rack identifier |
| Name | Rack name |
| Location | Rack location |

**Server**

| Property | Description |
|---|---|
| Id | Unique server identifier |
| Name | Server name |
| RackId | Foreign key referencing the associated rack |

**Sensor**

| Property | Description |
|---|---|
| Id | Unique sensor identifier |
| Name | Sensor name |
| Type | Monitoring category |
| Value | Recorded sensor reading |
| Unit | Measurement unit |
| Threshold | Configured threshold value |
| ServerId | Foreign key referencing the associated server |

### Entity Relationships

```text
Rack (1)
   |
   | One-to-Many
   |
   v
Server (Many)
   |
   | One-to-Many
   |
   v
Sensor (Many)
```

A rack can contain multiple servers, and each server can have multiple sensors.

Entity Framework Core manages these relationships through the application's DbContext and database migrations.

---

## API Endpoints

The backend exposes REST API endpoints through ASP.NET Core controllers.

Base URL examples:

- HTTPS: `https://localhost:7072`
- HTTP: `http://localhost:5113`

Actual ports may vary depending on the local launch configuration.

### Rack API

Base route: `/api/Rack`

| Method | Endpoint | Description | Success |
|--------|----------|-------------|---------|
| GET | `/api/racks` | Retrieve all racks | 200
| GET | `/api/racks/{id}` | Retrieve a rack by ID | 200
| POST | `/api/racks` | Create a new rack | 201
| PUT | `/api/racks/{id}` | Update an existing rack | 200
| DELETE | `/api/racks/{id}` | Delete a rack | 204

### Server API

Base route: `/api/Server`

| Method | Endpoint | Description | Success |
|--------|----------|-------------|---------|
| GET | `/api/servers` | Retrieve all servers | 200
| GET | `/api/servers/{id}` | Retrieve a server by ID | 200
| POST | `/api/servers` | Create a new server | 201
| PUT | `/api/servers/{id}` | Update an existing server | 200
| DELETE | `/api/servers/{id}` | Delete a server | 204

### Sensor API

Base route: `/api/Sensor`

| Method | Endpoint | Description | Success |
|--------|----------|-------------|---------|
| GET | `/api/sensors` | Retrieve all sensors | 200
| GET | `/api/sensors/{id}` | Retrieve a sensor by ID | 200
| POST | `/api/sensors` | Create a new sensor | 201
| PUT | `/api/sensor/{id}` | Update an existing sensor | 200
| DELETE | `/api/sensor/{id}` | Delete a sensor | 204

*Note: These routes describe the intended CRUD endpoint structure. Refer to the controller implementations for the exact response formats and validation behavior.*

### Error responses
- `400` for validation errors (missing or too-long fields, or a non-existent `rackId`/`serverId`)
- `404` when the requested ID does not exist

## Known limitations and next steps
- No authentication or authorization yet
- No pagination or filtering on list endpoints
- Deleting a rack or server cascades to its children (a production version would restrict or soft-delete)
- Sensors store only the latest value; a `SensorReading` table would keep history
- No automated tests yet

---

## Application Workflow

A typical application workflow follows these steps:

1. The user opens the Angular dashboard.
2. The frontend requests rack, server, and sensor data from the ASP.NET Core API.
3. The API communicates with SQL Server through Entity Framework Core.
4. The database returns the requested records.
5. The API sends the results to the frontend as HTTP responses.
6. The dashboard displays the retrieved information.
7. Users can create, update, or delete records through the available forms.
8. The frontend sends the corresponding API requests to persist changes.

---

## Getting Started

Follow these steps to run the project locally.

### Prerequisites

Install the following:

- Visual Studio 2022 or a compatible development environment.
- .NET SDK compatible with the backend project (the project currently targets .NET 10).
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS), recommended for database management.
- Node.js and npm.
- Angular CLI, if required by the frontend setup.
- Git.

### 1. Clone the Repository

```bash
git clone https://github.com/YOUR-USERNAME/ServerRoomAPI.git
```

Navigate into the project directory:

```bash
cd ServerRoomAPI
```

### 2. Configure the Database

Open the backend project's `appsettings.json`.

Configure the SQL Server connection string using your local SQL Server instance.

Example:

```json
{
  "ConnectionStrings": {
    "ServerRoomAPI": "Server=YOUR_SERVER_NAME;Database=ServerRoomAPiDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

Use your actual local authentication configuration if it differs from this example.

**Important:** Do not commit real credentials, passwords, or private connection details to GitHub.

### 3. Apply Entity Framework Migrations

Open the Package Manager Console in Visual Studio.

Run:

```powershell
Update-Database
```

Alternatively, use the .NET CLI from the backend project directory:

```bash
dotnet ef database update
```

Ensure the Entity Framework Core tools are installed and the correct project is selected.

### 4. Run the Backend

Open the solution in Visual Studio.

Set the ASP.NET Core backend project as the startup project and run it.

The API should become available at the configured local HTTPS or HTTP address.

### 5. Run the Angular Frontend

Open a terminal in the Angular client project directory.

Install dependencies:

```bash
npm install
```

Start the Angular development server using the project's configured start command, for example:

```bash
npm start
```

If the project uses Angular CLI directly:

```bash
ng serve
```

Open the local frontend URL displayed in the terminal.

Ensure the backend is running and that the frontend API configuration points to the correct backend address.

---

## Project Structure

The solution contains separate backend and frontend projects.

An approximate logical structure is shown below:

```text
ServerRoomAPI/
│
├── ServerRoomTool.Server/
│   │
│   ├── Controllers/
│   │   ├── RackController.cs
│   │   ├── ServerController.cs
│   │   └── SensorController.cs
│   │
│   ├── Data/
│   │   └── AppDbContext.cs
│   │
│   ├── DTO/
│   │   ├── RacksDTO.cs
│   │   ├── ServerDTO.cs
│   │   └── SensorDTO.cs
│   │
│   ├── Entities/
│   │   ├── Rack.cs
│   │   ├── ServerNode.cs
│   │   └── Sensor.cs
│   │
│   ├── Migrations/
│   │
│   ├── Properties/
│   │
│   ├── appsettings.json
│   └── Program.cs
│
├── serverroomtool.client/
│   │
│   └── src/
│       └── app/
│           ├── Services/
│           ├── app.ts
│           ├── app.html
│           └── app.css
│
└── ServerRoomTool.sln
```

*The structure above illustrates the main logical components. Individual filenames and folders may differ slightly in the repository.*

---

## Current Scope and Limitations

ServerRoomAPI is a Proof of Concept rather than a production-ready server-room monitoring platform.

The current implementation focuses on demonstrating backend functionality and basic frontend integration.

The following capabilities are outside the current scope:

- Authentication and authorization.
- Real-time telemetry ingestion from physical sensors.
- Hardware integration.
- Live monitoring through streaming protocols.
- Advanced reporting and historical analytics.
- Production-grade alert notification services.
- Role-based access control.
- Production deployment and infrastructure configuration.

The sensor readings currently represent application-managed records rather than a live hardware telemetry feed.

---

## Future Enhancements

Potential improvements for future versions include:

- Real-time sensor data ingestion.
- Integration with physical monitoring devices.
- SignalR-based live dashboard updates.
- Historical sensor data and trend analysis.
- Advanced alert management and notifications.
- Authentication and role-based authorization.
- Improved validation and centralized exception handling.
- Automated backend testing.
- Cloud deployment and monitoring.

---

## Author

Developed as an independent full-stack Proof of Concept to explore backend development, REST API design, relational database management, and frontend integration using the .NET ecosystem.

**Primary Development Focus:** C# / ASP.NET Core Backend Development

**Repository:** [ServerRoomAPI](https://github.com/YOUR-USERNAME/ServerRoomAPI)

---

*ServerRoomAPI — A foundational prototype for server-room infrastructure management and monitoring.*
