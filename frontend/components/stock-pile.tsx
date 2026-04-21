import { Card, CardValue } from "./card"

type Props = {
  topCard: CardValue
}

export function StockPile({ topCard }: Props) {
  return <Card value={topCard} />
}
