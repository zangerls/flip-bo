import { Button } from "@/components/retroui/Button"
import { RadioGroup } from "@/components/retroui/Radio"
import { redirect } from "next/navigation"

export default function Page() {
  async function getGame(formData: FormData) {
    "use server"

    const playerCount = +formData.get("playerCount")!
    const stockPileSize = +formData.get("stockPileSize")!

    const res = await fetch("http://localhost:5022/games", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        stockPileSize,
        names: new Array(playerCount)
          .fill(undefined)
          .map((_, i) => `Player ${i + 1}`),
      }),
    })

    if (!res.ok) {
      console.error(res.status)
      return
    }

    const data = await res.json()
    const id = data.id
    redirect(`/games/${id}?player=0`)
  }

  return (
    <form action={getGame}>
      <div className="flex h-screen w-full flex-col items-center justify-center gap-4">
        <RadioGroup name="playerCount" defaultValue="2">
          {new Array(4).fill(undefined).map((_, i) => (
            <div key={i} className="flex items-center space-x-2">
              <RadioGroup.Item id={`p${i + 1}`} value={(i + 1).toString()} />
              <label htmlFor="p1">{`${i + 1} players`}</label>
            </div>
          ))}
        </RadioGroup>
        <RadioGroup name="stockPileSize" defaultValue="20">
          {new Array(4).fill(undefined).map((_, i) => (
            <div key={i} className="flex items-center space-x-2">
              <RadioGroup.Item
                id={`p${i * 5 + 5}`}
                value={(i * 5 + 5).toString()}
              />
              <label htmlFor="p1">{`${i * 5 + 5} cards`}</label>
            </div>
          ))}
        </RadioGroup>
        <Button type="submit">Start a new game</Button>
      </div>
    </form>
  )
}
