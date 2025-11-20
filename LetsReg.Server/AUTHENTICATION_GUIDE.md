# Authentication & Authorization Documentation

## Overview
The application now includes JWT-based authentication and role-based authorization using ASP.NET Core Identity.

## Features

### ? **Authentication**
- User registration with email and password
- User login with JWT token generation
- Password change functionality
- User profile retrieval

### ? **Authorization**
- Role-based access control (RBAC)
- Two roles: **Admin** and **User**
- Protected endpoints require authentication
- Some endpoints restricted to Admin role only

### ? **Security**
- JWT (JSON Web Tokens) for stateless authentication
- Password hashing using ASP.NET Core Identity
- Configurable password requirements
- Token expiration (24 hours by default)
- HTTPS enforcement

---

## API Endpoints

### Authentication Endpoints

#### 1. Register New User
```http
POST /api/Auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password@123",
  "confirmPassword": "Password@123",
  "firstName": "John",
  "lastName": "Doe"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "roles": ["User"],
  "expiresAt": "2024-01-19T10:30:00Z"
}
```

#### 2. Login
```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password@123"
}
```

**Response (200 OK):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "roles": ["User"],
  "expiresAt": "2024-01-19T10:30:00Z"
}
```

#### 3. Get Current User
```http
GET /api/Auth/me
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
{
  "id": "user-guid",
  "email": "user@example.com",
  "firstName": "John",
  "lastName": "Doe",
  "createdAt": "2024-01-18T10:30:00Z"
}
```

#### 4. Change Password
```http
POST /api/Auth/change-password
Authorization: Bearer {token}
Content-Type: application/json

{
  "currentPassword": "OldPassword@123",
  "newPassword": "NewPassword@123",
  "confirmNewPassword": "NewPassword@123"
}
```

**Response (200 OK):**
```json
{
  "message": "Password changed successfully."
}
```

#### 5. Logout
```http
POST /api/Auth/logout
Authorization: Bearer {token}
```

**Response (200 OK):**
```json
{
  "message": "Logout successful. Please remove the token from client storage."
}
```

---

## Weather API Authorization

### Public Endpoints (No Authentication Required)
- `GET /api/WeatherForecast` - List weather data
- `GET /api/WeatherForecast/{id}` - Get weather detail
- `GET /api/WeatherForecast/city/{cityName}` - Get weather by city
- `GET /api/WeatherForecast/cities` - Get cities list

### Admin Only Endpoints
- `POST /api/WeatherForecast/sync` - Trigger manual sync (requires **Admin** role)

---

## Roles

### User Role
- Default role for all registered users
- Can view all public weather data
- Cannot trigger manual sync

### Admin Role
- Full access to all endpoints
- Can trigger manual weather data sync
- Manage system operations

---

## Default Admin Account

A default admin account is created on first run:

```
Email: admin@letsreg.com
Password: Admin@123
```

?? **Important:** Change this password after first login!

---

## JWT Configuration

Located in `appsettings.Development.json`:

```json
{
  "JwtSettings": {
    "Secret": "YourSuperSecretKeyThatIsAtLeast32CharactersLongForHS256Algorithm",
    "Issuer": "LetsRegWeatherApp",
    "Audience": "LetsRegWeatherAppUsers",
    "ExpirationInMinutes": 1440
  }
}
```

### Settings Explained:
- **Secret**: Secret key for signing JWT tokens (min 32 characters)
- **Issuer**: Token issuer identifier
- **Audience**: Token audience identifier
- **ExpirationInMinutes**: Token lifetime (1440 = 24 hours)

?? **Production:** Use environment variables for the secret key!

---

## Password Requirements

Default password policy:
- Minimum 6 characters
- At least one digit (0-9)
- At least one lowercase letter (a-z)
- At least one uppercase letter (A-Z)
- Non-alphanumeric characters optional

Configure in `Program.cs`:
```csharp
options.Password.RequireDigit = true;
options.Password.RequireLowercase = true;
options.Password.RequireUppercase = true;
options.Password.RequireNonAlphanumeric = false;
options.Password.RequiredLength = 6;
```

---

## Using JWT Tokens

### In Swagger UI
1. Click the **Authorize** button (??)
2. Enter: `Bearer {your-token}`
3. Click **Authorize**
4. All requests will include the token

### In HTTP Requests
Add the Authorization header:
```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### In JavaScript/TypeScript
```typescript
const token = localStorage.getItem('authToken');

fetch('https://localhost:7082/api/Auth/me', {
  headers: {
    'Authorization': `Bearer ${token}`
  }
});
```

---

## Client-Side Integration

### Store Token
After login/register, store the token:
```typescript
const response = await fetch('/api/Auth/login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ email, password })
});

const data = await response.json();
localStorage.setItem('authToken', data.token);
localStorage.setItem('userEmail', data.email);
```

### Include Token in Requests
```typescript
const token = localStorage.getItem('authToken');

const response = await fetch('/api/WeatherForecast/sync', {
  method: 'POST',
  headers: {
    'Authorization': `Bearer ${token}`
  }
});
```

### Logout
```typescript
localStorage.removeItem('authToken');
localStorage.removeItem('userEmail');
// Redirect to login page
```

### Check Authentication
```typescript
const isAuthenticated = !!localStorage.getItem('authToken');

// Verify token is still valid
const response = await fetch('/api/Auth/me', {
  headers: {
    'Authorization': `Bearer ${localStorage.getItem('authToken')}`
  }
});

if (response.status === 401) {
  // Token expired, redirect to login
  localStorage.removeItem('authToken');
}
```

---

## Error Responses

### 400 Bad Request
```json
{
  "message": "User registration failed. Email may already be in use."
}
```

### 401 Unauthorized
```json
{
  "message": "Invalid email or password."
}
```

### 403 Forbidden
```json
{
  "title": "Forbidden",
  "status": 403
}
```
User doesn't have required role (e.g., trying to access Admin endpoint)

### 404 Not Found
```json
{
  "message": "User not found."
}
```

---

## Security Best Practices

### ? **For Production**

1. **Use Environment Variables**
```csharp
var secret = Environment.GetEnvironmentVariable("JWT_SECRET") ?? "";
```

2. **Enable HTTPS**
```csharp
options.RequireHttpsMetadata = true; // In JWT config
```

3. **Shorter Token Expiration**
```json
"ExpirationInMinutes": 15  // 15 minutes for higher security
```

4. **Implement Refresh Tokens**
- Issue short-lived access tokens
- Long-lived refresh tokens
- Rotate tokens on refresh

5. **Rate Limiting**
- Limit login attempts
- Prevent brute force attacks

6. **Strong Password Policy**
```csharp
options.Password.RequiredLength = 12;
options.Password.RequireNonAlphanumeric = true;
```

7. **CORS Configuration**
```csharp
policy.WithOrigins("https://yourdomain.com") // Specific origin
      .AllowAnyHeader()
      .AllowAnyMethod();
```

---

## Database Schema

### Identity Tables (Auto-created)
- `AspNetUsers` - User accounts
- `AspNetRoles` - Roles (Admin, User)
- `AspNetUserRoles` - User-Role mappings
- `AspNetUserClaims` - User claims
- `AspNetUserLogins` - External logins
- `AspNetUserTokens` - Tokens
- `AspNetRoleClaims` - Role claims

### Custom Fields (ApplicationUser)
- `FirstName` (string, nullable)
- `LastName` (string, nullable)
- `CreatedAt` (DateTime)

---

## Testing Authentication

### Test User Registration
```bash
curl -X POST https://localhost:7082/api/Auth/register \
  -H "Content-Type: application/json" \
  -d '{
    "email": "test@example.com",
    "password": "Test@123",
    "confirmPassword": "Test@123",
    "firstName": "Test",
    "lastName": "User"
  }'
```

### Test Login
```bash
curl -X POST https://localhost:7082/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "email": "admin@letsreg.com",
    "password": "Admin@123"
  }'
```

### Test Protected Endpoint
```bash
# Get token from login response
TOKEN="eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."

curl https://localhost:7082/api/Auth/me \
  -H "Authorization: Bearer $TOKEN"
```

### Test Admin Endpoint
```bash
# Login as admin first
curl -X POST https://localhost:7082/api/WeatherForecast/sync \
  -H "Authorization: Bearer $ADMIN_TOKEN"
```

---

## Migration Guide

### Existing Users
If you have existing users accessing the API:

1. **Public Endpoints** - No changes needed, still accessible
2. **Admin Operations** - Now require authentication
3. **Manual Sync** - Requires Admin role

### Updating Frontend
Add authentication flow:
1. Login/Register pages
2. Token storage (localStorage/sessionStorage)
3. Include token in API requests
4. Handle 401 responses (redirect to login)
5. Show admin features only to admin users

---

## Troubleshooting

### "Unauthorized" on all requests
- Check token is included in Authorization header
- Verify token hasn't expired
- Ensure Bearer scheme is used: `Bearer {token}`

### "Forbidden" on admin endpoints
- User needs Admin role
- Check roles in token claims
- Verify role seeding completed

### Token validation errors
- Check JWT Secret matches in configuration
- Verify Issuer and Audience match
- Ensure clock synchronization (ClockSkew)

### Database errors
- Delete `weather.db` and restart
- Ensure migrations applied
- Check Identity tables exist

---

## Summary

? **Implemented:**
- User registration and login
- JWT token generation and validation
- Role-based authorization (Admin, User)
- Protected endpoints
- Admin seeding
- Password management
- Swagger UI integration

? **Security Features:**
- Password hashing
- Token expiration
- Role-based access control
- HTTPS support
- Configurable password policy

? **Ready for Production:**
- Change JWT secret to environment variable
- Update admin password
- Configure CORS for production domain
- Implement refresh tokens (optional)
- Add rate limiting (optional)
