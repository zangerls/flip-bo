# Flip-Bo

An online multiplayer implementation of the Skip-Bo card game. Create a game, share the join code, and play against your friends in real time.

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
