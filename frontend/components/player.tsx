import { cn } from "@/lib/utils"
import { DiscardPiles } from "./discard-piles"
import { EmptyPile } from "./empty-pile"
import { Hand } from "./hand"
import { StockPile } from "./stock-pile"

type Props = {
  discardPiles: number[][]
  stockPile: {
    topCard: number
    size: number
  }
  hand: {
    cards?: number[]
    size: number
  }
  rotateDeg?: number
}

export function Player({ discardPiles, stockPile, hand, rotateDeg }: Props) {
  return (
    <div
      className="flex flex-col gap-6 md:gap-10 lg:gap-20"
      style={{ rotate: rotateDeg ? `${rotateDeg}deg` : undefined }}
    >
      <div className="flex items-center gap-4 md:gap-20 lg:gap-24">
        <DiscardPiles piles={discardPiles} />
        {stockPile.topCard ? <StockPile {...stockPile} /> : <EmptyPile />}
      </div>
      <Hand {...hand} />
    </div>
  )
}
