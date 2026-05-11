import { useContext } from "react"
import { Card, type CardValue } from "./card"
import { MoveContext } from "@/contexts/move-context"

type Props = {
  cards?: CardValue[]
  size: number
}

export function Hand({ cards, size }: Props) {
  const { handCard, handleHandCard } = useContext(MoveContext)

  let anonymized = false
  if (cards === undefined) {
    cards = new Array(size).fill(undefined).map(() => 0)
    anonymized = true
  }

  return (
    <div className="flex w-full items-center justify-center gap-2 md:gap-4">
      {cards.map((card, i) => (
        <Card
          key={i}
          value={card}
          onClick={anonymized ? undefined : () => handleHandCard(i, card)}
          selected={anonymized ? undefined : handCard?.index === i}
          flipped={anonymized}
        />
      ))}
    </div>
  )
}
