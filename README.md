# CrewlyAPI

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-EF%20Core%2010-4169E1?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Redis](https://img.shields.io/badge/Redis-Caching-DC382D?logo=redis&logoColor=white)](https://redis.io/)
[![SignalR](https://img.shields.io/badge/SignalR-Real--Time-0078D4)](https://learn.microsoft.com/en-us/aspnet/core/signalr/)
[![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker&logoColor=white)](https://www.docker.com/)
[![License](https://img.shields.io/badge/License-Proprietary-red)](./LICENSE)

**CrewlyAPI** is the backend REST & real-time API for **Crewly**, a gamer social platform designed to connect players, communities, and game servers in one place.

Built with **ASP.NET Core 10 Minimal APIs**, **PostgreSQL**, **Redis**, **SignalR**, and **Firebase**, it powers user profiles, a social & teammate-finder feed, a game server & Discord server directory with live player stats, an in-app virtual currency (**Blups**), and a visual customization shop.

---

## What You Can Do on Crewly

- **Accounts & Profiles** — Register with email/password (with email verification & password reset), or sign in via **Google** or **Discord OAuth**. Customize your profile with an avatar, favorite games, awards, referral invites, and notification preferences.
- **Posts & Teammate Finder** — Publish simple posts, **teammate finder** posts (tied to a specific game), server news/updates, and Discord server news. Users can **like**, **share**, **follow**, and post **nested comments** (with comment likes).
- **Game Server Directory** — Add your game servers (e.g., **Minecraft**, **GTA V / FiveM**, **MTA San Andreas**, and Steam/A2S games like CS2, Rust, Ark, or DayZ) to your profile so players can discover and join them. Manage banners, logos, image galleries, custom action buttons, badges, grid layouts, server admins, ratings, live analytics/player counts, and **link a Discord server** directly to your game server.
- **Discord Server Directory** — Create and showcase Discord servers organized by category, customize banners and grid layouts, collect ratings and likes, and let players discover and join your community.
- **Blups Currency & Shop** — Browse categorized visual items for **game servers** and **Discord servers**, purchase them with **Blups**, upload custom images, and apply or toggle styles directly on your listings. Users can also boost servers with Blups (including a monthly free gift Blup) and earn rewards by watching ads.
- **Real-Time & Push Notifications** — Receive instant in-app notifications over **SignalR** (`/hubs/global`) and mobile/web push notifications via **Firebase Cloud Messaging**.

---

## API Overview

CrewlyAPI exposes **107 active HTTP endpoints** across **11 feature modules** (plus a root health check) and **1 SignalR hub**:

| Module | Base Route | Active Endpoints | Highlights |
| :--- | :--- | :---: | :--- |
| **GameServer** | `/gameServer` | **28** *(+4 disabled)* | CRUD, banner/logo uploads, gallery, custom buttons, badges, grid layout, admins, ratings, Blup boosts, live analytics, Discord linking, styles |
| **DiscordServer** | `/discordServer` | **15** | CRUD, categories, banner uploads, ratings & likes, Blup boosts, grid layout, styles |
| **Shop** | `/shop` | **15** | Item catalog & categories (by type/category), purchased items, buy/apply/toggle items, custom image upload & serving |
| **Auth** | `/auth` | **14** | Login, register, logout, JWT refresh, email verification, forgot/reset/verify/change password, Google & Discord OAuth |
| **Post** | `/post` | **13** | Feed & filtering, post CRUD, likes, shares, follows, nested comments CRUD & comment likes |
| **User** | `/user` | **11** | Public profile lookup, avatar upload, profile & visual editing, password change, notification settings, awards/stats, user servers, invites |
| **Notifications** | `/notifications` | **4** | Paginated inbox, FCM device token registration, mark one/all as read |
| **Ad** | `/ad` | **2** | Rewarded ad session start & verification |
| **Logs** | `/logs` | **2** | List available log dates & retrieve daily plain-text logs (authorized) |
| **Games** | `/games` | **1** | List supported games |
| **Tags** | `/tags` | **1** | List/search post tags |
| **Health Check** | `/` | **1** | Root liveness check (`GET /`) |
| **Total** | | **107** | **+ 1 SignalR Hub (`/hubs/global`)** |

> **Note:** 4 game server comment endpoints (`POST/PATCH/DELETE /gameServer/{id}/comment...`) are present in `GameServerEndpoints.cs` but currently commented out.

### Supported Post Types

Posts (`POST /post/`) support five types defined in `PostType`:

- `simple_post` — General community post
- `team_mate_finder` — Looking-for-group post (requires `GameId`)
- `server_post_news` — Game server announcement (requires `ServerId` and `Title`)
- `server_post_update` — Game server update/changelog (requires `ServerId` and `Title`)
- `discord_server_news` — Discord community announcement (requires `DiscordId` and `Title`)

---

## Architecture & Tech Stack

```mermaid
flowchart LR
    Client["Web / Mobile / Control Panel"]
    API["CrewlyAPI (.NET 10 Minimal APIs)"]
    Hub["SignalR GlobalHub (/hubs/global)"]
    PG[("PostgreSQL (EF Core 10)")]
    Redis[("Redis Cache")]
    FCM["Firebase Cloud Messaging"]
    SMTP["SMTP Server (MailKit)"]
    Games["Game Servers (Minecraft / FiveM / MTA / Steam A2S)"]

    Client -->|REST + JWT| API
    Client -->|WebSocket + JWT| Hub
    API --> PG
    API --> Redis
    API --> FCM
    API --> SMTP
    API --> Games
    API --> Hub
```

| Layer | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core 10 (`net10.0`) Minimal APIs |
| **Database & ORM** | PostgreSQL with Entity Framework Core 10 (`Npgsql`) — **81 `DbSet` entities** (82 model files) |
| **Caching** | Redis (`StackExchange.Redis`) + in-memory cache |
| **Real-Time** | SignalR (`GlobalHub` mapped at `/hubs/global`, authenticated via JWT query token) |
| **Auth & Security** | JWT Bearer (`Microsoft.AspNetCore.Authentication.JwtBearer`), BCrypt password hashing, refresh tokens, Google OAuth (`Google.Apis.Auth`), Discord OAuth, ASP.NET Core Rate Limiting |
| **Push Notifications** | Firebase Admin SDK (`FirebaseAdmin`) |
| **Email** | MailKit with HTML templates (`verifyEmail.html`, `forgotPassword.html`) |
| **Game Server Queries** | `SteamQuery.NET` (A2S protocol) + HTTP APIs for Minecraft (`mcsrvstat.us`), FiveM (`cfx-services.net`), and MTA San Andreas |
| **Image Processing** | SkiaSharp (with Linux native assets) for processing uploaded media (up to 100 MB multipart limit), served under `/public` |
| **Logging & Docs** | Serilog (console + daily rolling files in `Logs/`) and Swashbuckle Swagger UI |
| **Containerization** | Docker (multi-stage .NET 10 SDK/ASP.NET build) + Docker Compose with Redis |

---

## Notable Technical Features

- **Automatic Startup Migrations & Health Checks** — Pending EF Core migrations are applied automatically on startup, followed by connectivity checks against both PostgreSQL and Redis (exiting immediately if either is unreachable).
- **Rate Limiting** — Enabled outside `Development` mode with a global fixed-window limit of **100 requests/min per IP** and a `strict` policy of **5 requests/10 min per IP** on sensitive endpoints (`/auth/login`, `/auth/register`).
- **Maintenance Mode Middleware** — Global middleware backed by `MaintenanceService` supporting database-scheduled maintenance windows and an environment override (`MAINTENANCE_MODE`).
- **Background Workers** —
  - `PostScoreWorker` recalculates post base scores every **1 minute** for the ranking pipeline (the feed service currently defaults to chronological sorting while the personalized algorithm flag is turned off).
  - `NotificaionCleanupBackgroundService` handles background notification cleanup.
- **Multi-Protocol Game Server Stats** — `GameStatisticsService` dynamically fetches live online/offline status and player counts for Minecraft, FiveM (GTA V), MTA San Andreas, and Steam A2S servers (CS2, Rust, Ark, DayZ, etc.).
- **Global Exception Handling** — Centralized `GlobalExceptionHandler` with `ProblemDetails` support and custom exception types (e.g., `ForbiddenException`).
- **Swagger UI with Custom Script** — Enabled in `Development` at `/swagger`, with Bearer JWT authentication support, string-serialized enums, and `wwwroot/swagger-custom.js`.
- **Forwarded Headers & CORS** — Configured for reverse proxies (`X-Forwarded-For`, `X-Forwarded-Proto`) and environment-aware allowed origins with credentials.

---

## Project Structure

```text
CrewlyAPI/
├── CrewlyAPI.sln
├── docker-compose.yml
├── LICENSE
└── CrewlyAPI/
    ├── CrewlyAPI.csproj
    ├── Dockerfile
    ├── Program.cs
    ├── appsettings.json
    ├── Data/
    │   └── AppDbContext.cs              # 81 DbSets
    ├── Migrations/                      # 5 EF Core migrations + model snapshot
    ├── Models/                          # 82 domain entities (Ad, Auth, DcServer, EasterEgg,
    │                                    # Event, Gameserver, Maintenance, Notification, Others,
    │                                    # Post, Shop, User)
    ├── Modules/                         # Vertical-slice feature modules
    │   ├── Ad/
    │   ├── Auth/
    │   ├── DiscordServer/
    │   ├── Games/
    │   ├── GameServer/
    │   ├── Logs/
    │   ├── Notifications/
    │   ├── Post/
    │   ├── Shop/
    │   ├── Tags/
    │   └── Users/
    ├── Shared/
    │   ├── Exceptions/
    │   ├── Handlers/                    # GlobalExceptionHandler
    │   ├── Hubs/                        # SignalR GlobalHub & IGlobalHubClient
    │   ├── Main/ServiceExtensions.cs    # DI, CORS, Swagger, JWT, Redis, Firebase, Rate Limit
    │   ├── Mappers/                     # Response mappers & DTOs
    │   ├── Middlewares/Maintenance/
    │   ├── Services/                    # Blup, Email, Feed, File, GameStatistics,
    │   │                                # Maintenance, Notifications, Redis, Token, UserInterest
    │   ├── Utils/ResponseMessages/
    │   └── Workers/PostScoreWorker.cs
    └── wwwroot/
        └── swagger-custom.js
```

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [PostgreSQL](https://www.postgresql.org/)
- [Redis](https://redis.io/)
- Firebase service account credentials JSON (for `FIREBASE_CREDENTIALS`)
- SMTP credentials (for verification and password reset emails)
- *(Optional)* Google & Discord OAuth app credentials

### Environment Variables

CrewlyAPI loads configuration from a `.env` file (at the solution root or inside `CrewlyAPI/`) via `dotenv.net`. Create one with the variables below:

| Variable | Required | Default | Description |
| :--- | :---: | :--- | :--- |
| `JWT_SECRET` | Yes | — | Signing key for JWT access tokens |
| `JWT_EXPIRATION_MINUTES` | Yes | — | Access token lifetime in minutes |
| `TOKEN_EXPIRATION_DAYS` | Yes | — | Refresh token lifetime in days |
| `DEV_DOMAIN` | Yes | — | Base domain used for dev/test/uat CORS origins |
| `APP_URL` | Prod | — | Public frontend URL (CORS & email redirects) |
| `APP_CONTROLPANEL_URL` | Prod | — | Control panel URL (CORS) |
| `APIURL` | Yes | — | Public API base URL (used for default asset URLs) |
| `DB_HOST` | No | `localhost` | PostgreSQL host |
| `DB_PORT` | No | `5433` | PostgreSQL port |
| `DB_NAME` | No | `crewly` | PostgreSQL database name |
| `DB_USER` | No | `postgres` | PostgreSQL username |
| `DB_PASS` | No | — | PostgreSQL password |
| `REDIS_HOST` | No | `localhost` | Redis host |
| `REDIS_PORT` | No | `6379` | Redis port |
| `FIREBASE_CREDENTIALS` | Yes | — | Single-line JSON string of Firebase service account credentials |
| `EMAIL_HOST` | Yes | — | SMTP server host |
| `EMAIL_PORT` | No | `587` | SMTP server port |
| `EMAIL_USER` | Yes | — | SMTP username / sender address |
| `EMAIL_PASS` | Yes | — | SMTP password |
| `GOOGLE_CLIENT_ID` | OAuth | — | Google OAuth client ID |
| `DISCORD_CLIENT_ID` | OAuth | — | Discord OAuth client ID |
| `DISCORD_CLIENT_SECRET` | OAuth | — | Discord OAuth client secret |
| `COOLDOWN_CUTOFF` | No | `24` | Hours before seen posts reappear (when personalized feed is enabled) |
| `MAINTENANCE_MODE` | No | — | Optional environment override for maintenance mode |

### Run Locally

```bash
# 1. Restore dependencies
dotnet restore

# 2. Run the API (migrations & DB/Redis checks run automatically on startup)
dotnet run --project CrewlyAPI
```

By default in `Development`:
- HTTP: `http://localhost:5284`
- HTTPS: `https://localhost:7182`
- Swagger UI: `http://localhost:5284/swagger`
- SignalR Hub: `ws://localhost:5284/hubs/global?access_token=<JWT>`

### Working with EF Core Migrations

```bash
# Add a new migration
dotnet ef migrations add <MigrationName> --project CrewlyAPI

# Apply migrations manually (optional; also runs automatically on startup)
dotnet ef database update --project CrewlyAPI
```

### Docker

The repository includes a multi-stage [Dockerfile](./CrewlyAPI/Dockerfile) and a [docker-compose.yml](./docker-compose.yml) template pairing the API with `redis:alpine` on an external `dev-net` Docker network.

Before running `docker compose up --build`:
1. Ensure a `.env` file exists inside `CrewlyAPI/` (copied into the image during build).
2. Replace the `PLACE_HERE_ENV_MODE`, `PLACE_HERE_PORT`, and `PLACE_HERE_ASPNETCORE_ENVIRONMENT` placeholders in `docker-compose.yml`.
3. Ensure the external network `dev-net` exists and your PostgreSQL instance is reachable from it.

---

## License

Copyright © 2026 Milkovics Dominik & Milkovics Szebasztián. All rights reserved.

This project is **confidential and proprietary**. Unauthorized copying, distribution, modification, deployment, or public display without explicit written permission from the copyright owners is prohibited. See [LICENSE](./LICENSE) for full terms.
