"use client"

import { Card, type CardValue } from "./card"
import { EmptyPile } from "./empty-pile"

type Props = {
  cards: CardValue[]
}

export function BuildPile({ cards }: Props) {
  const topCard = cards.at(-1)

  if (topCard === undefined) return <EmptyPile />
  return <Card value={topCard} />
}
