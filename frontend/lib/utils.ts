import clsx from "clsx";
import { ClassNameValue, twMerge } from "tailwind-merge";

export function cn(...classes: ClassNameValue[]) {
  return twMerge(clsx(classes));
}

export const cardWidth = "w-16 sm:w-18 md:w-20 lg:w-24 xl:w-28"
