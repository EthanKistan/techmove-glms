# TechMove GLMS - Global Logistics Management System

> **Solo project** by Ethan Kistan for PROG7311 at The IIE at Emeris (2026), published after final results. Portfolio: [ethankistan.github.io](https://ethankistan.github.io)


## Overview
An enterprise-grade ASP.NET Core solution built for TechMove Logistics to manage clients, contracts, and service requests. Part 3 modernises the system into a Service-Oriented Architecture with a dedicated Web API, Docker containerisation, and automated integration testing.


## Running it

Copy `ProgAssignment/.env.example` to `ProgAssignment/.env`, fill in the values, then run `docker compose up --build` from `ProgAssignment/`. The MVC front end is on http://localhost:5000 and the API on http://localhost:7001.

## Youtube Links
- **Part 3 Demo Video:** https://youtu.be/B0etG4832js

## Built With
- ASP.NET Core MVC (Frontend)
- ASP.NET Core Web API (Backend)
- Entity Framework Core (SQL Server)
- JWT Bearer Authentication
- Docker & Docker Compose
- xUnit + WebApplicationFactory (Integration Testing)
- ExchangeRate-API (Currency Conversion)

## Design Patterns Implemented
- **Factory Method** - Contract type creation (International, Domestic, Express)
- **Observer** - Automated notifications on contract status changes
- **State** - Service request validation based on contract status

## Features
- Client, Contract and Service Request management (CRUD)
- PDF upload and download for signed agreements
- USD to ZAR currency conversion
- Contract filtering by date range and status (LINQ)
- Approved service requests automatically roll cost up to parent contract
- REST API with JWT-secured endpoints and Swagger/OpenAPI documentation
- 12 automated integration tests (auth, CRUD, data integrity, business rules)
- 9 unit tests (currency calculation, file validation, state pattern)
- Fully containerised with Docker Compose (3 containers)

## Setup (Docker) - Part 3
1. Clone the repository
2. Ensure Docker Desktop is running
3. From the solution root, run: `docker-compose up --build`
4. Frontend: http://localhost:5000
5. API: http://localhost:7001


## UML Diagram
![UML Diagram](Prog7311%20POE%20Part%202%20Folder/Full%20UML%20Diagram.png)

## Screenshots

### API Integration Testing
![API Integration Tests – 21 tests passing](PROG7311%20POE%20part%203%20Folder/Intergration%20tests%20all%20passing.png)

### Docker Containers Running
![Docker Compose – all containers running](PROG7311%20POE%20part%203%20Folder/Docker%20Screenshot.png)

## Unit Test Evidence
![Unit Tests Passing](Prog7311%20POE%20Part%202%20Folder/Screenshot%20(331).png)

## Database Script
See `Prog7311 POE Part 2 Folder/SQL_Database_Script.sql`

## AI Disclosure Table
**Title:** Disclosure of AI Usage in My Assessment
| Section(s) in Assessment | AI Tool(s) Used | Purpose/Intention | Date(s) of Use | Evidence (Link/Screenshot) |
|--------------------------|-----------------|-------------------|----------------|---------------------------|
| All sections - Error troubleshooting and debugging | Claude AI (Anthropic) | Error troubleshooting, debugging assistance, learning concepts through guided explanation | April – June 2026 | Available on request |

## Author
Ethan Kistan, PROG7311, The IIE at Emeris (2026)
