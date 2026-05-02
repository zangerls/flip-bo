"use client"

import * as signalR from "@microsoft/signalr"
import { GameState, PlayerState } from "@/lib/types"
import { getGameState, getMyPlayerState } from "@/lib/api"
import { useEffect, useState } from "react"
import { toast } from "sonner"

const BASE_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5022"

export function useGameHub(gameId: string): {
  gameState: GameState | null
  playerState: PlayerState | null
} {
  const [gameState, setGameState] = useState<GameState | null>(null)
  const [playerState, setPlayerState] = useState<PlayerState | null>(null)

  useEffect(() => {
    const conn = new signalR.HubConnectionBuilder()
      .withUrl(`${BASE_URL}/hubs/game`, { withCredentials: true })
      .withAutomaticReconnect()
      .build()

    conn.on("GameStateChanged", (state: GameState) => setGameState(state))
    conn.on("PlayerStateChanged", (state: PlayerState) => setPlayerState(state))

    let active = true
    conn
      .start()
      .then(async () => {
        if (!active) return
        try {
          await conn.invoke("JoinGame", gameId)
          const [gs, ps] = await Promise.all([
            getGameState(gameId),
            getMyPlayerState(gameId),
          ])
          if (active) {
            setGameState(gs)
            setPlayerState(ps)
          }
        } catch (e) {
          console.error(e)
          if (active) toast.error("Could not connect to the game.")
        }
      })
      .catch((e) => {
        console.error(e)
        if (active) {
          toast.error("Could not connect to the game.")
        }
      })

    return () => {
      active = false
      conn.stop()
    }
  }, [gameId])

  return { gameState, playerState }
}
