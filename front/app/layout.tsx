import type React from "react"
import type { Metadata } from "next"
import { Geist, Geist_Mono } from "next/font/google"
import { Analytics } from "@vercel/analytics/next"
import { Toaster } from "@/components/ui/toaster"
import { ThemeProvider } from "@/components/theme-provider" 
import "./globals.css"

const _geist = Geist({ subsets: ["latin"] })
const _geistMono = Geist_Mono({ subsets: ["latin"] })

export const metadata: Metadata = {
  title: "GreenTrack - CI/CD Carbon Footprint Tracker",
  description: "Track the carbon footprint of your CI/CD pipelines",
  generator: "GreenTrack App",
  icons: {
    icon: [
      {
        url: "/Front.png",
        media: "(prefers-color-scheme: light)",
      },
      {
        url: "/Front.png",
        media: "(prefers-color-scheme: dark)",
      },
      {
        url: "/Front_tes.svg",
        type: "image/svg+xml",
      },
    ],
    apple: "/Front.png",
  },
}

export default function RootLayout({
  children,
}: Readonly<{
  children: React.ReactNode
}>) {
  return (
    <html lang="en" suppressHydrationWarning>
      <body className={`font-sans antialiased`}>
        {/* On enveloppe seulement les enfants avec la logique de thème */}
        <ThemeProvider
          attribute="class"
          defaultTheme="dark"
          enableSystem
        >
          {children}
        </ThemeProvider>
        
        <Toaster />
        <Analytics />
      </body>
    </html>
  )
}