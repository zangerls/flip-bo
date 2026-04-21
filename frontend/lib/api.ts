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

export async function getGameState(): Promise<GameState> {
  const res = await fetch(`${BASE_URL}/state`)
  return gameStateSchema.parse(await res.json())
}

export async function getPlayerState(
  playerIndex: number
): Promise<PlayerState> {
  const res = await fetch(`${BASE_URL}/players/${playerIndex}`)
  return playerStateSchema.parse(await res.json())
}

export async function playHandCard(
  playerIndex: number,
  buildPileIndex: number,
  cardValue: number
): Promise<void> {
  await post(`/players/${playerIndex}/play/hand`, { buildPileIndex, cardValue })
}

export async function playStockCard(
  playerIndex: number,
  buildPileIndex: number
): Promise<void> {
  await post(`/players/${playerIndex}/play/stock`, { buildPileIndex })
}

export async function playDiscardCard(
  playerIndex: number,
  buildPileIndex: number,
  discardPileIndex: number
): Promise<void> {
  await post(`/players/${playerIndex}/play/discard`, {
    buildPileIndex,
    discardPileIndex,
  })
}

export async function discardCard(
  playerIndex: number,
  cardValue: number,
  discardPileIndex: number
): Promise<void> {
  await post(`/players/${playerIndex}/discard`, { cardValue, discardPileIndex })
}
