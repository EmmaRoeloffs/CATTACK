# Cat Attack

Browser-based turn-based RPG made for the Game Development elective. Players create an account, pick a Starter Cat, level it up and fight enemies and bosses in tactical turn-based battles.

The backend is authoritative for game state (damage, XP, coins, stat points, battle outcomes, purchases). The frontend only presents it.

## Stack

| Layer | Technology |
|-------|------------|
| Application UI | Vue 3, TypeScript, Vite, Vue Router, Pinia, Tailwind CSS 4 |
| Game scenes | Phaser (all code in `CatAttack.Web/src/game/`) |
| API | ASP.NET Core Web API (.NET 10, controllers) |
| Persistence | Entity Framework Core 10, MariaDB 11.8 |
| Infrastructure | Docker, Docker Compose, Nginx |

## Project structure

```text
CatAttack.slnx
CatAttack.Api/            ASP.NET Core Web API
  Controllers/            HTTP endpoints (health, auth, leaderboard)
  Data/                   CatAttackDbContext
  DTOs/                   request/response shapes
  Models/                 EF Core entities
  Services/               game rules and business logic
CatAttack.Web/            Vue 3 frontend
  src/layouts/            shared in-game navigation and content panel
  src/views/              start screen, collection, and game pages
  src/router/             Vue Router
  src/stores/             Pinia stores
  src/services/api.ts     the only place that talks to the API
  src/types/              shared TypeScript types
  src/game/               Phaser config, scenes, entities, animations
docker-compose.yml        production-like stack
docker-compose.dev.yml    development stack with hot reload
.env.example              environment variable template
```

## Ports

| Service | URL |
|---------|-----|
| Web | http://localhost:8080 |
| API | http://localhost:5080 (health check: http://localhost:5080/api/health) |
| MariaDB | internal only; dev stack exposes `127.0.0.1:3306` |

## Environment configuration

Copy the template and set real passwords. `.env` is git-ignored.

```bash
cp .env.example .env
```

| Variable | Used by |
|----------|---------|
| `MARIADB_DATABASE`, `MARIADB_USER`, `MARIADB_PASSWORD`, `MARIADB_ROOT_PASSWORD` | MariaDB container and the API connection string |
| `VITE_API_BASE_URL` | API URL the browser calls (inlined at build time) |
| `WEB_ORIGIN` | Origin the API allows through CORS (production-like stack) |
| `JWT_KEY` | Secret that signs login tokens, at least 32 characters (`openssl rand -base64 48`) |

The API reads its connection string from `ConnectionStrings__Default` and its CORS origins from `Cors:AllowedOrigins`. Development allows `http://localhost:8080`; production allows only what is configured.

## Development startup (Docker)

Requires Docker Desktop.

```bash
docker compose -f docker-compose.dev.yml up
```

- The API runs under `dotnet watch` and the web app under Vite with HMR. Both use your source through bind mounts.
- `node_modules` and the API's `bin/obj` live in Docker volumes, so they never mix with host files.
- File watching uses polling, so changes made on Windows are picked up.

Stop with `Ctrl+C`. Add `-v` to `docker compose -f docker-compose.dev.yml down` to also wipe the dev database.

## Production-like startup (Docker)

```bash
docker compose up --build
```

The API is published into an ASP.NET runtime image. The web app is built and served by Nginx, with SPA fallback, so direct links such as `/battle` work.

## Manual startup (without Docker)

Requires the .NET 10 SDK, Node 24 and a MariaDB instance. Start only the database container with `docker compose -f docker-compose.dev.yml up db`.

API:

```bash
cd CatAttack.Api
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=catattack;User=catattack;Password=<your password>"
dotnet user-secrets set "Jwt:Key" "<at least 32 random characters>"
dotnet run            # http://localhost:5080
```

Web:

```bash
cd CatAttack.Web
npm install
npm run dev           # http://localhost:8080
```

## Authentication

Players register and log in with a username and password. Both endpoints return a JWT that is valid for 24 hours. Send it as `Authorization: Bearer <token>` on protected endpoints. The API refuses to start without `Jwt:Key`.

| Endpoint | Body | Returns |
|----------|------|---------|
| `POST /api/auth/register` | `{ username, password }` | `201` with `{ token, user }`, `409` if the username is taken |
| `POST /api/auth/login` | `{ username, password }` | `200` with `{ token, user }`, `401` on wrong credentials |
| `GET /api/auth/me` | none, requires a token | `200` with the current user |

Usernames are 3 to 32 letters, digits or underscores. Passwords are at least 8 characters and are stored as PBKDF2 hashes.

## Database migrations

The EF Core CLI is pinned as a local tool:

```bash
dotnet tool restore
dotnet ef migrations add <Name> --project CatAttack.Api
dotnet ef database update --project CatAttack.Api
```

The start screen reads the top four players from `GET /api/leaderboard`. The `PlayerStats` database view counts wins, losses and XP from completed battles across all of a player's cats. Rank is ordered by wins, then XP and then player ID.

To apply the migrations and add the four sample players to your development database, run the seeder with the same connection string and JWT configuration as the local API:

```bash
dotnet run --project CatAttack.Api -- --seed-leaderboard
```

The sample accounts have randomized passwords. Rerunning the seeder skips existing sample usernames.

## Build checks

```bash
dotnet build CatAttack.slnx
cd CatAttack.Web && npm run build
docker compose config
```
