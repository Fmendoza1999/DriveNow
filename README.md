# DriveNow – Car Rental Management System

A Blazor Web App (.NET 10) for managing a car rental business: the fleet of cars, customer bookings and branch locations. It talks to three external REST APIs, protects pages with a custom login, and is built from reusable components.

> Final project – Full Stack Development 1, Dorset College Dublin

---

## Features

### Authentication
- Login page with validation (username and password required)
- Custom `AuthenticationStateProvider` with hardcoded demo users (no Identity, no JWT)
- Session kept in `ProtectedSessionStorage` (encrypted, survives a page refresh)
- Every page except Login is protected; logged-out users are redirected to `/login`
- Logout button and logged-in user name shown in the top bar

### Dashboard
- Total Cars, Available Cars, Active Bookings and Total Locations
- Built with the reusable `DashboardCard` component; each card links to its page
- Loads all three APIs in parallel (`Task.WhenAll`); if one API fails, the others still show

### Cars (full CRUD)
- List, add, edit and delete cars
- Search by registration, make or model, plus an "available cars only" filter
- Validation with Data Annotations (registration 5–20 chars, year 1990–2035, daily rate €1–€1000, etc.)
- Handles API business rules: duplicate registration (409) and deleting a car with active bookings (409)
- Delete confirmation with the reusable `ConfirmDeleteModal`

### Bookings
- List, create and delete bookings
- Car details (make, model, registration) joined from the Cars API
- Status (Upcoming / Active / Completed) and rental duration
- Validation: customer name required, start date not in the past, end date after start date (`IValidatableObject`)
- Overlapping bookings rejected by the API (409) and shown as a friendly message
- Unavailable cars are shown in the dropdown but cannot be selected

### Locations (read-only)
- All branches as responsive cards with search by branch, city or county
- Details panel for a selected branch

### Error handling and UX
- Every service returns an `ApiResult<T>` (success, data or a friendly error message)
- Loading spinners, empty states, "no search results" states and "Try again" buttons
- Network, timeout and SSL failures are caught and never crash the app
- Responsive Bootstrap 5 layout with Bootstrap Icons

---

## Technologies

| Area | Technology |
|---|---|
| Framework | Blazor Web App, .NET 10, Interactive Server render mode |
| UI | Bootstrap 5, Bootstrap Icons |
| Data | REST APIs via typed services and `HttpClient` (JSON) |
| Auth | Custom `AuthenticationStateProvider`, `ProtectedSessionStorage` |
| Validation | Data Annotations, `EditForm`, `DataAnnotationsValidator`, `IValidatableObject` |

### APIs used
| API | Endpoints used |
|---|---|
| Cars – `https://egolance.com/api/cars` | GET, GET/{id}, POST, PUT/{id}, DELETE/{id} |
| Bookings – `https://egolance.com/api/bookings` | GET, GET/{id}, POST, DELETE/{id} |
| Locations – `https://egolance.com/api/locations` | GET, GET/{id} (read-only) |

---

## Project structure

```
DriveNow/
|-- Components/
|   |-- Layout/        MainLayout (protected), LoginLayout, NavMenu
|   |-- Pages/         Home (Dashboard), Login, Cars, Bookings, Locations
|   `-- Shared/        AppAlert, ConfirmDeleteModal, DashboardCard, RedirectToLogin
|-- Models/            Car, Booking, Location, LoginModel, UserSession, ApiResult<T>
|-- Services/          CarService, BookingService, LocationService,
|                      AuthService, CustomAuthStateProvider
`-- Program.cs         Dependency injection and authentication setup
```

---

## Setup and running

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Visual Studio 2022/2026 or VS Code (or just the `dotnet` CLI)

### Run
```bash
git clone https://github.com/Fmendoza1999/DriveNow.git
cd DriveNow
dotnet run --project DriveNow
```
Then open the `https://localhost:xxxx` address shown in the terminal.

### Demo login
| Username | Password | Role |
|---|---|---|
| `admin` | `Admin123!` | Admin |
| `staff` | `Staff123!` | Staff |

> Passwords are hardcoded for demonstration only, as allowed by the brief. A real system would store hashed passwords in a database.

---

## Screenshots

### Login
![Login](docs/screenshots/login.png)

### Dashboard
![Dashboard](docs/screenshots/dashboard.png)

### Cars
![Cars](docs/screenshots/cars.png)

### Add car – validation
![Car form validation](docs/screenshots/car-form.png)

### Delete confirmation
![Delete modal](docs/screenshots/delete-modal.png)

### Bookings
![Bookings](docs/screenshots/bookings.png)

### New booking
![Booking form](docs/screenshots/booking-form.png)

### Locations
![Locations](docs/screenshots/locations.png)

### Error handling (API unavailable)
![Error handling](docs/screenshots/error-handling.png)

---

## Notes from testing the APIs

- **Locations model:** the real API returns `branchName`, `city` and `county` instead of the `Name`, `Address` and `Phone` described in the brief. The `Location` model maps `branchName` to `Name` with `[JsonPropertyName]`, and builds `Address` from city and county.
- **Location details:** `GET /api/locations/{id}` returned 404 during testing, so the details view tries that endpoint first and falls back to the data already loaded from the list.
- **SSL certificate:** at times the API's certificate did not match the domain (`ERR_CERT_COMMON_NAME_INVALID`). The app shows friendly error messages instead of crashing. Certificate validation was deliberately **not** disabled, because that would make the app vulnerable to man-in-the-middle attacks.

---

## Author

**Felix Fernando Mendoza Ramirez** – Student ID: 75225  
BSc Computer Science, Dorset College Dublin