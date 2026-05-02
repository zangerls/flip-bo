# Flip-Bo

An online multiplayer implementation of the Skip-Bo card game. Create a game, share the join code, and play against your friends in real time.

## Play it now

**[flip-bo.com](https://flip-bo.com)** - no signup, no ads, no payment, just create a room and share the join code.

---

## How it works

<video src="https://github.com/user-attachments/assets/150290db-fa70-4d3e-997f-5169f6d74966" width="80%" controls></video>

Create a room for 2–4 players and share the join code. Each player works through their stock pile by playing cards onto shared build piles (1 through 12). First to empty their stock pile wins. Game state is synced live across all clients over WebSockets.

---

## Tech stack

**Backend (.NET 10)**

- **SkipBo.Core** - pure C# game engine (cards, piles, players, turn logic)
- **SkipBo.Api** - ASP.NET Core minimal API with **SignalR** for realtime game state, cookie-based identity, and rate limiting
- **SkipBo.CLI** - local terminal client for playing against the engine
- **xUnit** for unit tests

**Frontend**

- **Next.js 16** with the App Router and React 19
- **TypeScript**, with **Zod** for runtime schema validation
- **Tailwind CSS v4** with **shadcn/ui** and **RetroUI** components
- **@microsoft/signalr** for the realtime connection
- **Motion** for animations, **Sonner** for toasts

---

## Project structure

```
backend/
  src/
    SkipBo.Core/         # Game engine (Game, Player, Card, piles)
    SkipBo.Api/          # HTTP + SignalR server, rooms, identity
    SkipBo.CLI/          # Terminal client
  tests/
    SkipBo.Core.Tests/   # xUnit tests for the engine

frontend/
  app/                   # Next.js routes (landing, /games/[gameId])
  components/            # Game board, piles, hand, dialogs, RetroUI
```

---

## Running locally

**Prerequisites:** .NET 10 SDK and Node.js 20+.

### Backend

```bash
cd backend/src/SkipBo.Api
dotnet run
```

The API serves on `https://localhost:xxxx` (see launch settings) with the SignalR hub at `/hubs/game` and Scalar API docs at `/scalar` in development.

To play against the engine in the terminal instead:

```bash
cd backend/src/SkipBo.CLI
dotnet run
```

### Frontend

```bash
cd frontend
npm install
npm run dev
```

Open [http://localhost:3000](http://localhost:3000).

### Other commands

```bash
# Backend
dotnet test                    # Run engine unit tests

# Frontend
npm run build                  # Production build
npm run lint                   # Run ESLint
npm run typecheck              # TypeScript check
npm run format                 # Prettier
```

---

## Deployment

The live site at [flip-bo.com](https://flip-bo.com) runs on a Hetzner VPS via Docker Compose, with nginx terminating TLS (Let's Encrypt / Certbot) and reverse-proxying to the frontend and backend containers. The full stack lives in [docker-compose.yml](docker-compose.yml), [nginx/nginx.conf](nginx/nginx.conf), and the per-service Dockerfiles.

```bash
docker compose up -d --build
```

If you want to deploy your own instance, a few things are currently hardcoded to `flip-bo.com` and need to be swapped for your domain:

- `nginx/nginx.conf` - `server_name` and the `ssl_certificate` paths under `/etc/letsencrypt/live/...`
- `docker-compose.yml` - the `NEXT_PUBLIC_API_URL` build arg on the frontend service and the `Cors__AllowedOrigin` env var on the backend service
- TLS certs need to be issued for your domain via Certbot before the HTTPS server block will start

For local-only Docker testing without TLS, point those at `http://localhost` and serve the nginx HTTP block only.
