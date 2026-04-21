import { Card, type CardValue } from "./card"

type Props = {
  cards: CardValue[]
}

export function Hand({ cards }: Props) {
  async function PlayHandCard(card: number, buildPileIndex: number) {
    const res = await fetch(`/players/${0}/play/hand`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        buildPileIndex: buildPileIndex,
        cardValue: card,
      }),
    })

    if (!res.ok) {
      console.error(res.status)
    }
  }

  return (
    <div className="flex w-full items-center justify-center gap-4">
      {cards.map((card, i) => (
        <Card key={i} value={card} />
      ))}
    </div>
  )
}
