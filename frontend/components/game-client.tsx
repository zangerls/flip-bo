"use client"

import { BuildPiles } from "@/components/build-piles"
import { DrawPile } from "@/components/draw-pile"
import { Player } from "@/components/player"
import { TurnAlert } from "@/components/turn-alert"
import { WinnerDialog } from "@/components/winner-dialog"
import { MoveProvider } from "@/contexts/move-context"
import { useGameHub } from "@/hooks/useGameHub"
import { useState } from "react"
import { Loader } from "./retroui/Loader"

export function GameClient({
  gameId,
  playerIndex,
}: {
  gameId: string
  playerIndex: number
}) {
  const { gameState, playerState } = useGameHub(gameId, playerIndex)

  const opponentIndex = playerIndex === 0 ? 1 : 0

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
        <Player
          discardPiles={gameState.playerDtos[opponentIndex].discardPileDtos.map(
            (dp) => (dp.topCard ? [dp.topCard] : [])
          )}
          hand={{ size: gameState.playerDtos[opponentIndex].handSize }}
          stockPile={{
            size: gameState.playerDtos[opponentIndex].stockPileSize,
            topCard: gameState.playerDtos[opponentIndex].stockPileTopCard!,
          }}
          rotateDeg={180}
        />
      )}

      <MoveProvider
        gameId={gameId}
        buildPileSizes={gameState.buildPileDtos.map((bp) => bp.size)}
        freezeContext={
          gameState.winnerIndex !== null ||
          gameState.playerTurnIndex !== playerIndex
        }
        playerIndex={playerIndex}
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
