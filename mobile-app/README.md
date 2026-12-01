# Greenfield Academy mobile app

Expo/React Native client for the school ERP. It shares ERP module/navigation definitions with the website and uses the authenticated ASP.NET API for account sign-in, LMS records/videos, and HRMS workflows.

## Run

From this directory:

```powershell
npm ci
npm start
```

Native sign-in tokens are stored in Expo SecureStore. Use the school administrator-created student or teacher account for the matching portal; administrator accounts can open the ERP modules.

## API address

Android emulator defaults to `http://10.0.2.2:5001`, and iOS simulator to `http://localhost:5001`. For a physical device or deployed backend, set the API URL before starting/building:

```powershell
$env:EXPO_PUBLIC_API_URL = "https://<your-render-service>.onrender.com"
npm start
```

The backend must be reachable over HTTPS in production. Native requests do not use browser CORS.

## HRMS and LMS behavior

- Teachers submit a camera-captured profile photo and ID proof for principal review. Documents are uploaded to protected MongoDB GridFS storage.
- Principals configure the school geofence and attendance grace period, review profiles and leave requests, view attendance reports/notifications, and generate a per-teacher salary summary.
- Teachers can punch in/out only after profile approval and server-side geofence checks. A selfie is captured only when the teacher taps the camera button; there is no face or blink detection.
- The server checks reported coordinates against the saved boundary, but device GPS can be spoofed. Geofencing is not a proof of physical presence.
- Teachers upload LMS videos and learning resources; student accounts can access content for their assigned grade/section and download class videos.
- Salary summaries display the manually entered salary and attendance/late totals. No tax or automatic late deductions are calculated.

## Google Maps and native permissions

The map requires a Google Maps API key restricted to the app's Android/iOS identifiers and Maps SDKs. Copy `.env.example` to `.env.local`, configure `EXPO_PUBLIC_GOOGLE_MAPS_API_KEY`, then build the native app; changing the key requires a rebuild. Do not commit the key.

```powershell
Copy-Item .env.example .env.local
notepad .env.local
npx expo run:android
```

Expo Go may not include the native Google Maps key or matching configuration. Android native builds require Android Studio/SDK; iOS native builds require macOS/Xcode.

## Notes

The API is configured with the MongoDB URI and bootstrap administrator through private environment variables or local .NET user-secrets. This public repository contains no default password or real database credentials. Role-menu permission matrices and branch access overrides are stored as ERP records but are not yet evaluated as authorization rules by the backend.
