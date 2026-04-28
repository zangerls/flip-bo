import z from "zod"

const cardSchema = z.union([z.literal(-1), z.int().min(1).max(12)])

export const gameStateSchema = z.object({
  winnerIndex: z.int().nonnegative().nullable(),
  playerTurnIndex: z.int().nonnegative(),
  playerDtos: z.array(
    z.object({
      handSize: z.int().min(0).max(5),
      name: z.string(),
      stockPileSize: z.int().nonnegative(),
      stockPileTopCard: cardSchema.nullable(),
      discardPileDtos: z
        .array(z.object({ topCard: cardSchema.nullable() }))
        .length(4),
    })
  ),
  buildPileDtos: z
    .array(
      z.object({ size: z.int().nonnegative(), topCard: cardSchema.nullable() })
    )
    .length(4),
})

export const playerStateSchema = z.object({
  name: z.string(),
  yourTurn: z.boolean(),
  seatIndex: z.int().nonnegative(),
  stockPileTopCard: cardSchema.nullable(),
  stockPileSize: z.int().nonnegative(),
  playerHandDto: z.object({ cards: z.array(cardSchema) }),
  playerDiscardPileDtos: z.array(
    z.object({ topCard: cardSchema.nullable(), cards: z.array(cardSchema) })
  ),
})

export type GameState = z.infer<typeof gameStateSchema>
export type PlayerState = z.infer<typeof playerStateSchema>
