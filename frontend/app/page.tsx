"use client"

import { Button } from "@/components/retroui/Button"
import { RadioGroup } from "@/components/retroui/Radio"
import { createGame, joinGame } from "@/lib/api"
import { getMe, setName } from "@/lib/me"
import { useRouter } from "next/navigation"
import { ReactNode, useEffect, useState } from "react"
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
    <div className="mx-auto flex min-h-screen w-full max-w-5xl flex-col gap-12 px-6 py-12">
      <header className="flex flex-col items-center gap-4 text-center">
        <div className="flex items-center gap-3">
          <span className="rotate-[-6deg] border-2 border-black bg-cyan-200 px-3 py-1 text-2xl font-bold shadow-md">
            flip
          </span>
          <span className="rotate-[4deg] border-2 border-black bg-rose-200 px-3 py-1 text-2xl font-bold shadow-md">
            bo
          </span>
        </div>
        <h1 className="text-5xl font-bold tracking-tight md:text-7xl">
          Skip-Bo with friends.
        </h1>
        <p className="max-w-xl text-lg text-foreground/80">
          Create a room, share the code and race to empty your stock pile. No
          downloads, accounts, payment or ads.
        </p>
      </header>

      <section className="flex flex-col items-center gap-2">
        <h2 className="text-xl">Your name</h2>
        <input
          value={name}
          onChange={(e) => setNameState(e.target.value)}
          maxLength={20}
          placeholder="Player-XXXX"
          className="w-56 border-2 border-black bg-white px-3 py-2 text-center font-mono text-lg shadow-md"
        />
      </section>

      <section className="grid grid-cols-1 gap-6 md:grid-cols-2">
        <div className="flex flex-col items-center justify-between gap-4 border-2 border-black bg-emerald-200 p-8 shadow-lg">
          <h2 className="text-2xl font-bold">Create a new game</h2>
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

        <div className="flex flex-col items-center justify-between gap-4 border-2 border-black bg-amber-200 p-8 shadow-lg">
          <h2 className="text-2xl font-bold">Join with a code</h2>
          <p className="text-center text-sm text-foreground/70">
            Got a 4-letter code from a friend? Drop it in.
          </p>
          <input
            value={code}
            onChange={(e) => setCode(e.target.value.toUpperCase())}
            maxLength={4}
            placeholder="ABCD"
            className="w-40 border-2 border-black bg-white px-3 py-2 text-center font-mono text-2xl tracking-widest uppercase shadow-md"
          />
          <Button onClick={onJoin} disabled={busy || code.length !== 4}>
            Join game
          </Button>
        </div>
      </section>

      <section className="grid grid-cols-1 gap-4 md:grid-cols-3">
        <Feature index={1} color="bg-cyan-200" title="Create a room">
          Pick player count and stock pile size. Get a 4-letter code.
        </Feature>
        <Feature index={2} color="bg-violet-200" title="Share the code">
          Send it to a friend. They join from any browser, any device.
        </Feature>
        <Feature index={3} color="bg-rose-200" title="Empty your pile">
          Build sequences from 1 to 12. First to clear their stock pile wins.
        </Feature>
      </section>

      <footer className="mt-auto pt-6 text-center font-mono text-xs text-foreground/60">
        flipbo • play skip-bo online
      </footer>
    </div>
  )
}

function Feature({
  index,
  color,
  title,
  children,
}: {
  index: number
  color: string
  title: string
  children: ReactNode
}) {
  return (
    <div className="flex flex-col gap-2 border-2 border-black bg-white p-5 shadow-md">
      <div
        className={`flex h-9 w-9 items-center justify-center border-2 border-black font-bold ${color}`}
      >
        {index}
      </div>
      <h3 className="text-lg font-bold">{title}</h3>
      <p className="text-sm text-foreground/70">{children}</p>
    </div>
  )
}
