# Greenfield Academy — school website, ERP, and API

This workspace contains a React/Vite school website and ERP, an ASP.NET Core 10 API, and an Expo/React Native client. The API stores accounts, ERP records, LMS videos, and HRMS data in MongoDB.

## Run locally

Configure MongoDB and a private bootstrap administrator password with .NET user-secrets:

```powershell
dotnet user-secrets set "Mongo:ConnectionString" "mongodb+srv://<db-user>:<db-password>@<cluster-host>/school_erp_prod?retryWrites=true&w=majority" --project backend\SchoolErp.Api
dotnet user-secrets set "Mongo:DatabaseName" "school_erp_prod" --project backend\SchoolErp.Api
dotnet user-secrets set "BootstrapAdmin:Username" "super_admin" --project backend\SchoolErp.Api
dotnet user-secrets set "BootstrapAdmin:Password" "<private-password-of-at-least-12-characters>" --project backend\SchoolErp.Api
dotnet run --project backend\SchoolErp.Api
```

In a second terminal:

```powershell
npm ci
npm run dev
```

Open `http://localhost:5173`. Vite proxies `/api` requests to `http://localhost:5001`. The bootstrap administrator is created on first startup only; changing the environment password later does not reset an existing account. Create teacher/student/staff accounts from **User & Access Management → Create a school login**.

The public GitHub repository intentionally contains no working password or MongoDB credential. The API requires a bootstrap password of at least 12 characters with letters and digits; set it only through private local user-secrets or Render environment settings.

## API and authentication

- `POST /api/auth/login` issues a 12-hour opaque bearer token; `GET /api/auth/me` and `POST /api/auth/logout` inspect/revoke it.
- Accounts and revocable token hashes are persisted in MongoDB. Passwords are stored as PBKDF2-SHA256 hashes.
- Each of the 154 ERP sidebar screens has a distinct API route, service interface, service implementation, and typed field model. Screen code is grouped under `backend/SchoolErp.Api/ErpModules/Modules/<Module>/<Screen>/`, with separate `*.Endpoints.g.cs`, `I*Service.g.cs`, `*.Service.g.cs`, and `*.Model.g.cs` files. Shared persistence, validation, and endpoint behavior remain in the ERP module infrastructure. Contracts and endpoint registration are generated from `src/erpModules.js`; run `npm run generate:erp-contracts` after changing screen fields or menus. Records continue to use the shared `erpRecords` collection and are partitioned by `moduleId`.
- All API routes require authentication by default. School administrators (SuperAdmin/Principal) can provision accounts, configure the school, and review HRMS submissions.
- Student and teacher accounts require an assigned grade and section. LMS records and lesson videos are filtered to that scope.
- `backend/SchoolErp.Api/Hrms.http` contains example authenticated HRMS requests.

HRMS includes server-stored teacher profiles and ID documents (MongoDB GridFS), principal review notifications, geofence settings, server-side coordinate boundary checks, attendance punches, date-filtered reports, leave approvals, class-scoped student doubts, and per-teacher salary summaries. Salary summaries show the entered salary and attendance totals without automatic deductions. Location checks do not prevent GPS spoofing; attendance photos are captured only by explicit camera action and are not subject to face/blink analysis.

The LMS stores videos in MongoDB GridFS. Teachers can upload class videos; students can view/download videos for their assigned class. Notes, homework, papers, and quizzes use the authenticated LMS records API. Quiz answer keys are hidden from student record responses, and student attempts are graded and stored by the API. Role-menu permission and branch-override screens remain configuration records; those dynamic permission matrices and audit events are not enforced/captured by the API.

## Deploy to Render

The root `Dockerfile` builds the Vite website and ASP.NET API into one Render web service. The website and API then share an origin.

1. For a Blueprint deployment, create a Render Blueprint from `render.yaml`. For a manual deployment, choose **New → Web Service**, connect this repository's `main` branch, select **Docker**, and leave Root Directory blank.
2. In Render's private environment settings, set `Mongo__ConnectionString` to the Atlas URI for `school_erp_prod`, set `Mongo__DatabaseName` to `school_erp_prod`, and set `BootstrapAdmin__Password` to a unique, strong password of at least 12 characters with letters and digits. Set `BootstrapAdmin__Username` to `super_admin`.
3. Use a MongoDB Atlas database user with only the permissions needed for this database. Never commit the URI or paste it into source files.
4. Wait for `/api/health` to report `ok`. Sign in with `super_admin` and the private password you configured.
5. To connect a native mobile build, set `EXPO_PUBLIC_API_URL` to the Render service's HTTPS URL and rebuild the app. A Google Maps key is optional for API operation; the map screen requires a key restricted to the mobile app identifiers and Maps SDKs.

The backend requires MongoDB at startup. Local configuration uses user-secrets; production uses Render's private environment variables.

## Mobile app

The separate Expo/React Native client is in [`mobile-app`](./mobile-app/README.md). It shares ERP module definitions and uses SecureStore for native bearer sessions. Android emulator default API address is `http://10.0.2.2:5001`; iOS simulator uses `http://localhost:5001`.

Run it from its directory:

```powershell
cd mobile-app
npm ci
npm start
```

See the mobile README for API URL, Google Maps key, build, and platform-specific setup.
