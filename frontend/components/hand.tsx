import { useContext } from "react"
import { Card, type CardValue } from "./card"
import { MoveContext } from "@/contexts/move-context"

type Props = {
  cards: CardValue[]
}

export function Hand({ cards }: Props) {
  const { handCard, handleHandCard } = useContext(MoveContext)

  return (
    <div className="flex w-full items-center justify-center gap-4">
      {cards.map((card, i) => (
        <Card
          key={i}
          value={card}
          onClick={() => handleHandCard(i, card)}
          selected={handCard?.index === i}
        />
      ))}
    </div>
  )
}
