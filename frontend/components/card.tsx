"use client"

import { cn } from "@/lib/utils"
import { MouseEventHandler } from "react"

export type CardValue = number

type Props = {
  value: CardValue
  flipped?: boolean
  selected?: boolean
  onClick?: MouseEventHandler<HTMLDivElement> | undefined
}

function getColor(value: Props["value"]): string {
  if (value === -1) return "bg-amber-400"
  if (value < 5) return "bg-cyan-400"
  if (value < 9) return "bg-emerald-400"
  return "bg-rose-400"
}

export function Card({ value, flipped, selected, onClick }: Props) {
  return (
    <div
      onClick={onClick}
      className={cn(
        flipped ? "bg-foreground" : `${getColor(value)}`,
        selected ? "-translate-y-3" : "",
        "flex aspect-2.5/3.5 w-20 flex-col items-center justify-between rounded-md border p-1 text-white shadow-md transition-all hover:shadow-none"
      )}
    >
      {flipped ? (
        <>
          <div />
          <div>back</div>
          <div />
        </>
      ) : (
        <>
          <div className="self-start">{value}</div>
          <div className="text-5xl font-bold">{value === -1 ? "*" : value}</div>
          <div className="rotate-180 self-end">{value}</div>
        </>
      )}
    </div>
  )
}
