"use client"

import * as api from "@/lib/api"
import { createContext, ReactNode, useState } from "react"

const PLAYER_INDEX = 0

type MoveContext = {
  handCard: { index: number; value: number } | null
  discardPile: { index: number; topCard: number } | null
  stockPile:
    | { active: true; topCard: number }
    | { active: false; topCard: null }
  validBuildPileIndices: Set<number>
  handleHandCard: (index: number, value: number) => void
  handleStockPile: (topCard: number) => void
  handleDiscardPile: (index: number, topCard: number) => void
  playHandCard: (buildPileIndex: number) => Promise<void>
  playStockCard: (buildPileIndex: number) => Promise<void>
  playDiscardCard: (buildPileIndex: number) => Promise<void>
  discardCard: (discardPileIndex: number) => Promise<void>
}

const defaultContext: MoveContext = {
  discardPile: null,
  handCard: null,
  stockPile: { active: false, topCard: null },
  validBuildPileIndices: new Set<number>(),
  handleDiscardPile: () => undefined,
  handleHandCard: () => undefined,
  handleStockPile: () => undefined,
  playHandCard: async () => undefined,
  playStockCard: async () => undefined,
  playDiscardCard: async () => undefined,
  discardCard: async () => undefined,
}

export const MoveContext = createContext<MoveContext>(defaultContext)

type Props = {
  children: ReactNode
  gameId: string
  buildPileSizes: number[]
  freezeContext?: boolean
}

function getValidBuildPileIndices(
  cardValue: number,
  buildPileSizes: number[]
): Set<number> {
  return new Set(
    buildPileSizes
      .map((size, i) => ({ size, i }))
      .filter(
        ({ size }) =>
          size !== 12 && (cardValue === -1 || cardValue - size === 1)
      )
      .map(({ i }) => i)
  )
}

export function MoveProvider({
  children,
  gameId,
  buildPileSizes,
  freezeContext,
}: Props) {
  const [handCard, setHandCard] = useState<{
    index: number
    value: number
  } | null>(null)
  const [discardPile, setDiscardPile] = useState<{
    index: number
    topCard: number
  } | null>(null)
  const [stockPile, setStockPile] = useState<
    { active: true; topCard: number } | { active: false; topCard: null }
  >({ active: false, topCard: null })

  const selectedValue =
    handCard?.value ?? discardPile?.topCard ?? stockPile.topCard
  const validBuildPileIndices =
    selectedValue != null
      ? getValidBuildPileIndices(selectedValue, buildPileSizes)
      : new Set<number>()

  function handleHandCard(index: number, value: number): void {
    setHandCard((curr) => (curr?.index === index ? null : { index, value }))
    setDiscardPile(null)
    setStockPile({ active: false, topCard: null })
  }

  function handleStockPile(topCard: number): void {
    setStockPile((curr) =>
      curr.active ? { active: false, topCard: null } : { active: true, topCard }
    )
    setHandCard(null)
    setDiscardPile(null)
  }

  function handleDiscardPile(index: number, topCard: number): void {
    setDiscardPile((curr) =>
      curr?.index === index ? null : { index, topCard }
    )
    setHandCard(null)
    setStockPile({ active: false, topCard: null })
  }

  async function playHandCard(buildPileIndex: number) {
    if (handCard == null) return
    await api.playHandCard(gameId, PLAYER_INDEX, buildPileIndex, handCard.value)
    setHandCard(null)
  }

  async function playStockCard(buildPileIndex: number) {
    if (!stockPile.active) return
    await api.playStockCard(gameId, PLAYER_INDEX, buildPileIndex)
    setStockPile({ active: false, topCard: null })
  }

  async function playDiscardCard(buildPileIndex: number) {
    if (discardPile == null) return
    await api.playDiscardCard(
      gameId,
      PLAYER_INDEX,
      buildPileIndex,
      discardPile.index
    )
    setDiscardPile(null)
  }

  async function discardCard(discardPileIndex: number) {
    if (handCard == null) return
    await api.discardCard(
      gameId,
      PLAYER_INDEX,
      handCard.value,
      discardPileIndex
    )
    setHandCard(null)
  }

  return (
    <MoveContext.Provider
      value={
        freezeContext
          ? defaultContext
          : {
              discardPile,
              handCard,
              stockPile,
              validBuildPileIndices,
              handleDiscardPile,
              handleHandCard,
              handleStockPile,
              playHandCard,
              playStockCard,
              playDiscardCard,
              discardCard,
            }
      }
    >
      {children}
    </MoveContext.Provider>
  )
}
