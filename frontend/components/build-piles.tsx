import { BuildPile } from "./build-pile"
import { CardValue } from "./card"

type Props = {
  piles: { topCard: CardValue | null; size: number }[]
}

export function BuildPiles({ piles }: Props) {
  return (
    <div className="flex gap-2 md:gap-4">
      {piles.map(({ topCard, size }, i) => (
        <BuildPile key={i} topCard={topCard} pileSize={size} index={i} />
      ))}
    </div>
  )
}
