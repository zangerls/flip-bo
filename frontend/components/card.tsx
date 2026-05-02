"use client"

import { cn, cardWidth } from "@/lib/utils"
import { MouseEventHandler } from "react"

export type CardValue = number

type Props = {
  value: CardValue
  flipped?: boolean
  selected?: boolean
  onClick?: MouseEventHandler<HTMLDivElement> | undefined
  canCardBePlayedOnTop?: boolean
}

function getColor(value: Props["value"]): string {
  if (value === -1) return "bg-background"
  if (value < 5) return "bg-cyan-200"
  if (value < 9) return "bg-emerald-200"
  return "bg-rose-200"
}

function CornerValues({ value }: { value: string | number }) {
  return (
    <>
      <div className="absolute top-1 left-2 aspect-square rounded-xs text-sm font-bold text-black">
        {value}
      </div>
      <div className="absolute right-2 bottom-1 aspect-square rotate-180 rounded-xs text-sm font-bold text-black">
        {value}
      </div>
    </>
  )
}

function CardValues({ value }: { value: string | number }) {
  return (
    <>
      <CornerValues value={value} />

      <div className="absolute right-[50%] bottom-[50%] z-10 translate-[50%] font-bold text-black sm:text-2xl md:text-3xl lg:text-4xl xl:text-5xl">
        {value}
      </div>
    </>
  )
}

function LowCardDesign({ value }: { value: CardValue }) {
  return (
    <>
      <CardValues value={value} />
      <div className="absolute right-[50%] bottom-[50%] aspect-square w-[60%] translate-[50%] rotate-350 rounded-sm border bg-background" />

      <div className="absolute top-2 right-2 aspect-square w-2.5 rounded-xs bg-black" />
      <div className="absolute bottom-2 left-2 aspect-square w-2.5 rounded-xs bg-black" />
    </>
  )
}

function MidCardDesign({ value }: { value: CardValue }) {
  return (
    <>
      <CardValues value={value} />

      <div className="absolute top-2 right-2 flex items-center gap-0.5">
        {new Array(4).fill(undefined).map((_, i) => (
          <div key={i} className="h-2.5 w-0.5 rounded-xs bg-black" />
        ))}
      </div>
      <div className="absolute bottom-2 left-2 flex items-center gap-0.5">
        {new Array(4).fill(undefined).map((_, i) => (
          <div key={i} className="h-2.5 w-0.5 rounded-xs bg-black" />
        ))}
      </div>

      <div className="absolute right-[50%] bottom-[50%] aspect-square w-[70%] translate-[50%] rounded-full border bg-violet-200" />
      <div className="absolute right-[50%] bottom-[50%] aspect-square w-[55%] translate-[50%] rounded-full border bg-background" />
    </>
  )
}

function HighCardDesign({ value }: { value: CardValue }) {
  return (
    <>
      <CardValues value={value} />

      <div className="absolute top-2 right-2 grid grid-cols-3 grid-rows-3 gap-[2px]">
        {new Array(7).fill(undefined).map((_, i) => (
          <div key={i} className="aspect-square w-[3px] bg-black" />
        ))}
      </div>

      <div className="absolute bottom-2 left-2 grid rotate-180 grid-cols-3 grid-rows-3 gap-[2px]">
        {new Array(7).fill(undefined).map((_, i) => (
          <div key={i} className="aspect-square w-[3px] bg-black" />
        ))}
      </div>

      <div className="absolute right-[50%] bottom-[50%] aspect-square w-[60%] translate-[50%] rotate-45 rounded-md border bg-background sm:w-[70%] md:w-[80%]" />
    </>
  )
}

function WildCardDesign() {
  return (
    <>
      <CornerValues value="W" />
      <div className="absolute right-[50%] bottom-[50%] flex w-[70%] translate-[50%] items-center justify-center border bg-background py-1 text-center text-xs leading-none font-bold text-black uppercase shadow-md lg:text-base xl:text-xl">
        Wild Card
      </div>

      <div className="absolute top-2 right-2 h-2.5 w-2 bg-black [clip-path:polygon(50%_0%,100%_50%,50%_100%,0%_50%)]" />
      <div className="absolute bottom-2 left-2 h-2.5 w-2 bg-black [clip-path:polygon(50%_0%,100%_50%,50%_100%,0%_50%)]" />

      <div className="absolute right-[80%] bottom-[65%] aspect-square w-[15%] translate-[50%] rotate-15 rounded-xs border bg-violet-200" />
      <div className="absolute right-[70%] bottom-[25%] aspect-square w-[10%] translate-[50%] rotate-340 rounded-xs border bg-emerald-200" />
      <div className="absolute right-[20%] bottom-[35%] aspect-square w-[18%] translate-[50%] rounded-full border bg-amber-200" />
      <div className="absolute right-[30%] bottom-[75%] aspect-square w-[12%] translate-[50%] rounded-full border bg-sky-200" />
    </>
  )
}

function CardBackDesign() {
  const colors = [
    "bg-red-200",
    "bg-orange-200",
    "bg-lime-200",
    "bg-green-200",
    "bg-violet-200",
  ]
  return (
    <>
      <div className="absolute right-[50%] bottom-[50%] z-10 translate-[50%] rotate-270 bg-background px-2 text-sm font-bold text-black uppercase md:text-base xl:text-lg">
        flipbo
      </div>
      {/* {colors.map((color, i) => (
        <div
          key={color}
          className={cn(color, "absolute h-[20%] w-full border-b")}
          style={{
            top: `${i * 20}%`,
            border: i === colors.length - 1 ? "none" : undefined,
          }}
        />
      ))} */}
    </>
  )
}

export function Card({
  value,
  flipped,
  selected,
  onClick,
  canCardBePlayedOnTop,
}: Props) {
  return (
    <div
      onClick={onClick}
      className={cn(
        selected ? "-translate-y-3" : "",
        flipped ? "border-white bg-black" : getColor(value),
        canCardBePlayedOnTop ? "shadow-primary" : "",
        `relative aspect-2.5/3.5 ${cardWidth} overflow-hidden rounded-md border shadow-md transition-all hover:shadow-none`
      )}
    >
      {flipped ? (
        <CardBackDesign />
      ) : (
        <>
          {value === -1 ? (
            <WildCardDesign />
          ) : value < 5 ? (
            <LowCardDesign value={value} />
          ) : value < 9 ? (
            <MidCardDesign value={value} />
          ) : (
            <HighCardDesign value={value} />
          )}
        </>
      )}
    </div>
  )
}
