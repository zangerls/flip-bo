"use client"

import { useContext } from "react"
import { AnimatePresence, motion } from "motion/react"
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
    validBuildPileIndices,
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
        <AnimatePresence mode="wait">
          {topCard === null ? (
            <motion.div
              key="empty"
              initial={{ opacity: 0, scale: 0.8 }}
              animate={{ opacity: 1, scale: 1 }}
              exit={{ opacity: 0, scale: 0.8 }}
              transition={{ duration: 0.2 }}
            >
              <EmptyPile
                onClick={() => handlePlay(index)}
                canCardBePlayedOnTop={validBuildPileIndices.has(index)}
              />
            </motion.div>
          ) : (
            <motion.div
              key="card"
              initial={{ opacity: 0, y: -16 }}
              animate={{ opacity: 1, y: 0 }}
              exit={{ opacity: 0, scale: 1.2 }}
              transition={{ duration: 0.2 }}
            >
              <Card
                value={topCard}
                onClick={() => handlePlay(index)}
                canCardBePlayedOnTop={validBuildPileIndices.has(index)}
              />
            </motion.div>
          )}
        </AnimatePresence>
      </Tooltip.Trigger>
      <Tooltip.Content>{pileSize}</Tooltip.Content>
    </Tooltip>
  )
}
