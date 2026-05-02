"use client"

import * as api from "@/lib/api"
import { createContext, ReactNode, useState } from "react"
import { toast } from "sonner"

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

function friendlyMoveError(err: unknown): string {
  const code = err instanceof Error ? err.message : String(err)
  if (code === "InvalidMove") return "That move isn't valid."
  if (code === "InvalidCard") return "That card can't be played there."
  return "Something went wrong. Try again."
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
    try {
      await api.playHandCard(gameId, buildPileIndex, handCard.value)
      setHandCard(null)
    } catch (e) {
      console.error(e)
      toast.error(friendlyMoveError(e))
    }
  }

  async function playStockCard(buildPileIndex: number) {
    if (!stockPile.active) return
    try {
      await api.playStockCard(gameId, buildPileIndex)
      setStockPile({ active: false, topCard: null })
    } catch (e) {
      console.error(e)
      toast.error(friendlyMoveError(e))
    }
  }

  async function playDiscardCard(buildPileIndex: number) {
    if (discardPile == null) return
    try {
      await api.playDiscardCard(gameId, buildPileIndex, discardPile.index)
      setDiscardPile(null)
    } catch (e) {
      console.error(e)
      toast.error(friendlyMoveError(e))
    }
  }

  async function discardCard(discardPileIndex: number) {
    if (handCard == null) return
    try {
      await api.discardCard(gameId, handCard.value, discardPileIndex)
      setHandCard(null)
    } catch (e) {
      console.error(e)
      toast.error(friendlyMoveError(e))
    }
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
