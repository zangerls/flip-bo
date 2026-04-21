"use client"

import { BuildPiles } from "@/components/build-piles"
import { DiscardPiles } from "@/components/discard-piles"
import { DrawPile } from "@/components/draw-pile"
import { EmptyPile } from "@/components/empty-pile"
import { Hand } from "@/components/hand"
import { StockPile } from "@/components/stock-pile"
import { MoveProvider } from "@/contexts/move-context"
import { getGameState, getPlayerState } from "@/lib/api"
import { GameState, PlayerState } from "@/lib/types"
import { useEffect, useState } from "react"

export default function Page() {
  const [gameState, setGameState] = useState<GameState | null>(null)
  const [playerState, setPlayerState] = useState<PlayerState | null>(null)

  useEffect(() => {
    getGameState().then(setGameState).catch(console.error)
    getPlayerState(0).then(setPlayerState).catch(console.error)
  }, [])

  if (!gameState || !playerState)
    return (
      <div className="flex h-screen w-full items-center justify-center text-5xl">
        Loading
      </div>
    )

  return (
    <MoveProvider buildPileSizes={gameState.buildPileDtos.map((bp) => bp.size)}>
      <div className="flex h-screen w-full flex-col items-center justify-evenly gap-8">
        <div>Opponent</div>

        <div className="flex gap-20">
          <DrawPile />
          <BuildPiles piles={gameState.buildPileDtos} />
        </div>

        <div className="flex flex-col gap-10">
          <div className="flex items-center gap-20">
            <DiscardPiles
              piles={playerState.playerDiscardPileDtos.map((x) => x.cards)}
            />
            {playerState.stockPileTopCard ? (
              <StockPile
                topCard={playerState.stockPileTopCard}
                size={playerState.stockPileSize}
              />
            ) : (
              <EmptyPile />
            )}
          </div>
          <Hand cards={playerState.playerHandDto.cards} />
        </div>
      </div>
    </MoveProvider>
  )
}
