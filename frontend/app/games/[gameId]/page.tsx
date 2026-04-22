import { GameClient } from "@/components/game-client"
import { notFound } from "next/navigation"
import z from "zod"

async function gameExists(id: string): Promise<boolean> {
  const res = await fetch(`http://localhost:5022/games/${id}/state`)
  console.log(res.ok)
  return res.ok
}

export default async function Page({
  params,
}: {
  params: Promise<{ gameId: string }>
}) {
  const { gameId } = await params
  const parsedId = z.uuid().safeParse(gameId)
  if (!parsedId.success) notFound()

  const exists = await gameExists(parsedId.data)
  if (!exists) notFound()

  return <GameClient gameId={parsedId.data} />
}
