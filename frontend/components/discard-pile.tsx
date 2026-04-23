"use client"

import { useContext, useState } from "react"
import { Card, type CardValue } from "./card"
import { EmptyPile } from "./empty-pile"
import { MoveContext } from "@/contexts/move-context"
import { cardWidth } from "@/lib/utils"

type Props = {
  cards: CardValue[]
  onHoverChange?: (hovered: boolean) => void
  pileIndex: number
}

const VISIBLE_CARDS = 5

export function DiscardPile({ cards, onHoverChange, pileIndex }: Props) {
  const { discardPile, handleDiscardPile, handCard, discardCard } =
    useContext(MoveContext)
  const [hovered, setHovered] = useState(false)

  const topCard = cards.at(-1)

  async function handleDiscard(): Promise<void> {
    if (handCard == null) return
    await discardCard(pileIndex)
  }

  if (cards.length === 0)
    return (
      <EmptyPile onClick={handleDiscard} canCardBePlayedOnTop={!!handCard} />
    )

  const cardsToReveal =
    cards.length > VISIBLE_CARDS
      ? cards.slice(cards.length - VISIBLE_CARDS)
      : cards
  return (
    <div
      className={`relative aspect-2.5/3.5 ${cardWidth}`}
      onMouseEnter={() => {
        setHovered(true)
        onHoverChange?.(true)
      }}
      onMouseLeave={() => {
        setHovered(false)
        onHoverChange?.(false)
      }}
    >
      {cardsToReveal.map((value, i) => {
        const offset = hovered ? (i - (cardsToReveal.length - 1)) * 18 : 0
        return (
          <div
            key={i}
            className="absolute inset-0 transition-transform duration-200"
            style={{ zIndex: i, transform: `translateX(${offset}px)` }}
          >
            <Card
              value={value}
              onClick={() => {
                if (handCard != null) {
                  handleDiscard()
                } else {
                  topCard ? handleDiscardPile(pileIndex, topCard) : undefined
                }
              }}
              selected={
                i === cardsToReveal.length - 1 &&
                pileIndex === discardPile?.index
              }
              canCardBePlayedOnTop={!!handCard}
            />
          </div>
        )
      })}
    </div>
  )
}
