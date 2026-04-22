"use client"

import { MouseEventHandler } from "react"

type Props = {
  onClick?: MouseEventHandler<HTMLDivElement> | undefined
}

export function EmptyPile({ onClick }: Props) {
  return (
    <div
      onClick={onClick}
      className="flex aspect-2.5/3.5 w-24 flex-col items-center justify-between rounded-md border border-dashed"
    ></div>
  )
}
