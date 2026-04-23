import { useContext } from "react"
import { Card, CardValue } from "./card"
import { MoveContext } from "@/contexts/move-context"
import { Tooltip } from "./retroui/Tooltip"
import { cardWidth } from "@/lib/utils"

type Props = {
  topCard: CardValue
  size: number
}

export function StockPile({ topCard, size }: Props) {
  const { stockPile, handleStockPile } = useContext(MoveContext)
  return (
    <Tooltip>
      <Tooltip.Trigger>
        <div className={`relative aspect-2.5/3.5 ${cardWidth}`}>
          {size > 1 && (
            <div className="absolute inset-0" style={{ zIndex: 0 }}>
              <Card value={0} flipped />
            </div>
          )}
          <div className="absolute">
            <Card
              value={topCard}
              onClick={() => handleStockPile(topCard)}
              selected={stockPile.active}
            />
          </div>
        </div>
      </Tooltip.Trigger>
      <Tooltip.Content>{size}</Tooltip.Content>
    </Tooltip>
  )
}
