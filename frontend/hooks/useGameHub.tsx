"use client"

import * as signalR from "@microsoft/signalr"
import { GameState, PlayerState } from "@/lib/types"
import { getGameState, getPlayerState } from "@/lib/api"
import { useEffect, useState } from "react"

export function useGameHub(
  gameId: string,
  playerIndex: number
): { gameState: GameState | null; playerState: PlayerState | null } {
  const [gameState, setGameState] = useState<GameState | null>(null)
  const [playerState, setPlayerState] = useState<PlayerState | null>(null)

  useEffect(() => {
    const conn = new signalR.HubConnectionBuilder()
      .withUrl("http://localhost:5022/hubs/game")
      .withAutomaticReconnect()
      .build()

    conn.on("GameStateChanged", (state: GameState) => setGameState(state))
    conn.on("PlayerStateChanged", (state: PlayerState) => setPlayerState(state))

    let active = true
    conn
      .start()
      .catch(() => {})
      .then(async () => {
        if (!active) return

        await conn.invoke("JoinGame", gameId, playerIndex)

        const [gs, ps] = await Promise.all([
          getGameState(gameId),
          getPlayerState(gameId, playerIndex),
        ])

        if (active) {
          setGameState(gs)
          setPlayerState(ps)
        }
      })

    return () => {
      active = false
      conn.stop()
    }
  }, [gameId, playerIndex])

  return { gameState, playerState }
}
