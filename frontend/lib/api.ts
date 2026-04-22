import {
  GameState,
  gameStateSchema,
  PlayerState,
  playerStateSchema,
} from "./types"

const BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5022"

async function post(path: string, body: unknown): Promise<void> {
  const res = await fetch(`${BASE_URL}${path}`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(body),
  })
  if (!res.ok) console.error(res.status)
}

export async function getGameState(gameId: string): Promise<GameState> {
  const res = await fetch(`${BASE_URL}/games/${gameId}/state`)
  return gameStateSchema.parse(await res.json())
}

export async function getPlayerState(
  gameId: string,
  playerIndex: number
): Promise<PlayerState> {
  const res = await fetch(`${BASE_URL}/games/${gameId}/players/${playerIndex}`)
  return playerStateSchema.parse(await res.json())
}

export async function playHandCard(
  gameId: string,
  playerIndex: number,
  buildPileIndex: number,
  cardValue: number
): Promise<void> {
  await post(`/games/${gameId}/players/${playerIndex}/play/hand`, {
    buildPileIndex,
    cardValue,
  })
}

export async function playStockCard(
  gameId: string,
  playerIndex: number,
  buildPileIndex: number
): Promise<void> {
  await post(`/games/${gameId}/players/${playerIndex}/play/stock`, {
    buildPileIndex,
  })
}

export async function playDiscardCard(
  gameId: string,
  playerIndex: number,
  buildPileIndex: number,
  discardPileIndex: number
): Promise<void> {
  await post(`/games/${gameId}/players/${playerIndex}/play/discard`, {
    buildPileIndex,
    discardPileIndex,
  })
}

export async function discardCard(
  gameId: string,
  playerIndex: number,
  cardValue: number,
  discardPileIndex: number
): Promise<void> {
  await post(`/games/${gameId}/players/${playerIndex}/discard`, {
    cardValue,
    discardPileIndex,
  })
}
