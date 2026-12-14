# MyBarber authentication backend

The API targets .NET 8 and uses ASP.NET Core Identity, EF Core, and Pomelo's MySQL provider. Identity hashes passwords; API responses never include password hashes. Public registration creates immediately usable `client` accounts only. Staff accounts are provisioned with the one-time operator command described below.

## Run the complete local stack

From the repository root:

```powershell
docker compose up -d --build
```

The root `.env` is ignored by Git and contains local database/JWT secrets. A generated local file is included in this working copy; for a fresh checkout, copy `.env.example` to `.env` and replace the placeholder values with random strings. The stack contains:

| Service | Local address |
| --- | --- |
| Expo Web / Metro | `http://localhost:8081` |
| Authentication API | `http://localhost:8080` |
| API health | `http://localhost:8080/health` |
| MySQL | `localhost:3307` (container port `3306`) |

Password-reset emails are delivered through Gmail SMTP. MySQL data and ASP.NET Data Protection keys are stored in named volumes. `docker compose down` preserves them. Removing volumes with `docker compose down -v` permanently deletes the local database and the Data Protection key ring.

### Configure Gmail SMTP

Set these values in the root `.env` file:

```text
GMAIL_ADDRESS=your-address@gmail.com
GMAIL_APP_PASSWORD=your-google-app-password
```

Create the app password in the Google Account security settings. App passwords require 2-Step Verification and are created under `Security > 2-Step Verification > App passwords`. Do not use the normal Gmail password or commit `.env` to Git.

Expo is configured for localhost/browser testing. For an Android emulator, set `EXPO_PUBLIC_API_URL=http://10.0.2.2:8080` in `.env` and rebuild the Expo image. Physical-device networking is not configured in this local stack.

On web, the refresh token is kept in browser `sessionStorage`, so a page reload in the same tab restores the session. Closing the tab ends that browser session. Native clients keep the refresh token in SecureStore.

## Local API development

Run these commands from `AuthenticationService`:

```powershell
dotnet tool restore
dotnet build MyBarber.sln
dotnet test MyBarber.sln
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<your-mysql-connection-string>" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet user-secrets set "Jwt:SigningKey" "<random-secret-at-least-32-bytes>" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet run --project src\MyBarber.Api\MyBarber.Api.csproj
```

For direct API development through Gmail SMTP, configure the email secrets too:

```powershell
dotnet user-secrets set "Email:Host" "smtp.gmail.com" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet user-secrets set "Email:Port" "587" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet user-secrets set "Email:FromAddress" "your-address@gmail.com" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet user-secrets set "Email:FromName" "My Barber" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet user-secrets set "Email:UserName" "your-address@gmail.com" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet user-secrets set "Email:Password" "your-google-app-password" --project src\MyBarber.Api\MyBarber.Api.csproj
dotnet user-secrets set "Email:UseTls" "true" --project src\MyBarber.Api\MyBarber.Api.csproj
```

Migrations are applied by the Compose one-shot migration service before the API starts. For a manually managed database, use:

```powershell
dotnet tool run dotnet-ef database update --project src\MyBarber.Infrastructure\MyBarber.Infrastructure.csproj --startup-project src\MyBarber.Api\MyBarber.Api.csproj
```

The EF design-time factory reads user secrets and environment variables and uses MySQL 8.0-compatible migrations.

## Staff provisioning

There is no public staff-registration endpoint or role selector. Create an ignored `.staff-bootstrap.env` file containing the operator-supplied values:

```text
StaffBootstrap__FullName=Staff member name
StaffBootstrap__Email=staff@example.com
StaffBootstrap__Phone=+212600000000
StaffBootstrap__Password=use-a-unique-secret-password
StaffBootstrap__Role=admin
```

Set `StaffBootstrap__Role` to `admin` or `barber`, then run:

```powershell
docker compose run --rm --env-from-file .staff-bootstrap.env api --bootstrap-staff
```

The command creates an immediately usable account and assigns its server-approved role. It refuses duplicate email addresses. Delete `.staff-bootstrap.env` after provisioning; do not commit it.

## Authentication endpoints

All request/response field names use camelCase. Passwords are sent only in request bodies over HTTPS in production.

| Method and route | Purpose | Authorization |
| --- | --- | --- |
| `POST /api/auth/register` | Create a client account; returns `201` with a success message | Public |
| `POST /api/auth/login` | Verify credentials and issue an access/refresh token pair | Public |
| `POST /api/auth/forgot-password` | Request password reset email; generic response avoids account enumeration | Public |
| `POST /api/auth/reset-password` | Reset password with the one-time token | Public |
| `POST /api/auth/refresh` | Rotate refresh token and issue a new pair | Public |
| `POST /api/auth/logout` | Revoke refresh token; safe to repeat and works after access-token expiry | Public |
| `GET /api/auth/me` | Return the authenticated user's public profile | Bearer token |
| `POST /api/auth/change-password` | Change password and revoke all refresh tokens for the account | Bearer token |

Register request:

```json
{
  "fullName": "Example Person",
  "email": "person@example.com",
  "phone": "+212600000000",
  "password": "a-user-chosen-password"
}
```

Login and refresh return a session with this shape:

```json
{
  "user": {
    "id": "00000000-0000-0000-0000-000000000000",
    "fullName": "Example Person",
    "email": "person@example.com",
    "phone": "+212600000000",
    "role": "client"
  },
  "accessToken": "<signed-jwt>",
  "refreshToken": "<opaque-one-time-value>",
  "expiresIn": 900
}
```

Refresh tokens are cryptographically random, stored only as SHA-256 hashes, and rotated on every refresh. Reuse of a revoked token revokes the user's remaining refresh tokens. Access tokens are short-lived JWTs. Password reset uses ASP.NET Core Identity one-time tokens protected by a Data Protection key ring persisted in a Docker volume.

Validation errors use `ValidationProblemDetails`; invalid credentials and invalid/expired reset links return generic errors. Duplicate registration returns `409`. Password-reset requests return the same accepted response for existing and unknown addresses.

## Scope note

This backend replaces mock authentication only. Salon services, appointments, barbers, loyalty details, and related demo content still use the frontend's existing mock data; those business APIs and schema are not part of this authentication stack.

## Salon API

| Endpoint | Access |
| --- | --- |
| `GET /api/services`, `GET /api/barbers`, `GET /api/salon` | public |
| `POST/PUT/DELETE /api/services`, `/api/barbers`, `PUT /api/salon` | admin |
| `GET /api/appointments` | authenticated (clients see their own, barbers theirs, admins all) |
| `GET /api/appointments/booked?barberId=&date=yyyy-MM-dd` | authenticated; busy ranges |
| `POST /api/appointments` | client (pending) or admin (confirmed); 409 on barber overlap |
| `PATCH /api/appointments/{id}/status` | clients may only cancel their own; staff any status |
| `GET /api/clients` | admin, barber |
| `POST /api/clients` | admin |

Catalogue defaults (services, barbers, salon info) are seeded on first start when the tables are empty; set `Seed__Catalog=false` to disable. The salon time zone for "no past bookings" is `Salon:TimeZone` (default `Africa/Casablanca`).
