"use client"

import { BuildPiles } from "@/components/build-piles"
import { DrawPile } from "@/components/draw-pile"
import { Player } from "@/components/player"
import { TurnAlert } from "@/components/turn-alert"
import { WinnerDialog } from "@/components/winner-dialog"
import { MoveProvider } from "@/contexts/move-context"
import { getGameState, getPlayerState } from "@/lib/api"
import { GameState, PlayerState } from "@/lib/types"
import { useEffect, useState } from "react"

export function GameClient({
  gameId,
  initialGameState,
}: {
  gameId: string
  initialGameState: GameState
}) {
  const [gameState, setGameState] = useState<GameState | null>(initialGameState)
  const [playerState, setPlayerState] = useState<PlayerState | null>(null)

  const [winnerDismissed, setWinnerDismissed] = useState(false)

  useEffect(() => {
    getGameState(gameId).then(setGameState).catch(console.error)
    getPlayerState(gameId, 0).then(setPlayerState).catch(console.error)

    const interval = setInterval(() => {
      getGameState(gameId).then(setGameState).catch(console.error)
      getPlayerState(gameId, 0).then(setPlayerState).catch(console.error)
    }, 2000)

    return () => clearInterval(interval)
  }, [])

  if (!gameState || !playerState)
    return (
      <div className="flex h-screen w-full items-center justify-center text-5xl">
        Loading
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
