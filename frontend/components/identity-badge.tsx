"use client"

import { useEffect, useState } from "react"
import { getMe, Me } from "@/lib/me"

export function IdentityBadge() {
  const [me, setMe] = useState<Me | null>(null)

  useEffect(() => {
    getMe()
      .then(setMe)
      .catch(() => setMe(null))
  }, [])

  return (
    <div className="fixed top-2 right-3 font-mono text-xs opacity-70">
      {me ? me.displayName : "Unknown"}
    </div>
  )
}
