"use client"

import { Button } from "@/components/retroui/Button"
import { RadioGroup } from "@/components/retroui/Radio"
import { createGame, joinGame } from "@/lib/api"
import { getMe, setName } from "@/lib/me"
import { useRouter } from "next/navigation"
import { useEffect, useState } from "react"
import { toast } from "sonner"

export default function Page() {
  const router = useRouter()
  const [playerCount, setPlayerCount] = useState<number>(2)
  const [stockPileSize, setStockPileSize] = useState<number>(20)
  const [code, setCode] = useState<string>("")
  const [name, setNameState] = useState<string>("")
  const [busy, setBusy] = useState<boolean>(false)

  useEffect(() => {
    getMe()
      .then((me) => setNameState(me.displayName))
      .catch(() => {})
  }, [])

  async function applyName() {
    const trimmed = name.trim()
    if (trimmed.length > 0) await setName(trimmed)
  }

  function friendlyCreateError(err: unknown): string {
    const code = err instanceof Error ? err.message : String(err)
    if (code === "InvalidName") return "That name isn't allowed."
    if (code === "InvalidPlayerCount") return "Invalid player count."
    if (code === "503") return "All rooms full. Try again later."
    return "Could not create game. Try again."
  }

  function friendlyJoinError(err: unknown): string {
    const code = err instanceof Error ? err.message : String(err)
    if (code === "GameNotFound") return "Game not found. Check the code."
    if (code === "GameFull") return "That game is already full."
    return "Could not join. Try again."
  }

  async function onCreate() {
    setBusy(true)
    try {
      await applyName()
      const res = await createGame(playerCount, stockPileSize)
      router.push(`/games/${res.gameId}?code=${res.joinCode}`)
    } catch (e) {
      console.error(e)
      toast.error(friendlyCreateError(e))
    } finally {
      setBusy(false)
    }
  }

  async function onJoin() {
    setBusy(true)
    try {
      await applyName()
      const res = await joinGame(code)
      router.push(`/games/${res.gameId}`)
    } catch (e) {
      console.error(e)
      toast.error(friendlyJoinError(e))
    } finally {
      setBusy(false)
    }
  }

  return (
    <div className="flex h-screen w-full flex-col items-center justify-center gap-8">
      <div className="flex flex-col items-center gap-2">
        <h2 className="text-xl">Your name</h2>
        <input
          value={name}
          onChange={(e) => setNameState(e.target.value)}
          maxLength={20}
          placeholder="Player-XXXX"
          className="w-48 border-2 border-black bg-white px-3 py-2 text-center font-mono text-lg"
        />
      </div>

      <div className="grid grid-cols-1 gap-4 md:grid-cols-2">
        <div className="flex flex-col items-center justify-between gap-4 rounded-md border-2 p-8 transition-all hover:shadow-lg">
          <h2 className="text-xl">Create a new game</h2>
          <RadioGroup
            name="playerCount"
            value={playerCount.toString()}
            onValueChange={(value) => setPlayerCount(+value)}
          >
            {new Array(1).fill(undefined).map((_, i) => (
              <div key={i} className="flex items-center space-x-2">
                <RadioGroup.Item id={`p${i + 2}`} value={(i + 2).toString()} />
                <label htmlFor={`p${i + 2}`}>{`${i + 2} players`}</label>
              </div>
            ))}
          </RadioGroup>
          <RadioGroup
            name="stockPileSize"
            value={stockPileSize.toString()}
            onValueChange={(value) => setStockPileSize(+value)}
          >
            {new Array(4).fill(undefined).map((_, i) => (
              <div key={i} className="flex items-center space-x-2">
                <RadioGroup.Item
                  id={`s${i * 5 + 5}`}
                  value={(i * 5 + 5).toString()}
                />
                <label htmlFor={`s${i * 5 + 5}`}>{`${i * 5 + 5} cards`}</label>
              </div>
            ))}
          </RadioGroup>
          <Button onClick={onCreate} disabled={busy}>
            Start a new game
          </Button>
        </div>

        <div className="flex flex-col items-center justify-between gap-2 rounded-md border-2 p-8 transition-all hover:shadow-lg">
          <h2 className="text-xl">Join with a code</h2>
          <input
            value={code}
            onChange={(e) => setCode(e.target.value.toUpperCase())}
            maxLength={4}
            placeholder="ABCD"
            className="w-36 border-2 border-black bg-white px-3 py-2 text-center font-mono text-2xl tracking-widest uppercase focus:shadow-md"
          />
          <Button onClick={onJoin} disabled={busy || code.length !== 4}>
            Join game
          </Button>
        </div>
      </div>
    </div>
  )
}
