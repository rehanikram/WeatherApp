# Frontend-Backend Connection Fix

## Problem
Getting `404 Not Found` error when trying to call backend API from frontend:
```
Request URL: http://localhost:5173/api/Auth/login
Status Code: 404 Not Found
```

---

## Root Cause
The frontend (running on port 5173) was trying to reach the backend API on the same port, but:
- **Frontend (Vite)**: `http://localhost:5173`
- **Backend (.NET)**: `https://localhost:7082` or `http://localhost:5241`

They are on **different ports** during development!

---

## ? Solution Applied

### **1. Updated Vite Configuration**

Added proxy configuration in `vite.config.ts`:

```typescript
import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'https://localhost:7082',
        changeOrigin: true,
        secure: false,
        rewrite: (path) => path
      }
    }
  }
})
```

**What this does:**
- Any request to `/api/*` from frontend will be proxied to `https://localhost:7082/api/*`
- The browser thinks it's calling the same origin (avoids CORS issues)
- Works seamlessly during development

### **2. Created Environment Files**

#### `.env.development`
```env
# Leave empty to use Vite proxy
VITE_API_URL=
```

#### `.env.production`
```env
# Use relative path in production
VITE_API_URL=/api
```

---

## ?? How It Works Now

### **Development Mode** (npm run dev)

**Request Flow:**
```
Frontend (Port 5173)
  ?
  Request: /api/Auth/login
  ?
  Vite Proxy intercepts
  ?
  Forwards to: https://localhost:7082/api/Auth/login
  ?
  Backend API handles request
  ?
  Response returns to frontend
```

**Configuration:**
- `authService.ts` uses: `API_BASE_URL = '/api/Auth'` (relative path)
- Vite proxy forwards to: `https://localhost:7082`
- ? No CORS issues
- ? Same-origin policy satisfied

### **Production Mode** (Docker/Nginx)

**Request Flow:**
```
Browser
  ?
  Request: /api/Auth/login
  ?
  Nginx intercepts
  ?
  Proxies to: backend:8080/api/Auth/login
  ?
  Backend API handles request
  ?
  Response returns via Nginx
```

**Configuration:**
- Nginx config (already set up) handles proxying
- Both frontend and backend served from same origin
- ? No CORS issues

---

## ?? Testing the Fix

### **Step 1: Restart Frontend**

**Important:** You MUST restart the Vite dev server for proxy config to take effect!

```sh
# Stop frontend (Ctrl+C)
# Then restart:
cd letsreg.client
npm run dev
```

### **Step 2: Ensure Backend is Running**

```sh
cd LetsReg.Server
dotnet run
```

**Backend should be running on:**
- `https://localhost:7082` (HTTPS)
- `http://localhost:5241` (HTTP)

### **Step 3: Test Login**

1. Open browser: `http://localhost:5173`
2. Go to Login page
3. Enter credentials:
   - Email: `admin@letsreg.com`
   - Password: `Admin@123`
4. Click "Sign In"

**Expected:**
- ? Request goes to: `/api/Auth/login` (relative path)
- ? Vite proxy forwards to: `https://localhost:7082/api/Auth/login`
- ? Login succeeds
- ? Token stored in localStorage
- ? Redirected to dashboard

### **Step 4: Check Network Tab**

Open Browser DevTools ? Network tab:

**Before fix:**
```
Request URL: http://localhost:5173/api/Auth/login
Status: 404 Not Found
```

**After fix:**
```
Request URL: http://localhost:5173/api/Auth/login (appears in browser)
Actual target: https://localhost:7082/api/Auth/login (proxied by Vite)
Status: 200 OK
```

---

## ?? Troubleshooting

### **Issue 1: Still getting 404**

**Solution:** Restart Vite dev server
```sh
# Frontend terminal (Ctrl+C to stop)
npm run dev
```

**Why:** Vite proxy config only loads on startup.

---

### **Issue 2: "ERR_SSL_PROTOCOL_ERROR"**

**Cause:** Backend certificate not trusted.

**Solution:** Trust development certificate
```sh
cd LetsReg.Server
dotnet dev-certs https --trust
```

---

### **Issue 3: "ECONNREFUSED"**

**Cause:** Backend not running.

**Solution:** Start backend
```sh
cd LetsReg.Server
dotnet run
```

**Verify:** Open `https://localhost:7082/swagger`

---

### **Issue 4: CORS errors**

**If you see:**
```
Access to fetch at 'https://localhost:7082/api/Auth/login' 
from origin 'http://localhost:5173' has been blocked by CORS
```

**Solution 1:** Make sure Vite proxy is configured (already done)

**Solution 2:** Verify backend CORS is configured (already done in `Program.cs`):
```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("https://localhost:5173", "http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});
```

---

## ?? Configuration Summary

### **Development Setup**

| Component | Port | URL |
|-----------|------|-----|
| Frontend (Vite) | 5173 | http://localhost:5173 |
| Backend API | 7082 | https://localhost:7082 |
| Proxy | N/A | Vite ? Backend |

### **API Calls**

| Service | Path | Actual Target |
|---------|------|---------------|
| Auth | `/api/Auth/login` | `https://localhost:7082/api/Auth/login` |
| Weather | `/api/WeatherForecast` | `https://localhost:7082/api/WeatherForecast` |
| Cities | `/api/Cities/search` | `https://localhost:7082/api/Cities/search` |

---

## ?? Verification Commands

### **Check if Backend is Running**
```sh
curl https://localhost:7082/api/WeatherForecast
# Or open in browser
```

### **Check if Frontend is Running**
```sh
# Should show Vite dev server
curl http://localhost:5173
```

### **Test API via Proxy**
```sh
# From frontend's perspective
curl http://localhost:5173/api/WeatherForecast
```

---

## ?? Alternative Solutions (Not Used)

### **Option 1: Direct Backend URL** (Not Recommended)

Update `.env.development`:
```env
VITE_API_URL=https://localhost:7082/api
```

**Pros:**
- Direct connection
- No proxy needed

**Cons:**
- ? CORS issues
- ? Different origins
- ? Requires CORS config
- ? Not production-like

### **Option 2: Run on Same Port** (Not Recommended)

Configure backend to serve frontend:
```csharp
app.UseStaticFiles();
app.MapFallbackToFile("index.html");
```

**Pros:**
- Same origin
- No proxy needed

**Cons:**
- ? Slower dev experience
- ? Need to rebuild frontend on every change
- ? Not using Vite HMR

---

## ? Best Practice (Current Setup)

**Development:**
- ? Frontend: Vite dev server (port 5173)
- ? Backend: .NET API (port 7082)
- ? Vite proxy handles routing
- ? Fast hot reload
- ? No CORS issues

**Production:**
- ? Nginx serves frontend
- ? Nginx proxies /api to backend
- ? Same origin
- ? No CORS issues
- ? Production optimized

---

## ?? Summary

**Problem:** Frontend couldn't reach backend (different ports)

**Solution:** Vite proxy configuration

**Result:**
- ? Frontend: `http://localhost:5173`
- ? Backend: `https://localhost:7082`
- ? Proxy handles routing seamlessly
- ? No code changes needed in services
- ? Works in development and production

**Action Required:**
1. **Restart frontend**: `npm run dev` (in letsreg.client)
2. **Ensure backend running**: `dotnet run` (in LetsReg.Server)
3. **Test login**: http://localhost:5173

**Your authentication should now work!** ??

---

## ?? Related Documentation

- **Vite Proxy**: https://vitejs.dev/config/server-options.html#server-proxy
- **CORS Setup**: `LetsReg.Server/Program.cs`
- **Nginx Config**: `letsreg.client/nginx.conf`
- **Docker Setup**: `docker-compose.yml`

---

**The issue is now fixed! Just restart your frontend dev server.** ?
