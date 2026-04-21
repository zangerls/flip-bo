"use client"

import { BuildPiles } from "@/components/build-piles"
import { DiscardPiles } from "@/components/discard-piles"
import { DrawPile } from "@/components/draw-pile"
import { Player } from "@/components/player"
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
      <MoveProvider
        buildPileSizes={gameState.buildPileDtos.map((bp) => bp.size)}
        freezeContext={gameState.winnerIndex !== null}
      >
        <Player
          discardPiles={gameState.playerDtos[1].discardPileDtos.map((dp) =>
            dp.topCard ? [dp.topCard] : []
          )}
          hand={{ size: gameState.playerDtos[1].handSize }}
          stockPile={{
            size: gameState.playerDtos[1].stockPileSize,
            topCard: gameState.playerDtos[1].stockPileTopCard!,
          }}
          rotateDeg={180}
        />
      </MoveProvider>

      <MoveProvider
        buildPileSizes={gameState.buildPileDtos.map((bp) => bp.size)}
        freezeContext={gameState.winnerIndex !== null}
      >
        <div className="flex gap-20">
          <DrawPile />
          <BuildPiles piles={gameState.buildPileDtos} />
        </div>

        <Player
          discardPiles={playerState.playerDiscardPileDtos.map((x) => x.cards)}
          stockPile={{
            size: playerState.stockPileSize,
            topCard: playerState.stockPileTopCard!,
          }}
          hand={{
            cards: playerState.playerHandDto.cards,
            size: playerState.playerHandDto.cards.length,
          }}
        />
      </MoveProvider>
      </div>
  )
}
