import z from "zod"
import {
  GameState,
  gameStateSchema,
  PlayerState,
  playerStateSchema,
} from "./types"

const BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5022"

const createGameResponseSchema = z.object({
  gameId: z.guid(),
  joinCode: z.string(),
  seatIndex: z.int(),
})
const joinGameResponseSchema = createGameResponseSchema
export type CreateGameResponse = z.infer<typeof createGameResponseSchema>
export type JoinGameResponse = z.infer<typeof joinGameResponseSchema>

async function post(path: string, body?: unknown): Promise<Response> {
  return fetch(`${BASE_URL}${path}`, {
    method: "POST",
    credentials: "include",
    headers: { "Content-Type": "application/json" },
    body: body === undefined ? undefined : JSON.stringify(body),
  })
}

export async function createGame(
  playerCount: number,
  stockPileSize: number
): Promise<CreateGameResponse> {
  const res = await post("/games", { playerCount, stockPileSize })
  if (!res.ok) throw new Error(`createGame failed: ${res.status}`)
  return createGameResponseSchema.parse(await res.json())
}

export async function joinGame(joinCode: string): Promise<JoinGameResponse> {
  const res = await post("/games/join", { joinCode })
  if (!res.ok) throw new Error(`joinGame failed: ${res.status}`)
  return joinGameResponseSchema.parse(await res.json())
}

export async function getGameState(gameId: string): Promise<GameState> {
  const res = await fetch(`${BASE_URL}/games/${gameId}/state`, {
    credentials: "include",
  })
  if (!res.ok) throw new Error(`getGameState failed: ${res.status}`)
  return gameStateSchema.parse(await res.json())
}

export async function getMyPlayerState(gameId: string): Promise<PlayerState> {
  const res = await fetch(`${BASE_URL}/games/${gameId}/me`, {
    credentials: "include",
  })
  if (!res.ok) throw new Error(`getMyPlayerState failed: ${res.status}`)
  return playerStateSchema.parse(await res.json())
}

export async function playHandCard(
  gameId: string,
  buildPileIndex: number,
  cardValue: number
): Promise<void> {
  const res = await post(`/games/${gameId}/play/hand`, {
    buildPileIndex,
    cardValue,
  })
  if (!res.ok) console.error(res.status)
}

export async function playStockCard(
  gameId: string,
  buildPileIndex: number
): Promise<void> {
  const res = await post(`/games/${gameId}/play/stock`, { buildPileIndex })
  if (!res.ok) console.error(res.status)
}

export async function playDiscardCard(
  gameId: string,
  buildPileIndex: number,
  discardPileIndex: number
): Promise<void> {
  const res = await post(`/games/${gameId}/play/discard`, {
    buildPileIndex,
    discardPileIndex,
  })
  if (!res.ok) console.error(res.status)
}

export async function discardCard(
  gameId: string,
  cardValue: number,
  discardPileIndex: number
): Promise<void> {
  const res = await post(`/games/${gameId}/discard`, {
    cardValue,
    discardPileIndex,
  })
  if (!res.ok) console.error(res.status)
}
