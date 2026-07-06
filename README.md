# JWT Authentication & Refresh Tokens

Demonstrates token-based authentication with short-lived access tokens and long-lived refresh tokens with rotation.

## Features

- JWT access token generation (15-minute expiry)
- Refresh token with rotation (revoke old token on use)
- Token revocation endpoint
- Secure cookie-based refresh token storage
- EF Core for user and refresh token persistence

## Run

```bash
dotnet run --project src/JwtAuth.Api
```

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| POST | /api/auth/register | Register a new user |
| POST | /api/auth/login | Login and receive tokens |
| POST | /api/auth/refresh | Rotate refresh token |
| POST | /api/auth/revoke | Revoke refresh token |
| GET | /api/protected | Protected resource (requires valid JWT) |

## Architecture

```
Client → Login → (Access Token + Refresh Token)
Client → API Request with Bearer token
Client → Token expired → /refresh → New token pair
```
