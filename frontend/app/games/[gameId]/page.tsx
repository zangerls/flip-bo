import { GameClient } from "@/components/game-client"
import { GameState, gameStateSchema } from "@/lib/types"
import { notFound } from "next/navigation"
import z from "zod"

async function getGameState(id: string): Promise<GameState | null> {
  const res = await fetch(`http://localhost:5022/games/${id}/state`)
  if (!res.ok) {
    console.error(res.status)
    return null
  }
  const data = await res.json()
  return gameStateSchema.parse(data)
}

export default async function Page({
  params,
  searchParams,
}: {
  params: Promise<{ gameId: string }>
  searchParams: Promise<{ [key: string]: string | string[] | undefined }>
}) {
  const { gameId } = await params
  const parsedId = z.uuid().safeParse(gameId)
  if (!parsedId.success) notFound()

  const playerIndex = (await searchParams)?.player
  const playerIndexParsed = z.coerce
    .number()
    .int()
    .min(0)
    .max(1)
    .safeParse(playerIndex)
  if (!playerIndexParsed.success) notFound()

  const gameState = await getGameState(parsedId.data)
  if (!gameState) notFound()

  return (
    <GameClient gameId={parsedId.data} playerIndex={playerIndexParsed.data} />
  )
}
