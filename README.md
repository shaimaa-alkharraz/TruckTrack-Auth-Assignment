"# TruckTrack-04" 
## Demo Logins

All seeded accounts use the password: `TruckTrack@2026!`

| Role | Email | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@trucktrack.local` | `TruckTrack@2026!` |
| **Dispatcher** | `dispatcher1@trucktrack.local` | `TruckTrack@2026!` |
| **Dispatcher** | `dispatcher2@trucktrack.local` | `TruckTrack@2026!` |
| **Driver** | `driver1@trucktrack.local` | `TruckTrack@2026!` |
| **Driver** | `driver2@trucktrack.local` | `TruckTrack@2026!` |
| **Driver** | `driver3@trucktrack.local` | `TruckTrack@2026!` |
| **Driver** | `driver4@trucktrack.local` | `TruckTrack@2026!` |
| **Driver** | `driver5@trucktrack.local` | `TruckTrack@2026!` |
| **Driver** | `driver6@trucktrack.local` | `TruckTrack@2026!` |


# TruckTrack – Authentication Assignment

TruckTrack is a fleet management and real-time trip tracking platform.

## Technologies
- ASP.NET Core Web API
- Entity Framework Core and PostgreSQL
- Angular, TypeScript and SCSS
- JWT authentication
- MailKit SMTP email delivery

## Features
- User registration and server-side validation
- Password hashing and duplicate email validation
- JWT login and role-based authorization
- Forgot password and secure, expiring, single-use reset links
- Protected tracking account, session persistence and logout
- Responsive authentication pages

## Configuration
Set these values locally using environment variables or .NET User Secrets.
Never commit credentials.

- ConnectionStrings__DefaultConnection
- Jwt__Key
- EmailSettings__Host
- EmailSettings__Port
- EmailSettings__Username
- EmailSettings__Password
- EmailSettings__FromEmail
- EmailSettings__FromName
- Frontend__BaseUrl

## Run Backend
1. Install the .NET SDK matching the project and PostgreSQL.
2. Configure the local PostgreSQL connection and JWT key.
3. Create/use the local TruckTrack_Assignment database.
4. Configure SMTP credentials (Mailtrap Sandbox for testing).
5. Run:

    dotnet run --project TruckTrack.Api/TruckTrack.Api.csproj

Swagger: http://localhost:5079/swagger/index.html

## Run Frontend
From the trucktrack-frontend directory:

    npm ci
    npm start

Open http://localhost:4200/login.

## Testing
Register a test account, sign in, request a password reset, open the reset
link from the Mailtrap sandbox, change the password, refresh, and sign out.
Unauthenticated requests are rejected by protected API endpoints.
Registered users cannot manage fleet operations.