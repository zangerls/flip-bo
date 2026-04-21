import { Card } from "./card"
import { Tooltip } from "./retroui/Tooltip"

export function DrawPile() {
  return (
    <Tooltip>
      <Tooltip.Trigger>
        <Card value={0} flipped />
      </Tooltip.Trigger>
      <Tooltip.Content>Draw Pile</Tooltip.Content>
    </Tooltip>
  )
}
