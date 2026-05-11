import type { Metadata } from "next"
import { Geist_Mono, Space_Grotesk } from "next/font/google"
import { TooltipProvider } from "@/components/ui/tooltip"

import "./globals.css"
import { ThemeProvider } from "@/components/theme-provider"
import { IdentityBadge } from "@/components/identity-badge"
import { Toaster } from "@/components/retroui/Sonner"
import { cn } from "@/lib/utils"

const spaceGrotesk = Space_Grotesk({
  subsets: ["latin"],
  variable: "--font-sans",
})

const fontMono = Geist_Mono({
  subsets: ["latin"],
  variable: "--font-mono",
})

export const metadata: Metadata = {
  title: "FlipBo",
  description: "Play Skip-Bo with your friends online.",
  metadataBase: new URL("https://flip-bo.com"),
  manifest: "/manifest.json",
  themeColor: "#fff7f0",
  appleWebApp: {
    title: "FlipBo",
    statusBarStyle: "default",
  },
  openGraph: {
    title: "FlipBo",
    description: "Play Skip-Bo with your friends online.",
    url: "https://flip-bo.com",
    siteName: "FlipBo",
    type: "website",
  },
}

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode
}>) {
  return (
    <html
      lang="en"
      suppressHydrationWarning
      className={cn(
        "antialiased",
        fontMono.variable,
        "font-sans",
        spaceGrotesk.variable
      )}
    >
      <body>
        <ThemeProvider
          enableSystem={false}
          forcedTheme="light"
          defaultTheme="light"
          themes={["light"]}
        >
          <TooltipProvider>
            {children}
            <IdentityBadge />
            <Toaster closeButton />
          </TooltipProvider>
        </ThemeProvider>
      </body>
    </html>
  )
}
