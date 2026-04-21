"use client"

import { useState } from "react"
import { Card, type CardValue } from "./card"
import { EmptyPile } from "./empty-pile"

type Props = {
  cards: CardValue[]
  onHoverChange?: (hovered: boolean) => void
}

export function DiscardPile({ cards, onHoverChange }: Props) {
  const [hovered, setHovered] = useState(false)

  if (cards.length === 0) return <EmptyPile />

  return (
    <div
      className="relative aspect-2.5/3.5 w-20"
      onMouseEnter={() => {
        setHovered(true)
        onHoverChange?.(true)
      }}
      onMouseLeave={() => {
        setHovered(false)
        onHoverChange?.(false)
      }}
    >
      {cards.map((value, i) => {
        const offset = hovered ? (i - (cards.length - 1)) * 18 : 0
        return (
          <div
            key={i}
            className="absolute inset-0 transition-transform duration-200"
            style={{ zIndex: i, transform: `translateX(${offset}px)` }}
          >
            <Card value={value} />
          </div>
        )
      })}
    </div>
  )
}
