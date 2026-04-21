"use client"

import { useContext } from "react"
import { Card, type CardValue } from "./card"
import { EmptyPile } from "./empty-pile"
import { Tooltip } from "./retroui/Tooltip"
import { MoveContext } from "@/contexts/move-context"

type Props = {
  topCard: CardValue | null
  pileSize: number
  index: number
}

export function BuildPile({ topCard, pileSize, index }: Props) {
  const {
    playHandCard,
    handCard,
    playStockCard,
    stockPile,
    discardPile,
    playDiscardCard,
  } = useContext(MoveContext)

  async function handlePlay(buildPileIndex: number) {
    if (handCard != null) {
      await playHandCard(buildPileIndex)
      return
    }
    if (stockPile.active) {
      await playStockCard(buildPileIndex)
      return
    }
    if (discardPile != null) {
      await playDiscardCard(buildPileIndex)
    }
  }

  return (
    <Tooltip>
      <Tooltip.Trigger>
        {topCard === null ? (
          <EmptyPile onClick={() => handlePlay(index)} />
        ) : (
          <Card value={topCard} onClick={() => handlePlay(index)} />
        )}
      </Tooltip.Trigger>
      <Tooltip.Content>{pileSize}</Tooltip.Content>
    </Tooltip>
  )
}
