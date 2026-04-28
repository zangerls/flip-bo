import { GameClient } from "@/components/game-client"
import { notFound } from "next/navigation"
import z from "zod"

const joinCodeSchema = z.string().length(4).nullable()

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

  const sp = await searchParams
  const joinCodeResult = joinCodeSchema.safeParse(sp.code)

  let joinCode: string | null = null
  if (!joinCodeResult.success) {
    console.error(`Invalid join code. ${joinCodeResult.error.message}`)
  } else {
    joinCode = joinCodeResult.data
  }

  return <GameClient gameId={parsedId.data} joinCode={joinCode} />
}
