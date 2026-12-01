# Running MyBarber on a PC and Phone

This guide covers local development with the API and database in Docker, and the Expo app on a PC browser and/or a physical phone.

## Requirements

- Node.js and npm
- Docker Desktop installed and running
- Expo Go installed on the phone for native testing
- PC and phone on the same trusted Wi-Fi for LAN testing

Avoid guest Wi-Fi or networks with client isolation; they can block phone-to-PC connections.

## One-time setup per teammate

1. Install frontend dependencies:

   ```powershell
   npm ci
   ```

2. Create the root `.env` from the example if it does not already exist:

   ```powershell
   Copy-Item .env.example .env
   ```

   Set unique local values for `MYSQL_PASSWORD`, `MYSQL_ROOT_PASSWORD`, and `JWT_SIGNING_KEY` (at least 32 random bytes). To test password-reset email delivery, also set real `GMAIL_ADDRESS` and `GMAIL_APP_PASSWORD` values. Placeholders are sufficient for running the app without testing email. Keep `.env` private and never commit it.

3. On Windows, run this once in **Administrator PowerShell** on a trusted Private Wi-Fi network. It permits devices on the local subnet to reach the API and Expo:

   ```powershell
   New-NetFirewallRule -DisplayName "MyBarber LAN dev ports" -Direction Inbound -Action Allow -Protocol TCP -LocalPort 8080,8081 -RemoteAddress LocalSubnet -Profile Private
   ```

   On macOS or Linux, allow Docker/Node development traffic through the local firewall if prompted or required.

## Recommended: use the app on both PC and phone

From the project root, run:

```powershell
npm run dev:phone
```

This starts the MySQL and API containers, detects the PC's Wi-Fi IP, and starts Expo on the PC. In the Expo terminal:

- Scan its QR code with Expo Go to use the native app on the phone.
- Press `w` to open the web version on the PC.

The phone must use the PC's LAN IP for API requests. This command supplies it automatically; do not use `localhost` in the phone app.

## Run the entire stack in Docker

To run MySQL, migrations, API, and native Expo in containers, use:

```powershell
npm run compose:phone
```

It detects the PC's LAN IP, passes it to Docker Compose for both the API URL and Expo QR code, then builds and starts the full stack. Scan the QR code displayed in the terminal with Expo Go.

Alternatively, run plain Compose:

```powershell
docker compose up --build
```

For plain Compose, set `PHONE_HOST_IP` in `.env` to the PC's current Wi-Fi IPv4 address first. `npm run compose:phone` detects this address automatically. To use detached mode (`-d`) and view the Expo QR/logs separately:

```powershell
docker compose up --build -d
docker compose logs -f expo
```

Stop any host Expo server before starting the containerized Expo service because both use port `8081`.

## Check connectivity

- On the PC, the API health endpoint is `http://localhost:8080/health`.
- On the phone, open `http://<PC-WIFI-IP>:8080/health` in its browser. It should display `Healthy`.
- Expo Go connects to the development server on port `8081`; API requests go to port `8080`.

If the phone cannot load the health endpoint, check that it is on the same Wi-Fi and that the firewall rule is enabled.

## Stop services

- For the full Docker stack, press `Ctrl+C` in the terminal running Compose, or run `docker compose down`.
- `docker compose down` preserves the database volume. Do not add `-v` unless you intend to delete local database data.

Each teammate has their own local database; accounts and data are not shared through GitHub.
