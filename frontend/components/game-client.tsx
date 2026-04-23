"use client"

import { BuildPiles } from "@/components/build-piles"
import { DrawPile } from "@/components/draw-pile"
import { Player } from "@/components/player"
import { TurnAlert } from "@/components/turn-alert"
import { WinnerDialog } from "@/components/winner-dialog"
import { MoveProvider } from "@/contexts/move-context"
import { useGameHub } from "@/hooks/useGameHub"
import { GameState } from "@/lib/types"
import { useState } from "react"
import { Loader } from "./retroui/Loader"

export function GameClient({
  gameId,
}: {
  gameId: string
  initialGameState: GameState
}) {
  const { gameState, playerState } = useGameHub(gameId, 0)

  const [winnerDismissed, setWinnerDismissed] = useState(false)

  if (!gameState || !playerState)
    return (
      <div className="flex h-screen w-full items-center justify-center text-5xl">
        <Loader size="lg" />
      </div>
    )

  return (
    <div className="flex h-screen w-full flex-col items-center justify-evenly gap-8">
      <TurnAlert
        playerName={
          gameState.playerDtos.at(gameState.playerTurnIndex)?.name || "Unknown"
        }
      />

      <WinnerDialog
        winnerName={gameState.playerDtos.at(gameState.winnerIndex ?? -1)?.name}
        opened={gameState.winnerIndex !== null && !winnerDismissed}
        onClose={() => setWinnerDismissed(true)}
      />

      {gameState.playerDtos.length > 1 && (
        <MoveProvider
          gameId={gameId}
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
      )}

      <MoveProvider
        gameId={gameId}
        buildPileSizes={gameState.buildPileDtos.map((bp) => bp.size)}
        freezeContext={
          gameState.winnerIndex !== null || gameState.playerTurnIndex !== 0
        }
      >
        <div className="flex gap-12 md:gap-20 lg:gap-24">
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
