"use client"

import Link from "next/link"
import { usePathname } from "next/navigation"
import { Leaf, Menu, X, Sparkles } from "lucide-react"
import { Button } from "@/components/ui/button"
import { cn } from "@/lib/utils"
import { useState } from "react"
import { ModeToggle } from "./ui/mode-toggle"

export function Navigation() {
  const pathname = usePathname()
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false)

  const links = [
    { href: "/", label: "Dashboard" },
    { href: "/calculate", label: "Calculate" },
    { href: "/pipelines", label: "All Pipelines" },
  ]

  return (
    <nav className="sticky top-0 z-50 border-b border-border/40 bg-card/80 backdrop-blur-xl backdrop-saturate-150">
      <div className="mx-auto max-width-7xl px-4 sm:px-6 lg:px-8">
        <div className="flex h-16 items-center justify-between">
          <Link href="/" className="group flex items-center gap-3 transition-opacity hover:opacity-80">
            <div className="relative flex h-10 w-10 items-center justify-center rounded-xl bg-gradient-to-br from-primary to-secondary shadow-lg shadow-primary/25 transition-all group-hover:shadow-xl group-hover:shadow-primary/35 group-hover:scale-105">
              <Leaf className="h-5 w-5 text-primary-foreground drop-shadow-sm" />
              <div className="absolute -right-1 -top-1 flex h-4 w-4 items-center justify-center rounded-full bg-gradient-to-br from-yellow-400 to-orange-400">
                <Sparkles className="h-2.5 w-2.5 text-white" />
              </div>
            </div>
            <div className="flex flex-col">
              <span className="text-xl font-bold tracking-tight">GreenTrack</span>
              <span className="text-[10px] font-medium uppercase tracking-wider text-muted-foreground">
                Carbon Monitor
              </span>
            </div>
          </Link>

          <div className="hidden md:flex md:items-center md:gap-4">
            <div className="flex items-center gap-2">
              {links.map((link) => (
                <Link
                  key={link.href}
                  href={link.href}
                  className={cn(
                    "relative rounded-lg px-4 py-2 text-sm font-medium transition-all duration-200",
                    pathname === link.href
                      ? "bg-primary text-primary-foreground shadow-sm"
                      : "text-muted-foreground hover:bg-accent/70 hover:text-foreground",
                  )}
                >
                  {link.label}
                  {pathname === link.href && (
                    <div className="absolute inset-x-0 -bottom-[17px] mx-auto h-0.5 w-8 rounded-full bg-primary" />
                  )}
                </Link>
              ))}
            </div>
            <ModeToggle />
          </div>

          <div className="flex items-center gap-2 md:hidden">
            <ModeToggle />
            <Button variant="ghost" size="icon" onClick={() => setMobileMenuOpen(!mobileMenuOpen)}>
              {mobileMenuOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
            </Button>
          </div>
        </div>

        {mobileMenuOpen && (
          <div className="animate-fade-in border-t border-border/40 py-3 md:hidden">
            {links.map((link) => (
              <Link
                key={link.href}
                href={link.href}
                className={cn(
                  "block rounded-lg px-4 py-2.5 text-sm font-medium transition-all duration-200",
                  pathname === link.href
                    ? "bg-primary text-primary-foreground shadow-sm"
                    : "text-muted-foreground hover:bg-accent/70 hover:text-foreground",
                )}
                onClick={() => setMobileMenuOpen(false)}
              >
                {link.label}
              </Link>
            ))}
          </div>
        )}
      </div>
    </nav>
  )
}