"use client"

import { cn, cardWidth } from "@/lib/utils"
import { MouseEventHandler } from "react"

type Props = {
  onClick?: MouseEventHandler<HTMLDivElement> | undefined
  canCardBePlayedOnTop?: boolean
}

export function EmptyPile({ onClick, canCardBePlayedOnTop }: Props) {
  return (
    <div
      onClick={onClick}
      className={cn(
        canCardBePlayedOnTop ? "shadow-md shadow-primary" : "",
        `flex aspect-2.5/3.5 ${cardWidth} flex-col items-center justify-between rounded-md border border-dashed transition-all`
      )}
    ></div>
  )
}
