import { Geist_Mono, Space_Grotesk } from "next/font/google"
import { TooltipProvider } from "@/components/ui/tooltip"

import "./globals.css"
import { ThemeProvider } from "@/components/theme-provider"
import { IdentityBadge } from "@/components/identity-badge"
import { cn } from "@/lib/utils"

const spaceGrotesk = Space_Grotesk({
  subsets: ["latin"],
  variable: "--font-sans",
})

const fontMono = Geist_Mono({
  subsets: ["latin"],
  variable: "--font-mono",
})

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
          </TooltipProvider>
        </ThemeProvider>
      </body>
    </html>
  )
}
