"use client"

import { BuildPile } from "@/components/build-pile"
import { DiscardPiles } from "@/components/discard-piles"
import { DrawPile } from "@/components/draw-pile"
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
    </MoveProvider>
  )
}
