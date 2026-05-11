"use client"

import { useState } from "react"
import { DiscardPile } from "./discard-pile"
import type { CardValue } from "./card"

type Props = {
  piles: CardValue[][]
}

export function DiscardPiles({ piles }: Props) {
  const [hoveredIndex, setHoveredIndex] = useState<number | null>(null)

  return (
    <div className="flex gap-2 md:gap-4">
      {piles.map((cards, i) => {
        const fanExtent =
          hoveredIndex !== null ? (piles[hoveredIndex].length - 1) * 18 : 0
        // Shift piles to the left of the hovered pile out of the way
        const shift = hoveredIndex !== null && i < hoveredIndex ? -fanExtent : 0
        return (
          <div
            key={i}
            className="transition-transform duration-200"
            style={{ transform: `translateX(${shift}px)` }}
          >
            <DiscardPile
              cards={cards}
              onHoverChange={(h) => setHoveredIndex(h ? i : null)}
              pileIndex={i}
            />
          </div>
        )
      })}
    </div>
  )
}
