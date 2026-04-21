"use client"

import { BuildPile } from "@/components/build-pile"
import { DiscardPiles } from "@/components/discard-piles"
import { DrawPile } from "@/components/draw-pile"
import { Hand } from "@/components/hand"
import { StockPile } from "@/components/stock-pile"
import { useEffect, useState } from "react"
import z from "zod"

const cardSchema = z.union([z.literal(-1), z.int().min(1).max(12)])

const gameStateSchema = z.object({
  winnerIndex: z.int().nonnegative(),
  playerTurnIndex: z.int().nonnegative(),
  playerDtos: z.array(
    z.object({
      handSize: z.int().min(0).max(5),
      name: z.string(),
      stockPileSize: z.int().nonnegative(),
      stockPileTopCard: cardSchema.nullable(),
      discardPileDtos: z
        .array(
          z.object({
            topCard: cardSchema.nullable(),
          })
        )
        .length(4),
    })
  ),
  buildPileDtos: z
    .array(
      z.object({
        size: z.int().nonnegative(),
        topCard: cardSchema.nullable(),
      })
    )
    .length(4),
})

type GameState = z.infer<typeof gameStateSchema>

const playerStateSchema = z.object({
  name: z.string(),
  yourTurn: z.boolean(),
  stockPileTopCard: cardSchema.nullable(),
  stockPileSize: z.int().nonnegative(),
  playerHandDto: z.object({
    cards: z.array(cardSchema),
  }),
  playerDiscardPileDtos: z.array(
    z.object({
      topCard: cardSchema.nullable(),
      cards: z.array(cardSchema),
    })
  ),
})

type PlayerState = z.infer<typeof playerStateSchema>

export default function Page() {
  const [gameState, setGameState] = useState<GameState | null>(null)
  const [playerState, setPlayerState] = useState<PlayerState | null>(null)

  useEffect(() => {
    async function getState(): Promise<GameState> {
      const res = await fetch("http://localhost:5022/state", {
        method: "GET",
        headers: { "Content-Type": "application/json" },
      })

      const data = await res.json()
      return gameStateSchema.parse(data)
    }
    getState().then(setGameState).catch(console.error)
  }, [])

  useEffect(() => {
    async function getPlayerState(): Promise<PlayerState> {
      const res = await fetch(`http://localhost:5022/players/${0}`, {
        method: "GET",
        headers: { "Content-Type": "application/json" },
      })

      const data = await res.json()
      return playerStateSchema.parse(data)
    }
    getPlayerState().then(setPlayerState).catch(console.error)
  }, [])

  if (!gameState)
    return (
      <div className="flex h-screen w-full items-center justify-center text-5xl">
        Loading
      </div>
    )

  return (
    <div className="flex h-screen w-full flex-col items-center justify-center gap-8">
      <div className="flex gap-4">
        <DrawPile />
        {gameState.buildPileDtos.map((bp, i) => (
          <BuildPile key={i} cards={bp.topCard ? [bp.topCard] : []} />
        ))}
      </div>
      {playerState?.stockPileTopCard ? (
        <StockPile topCard={playerState.stockPileTopCard} />
      ) : (
        <div>stock</div>
      )}

      {playerState ? (
        <DiscardPiles
          piles={playerState.playerDiscardPileDtos.map((x) => x.cards)}
        />
      ) : (
        <div>discard</div>
      )}

      {playerState ? (
        <Hand cards={playerState.playerHandDto.cards} />
      ) : (
        <div>hand</div>
      )}
    </div>
  )
}
