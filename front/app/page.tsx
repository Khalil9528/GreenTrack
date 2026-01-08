"use client"

import Link from "next/link"
import { Calculator, FolderGit2, LinkIcon, Leaf, TrendingUp, Zap, Loader2 } from "lucide-react"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import { Badge } from "@/components/ui/badge"
import { Navigation } from "@/components/navigation"
import { api, type Project } from "@/lib/api"
import { useEffect, useState } from "react"

export default function DashboardPage() {
  const [projects, setProjects] = useState<Project[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const fetchProjects = async () => {
      try {
        const data = await api.getProjects()
        setProjects(data)
      } catch (err) {
        console.error('Failed to fetch projects:', err)
      } finally {
        setLoading(false)
      }
    }
    
    // Initial fetch
    fetchProjects()
    
    // Poll every 5 seconds to check for new pipeline data
    const interval = setInterval(fetchProjects, 5000)
    
    return () => clearInterval(interval)
  }, [])
  return (
    <div className="min-h-screen bg-background">
      <Navigation />

      <main className="mx-auto max-w-7xl px-4 py-12 sm:px-6 lg:px-8">
        <div className="mb-12 text-center animate-slide-up">
          <div className="mb-4 flex items-center justify-center gap-3">
            <div className="relative">
              <div className="absolute inset-0 animate-pulse rounded-full bg-primary/20 blur-xl" />
              <Leaf className="relative h-12 w-12 text-primary drop-shadow-lg" />
            </div>
            <h1 className="text-5xl font-bold tracking-tight text-balance bg-gradient-to-br from-foreground to-foreground/70 bg-clip-text text-transparent">
              GreenTrack Dashboard
            </h1>
          </div>
          <p className="mx-auto max-w-2xl text-lg leading-relaxed text-muted-foreground text-balance">
            Monitor and optimize the environmental impact of your CI/CD pipelines with real-time carbon footprint
            tracking
          </p>
        </div>

        <div className="mb-12 flex justify-center animate-scale-in">
          <Link href="/calculate">
            <Button
              size="lg"
              className="group h-12 gap-2 px-8 text-base font-semibold shadow-lg shadow-primary/25 transition-all hover:shadow-xl hover:shadow-primary/35 hover:scale-105"
            >
              <Calculator className="h-5 w-5 transition-transform group-hover:rotate-12" />
              Calculate Carbon Footprint
              <Zap className="h-4 w-4 opacity-70" />
            </Button>
          </Link>
        </div>

        {loading ? (
          <Card className="text-center py-12">
            <CardContent>
              <Loader2 className="h-8 w-8 animate-spin text-primary mx-auto" />
            </CardContent>
          </Card>
        ) : projects.length > 0 ? (
          <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
            {projects.map((project, index) => {
              const totalCarbon = project.pipelines.reduce((sum, p) => sum + p.carbonKg, 0)
              const lastExecution =
                project.pipelines.length > 0 ? new Date(project.pipelines[project.pipelines.length - 1].runDate) : null
              const isProcessing = project.pipelines.length === 0

              return (
                <Link
                  key={project.id}
                  href={`/project/${encodeURIComponent(project.url)}`}
                  style={{ animationDelay: `${index * 100}ms` }}
                  className="animate-fade-in"
                >
                  <Card className="group relative h-full overflow-hidden border-border/50 bg-gradient-to-br from-card to-card/50 transition-all duration-300 hover:border-primary/50 hover:shadow-xl hover:shadow-primary/10 hover:-translate-y-2 cursor-pointer">
                    <div className="absolute inset-0 bg-gradient-to-br from-primary/0 via-primary/0 to-primary/5 opacity-0 transition-opacity group-hover:opacity-100" />

                    <CardHeader className="relative">
                      <div className="flex items-start justify-between gap-2">
                        <div className="flex items-center gap-3">
                          <div className="flex h-10 w-10 items-center justify-center rounded-lg bg-primary/10 ring-1 ring-primary/20 transition-all group-hover:bg-primary/20 group-hover:ring-primary/30">
                            <FolderGit2 className="h-5 w-5 text-primary" />
                          </div>
                          <CardTitle className="text-xl font-bold">{project.name}</CardTitle>
                        </div>
                      </div>
                      <CardDescription className="flex items-center gap-1.5 font-mono text-xs">
                        <LinkIcon className="h-3 w-3 flex-shrink-0" />
                        <span className="truncate">{project.url}</span>
                      </CardDescription>
                    </CardHeader>

                    <CardContent className="relative space-y-4">
                      {isProcessing ? (
                        <div className="flex items-center gap-2 rounded-lg bg-yellow-500/10 border border-yellow-500/20 px-3 py-2">
                          <Loader2 className="h-4 w-4 animate-spin text-yellow-600 dark:text-yellow-400" />
                          <span className="text-sm font-medium text-yellow-700 dark:text-yellow-300">
                            Pipeline executing... Waiting for data
                          </span>
                        </div>
                      ) : (
                        <div className="flex flex-wrap gap-2">
                          <Badge variant="secondary" className="gap-1.5 px-3 py-1 font-semibold shadow-sm">
                            <TrendingUp className="h-3.5 w-3.5" />
                            {project.pipelines.length} {project.pipelines.length === 1 ? "run" : "runs"}
                          </Badge>
                          <Badge
                            variant="outline"
                            className="gap-1.5 border-primary/30 bg-gradient-to-r from-primary/10 to-primary/5 px-3 py-1 font-semibold text-primary shadow-sm"
                          >
                            <Leaf className="h-3.5 w-3.5" />
                            {totalCarbon.toFixed(6)} kg CO₂
                          </Badge>
                        </div>
                      )}

                      {!isProcessing && lastExecution && (
                        <div className="flex items-center gap-2 rounded-lg bg-muted/50 px-3 py-2">
                          <div className="h-1.5 w-1.5 animate-pulse rounded-full bg-primary" />
                          <p className="text-xs font-medium text-muted-foreground">
                            Last: {lastExecution.toLocaleDateString()} at{" "}
                            {lastExecution.toLocaleTimeString([], {
                              hour: "2-digit",
                              minute: "2-digit",
                            })}
                          </p>
                        </div>
                      )}
                    </CardContent>
                  </Card>
                </Link>
              )
            })}
          </div>
        ) : (
          <Card className="border-dashed border-2 border-border/50 text-center py-16 bg-gradient-to-br from-card to-muted/20">
            <CardContent className="space-y-6">
              <div className="flex justify-center">
                <div className="flex h-20 w-20 items-center justify-center rounded-2xl bg-muted/50 ring-4 ring-muted/30">
                  <FolderGit2 className="h-10 w-10 text-muted-foreground/70" />
                </div>
              </div>
              <div className="space-y-2">
                <p className="text-xl font-semibold">No projects yet</p>
                <p className="text-muted-foreground text-balance max-w-md mx-auto">
                  Start tracking your carbon footprint by calculating your first pipeline execution
                </p>
              </div>
              <Link href="/calculate">
                <Button className="gap-2 mt-4 shadow-lg shadow-primary/25 hover:shadow-xl hover:shadow-primary/35">
                  <Calculator className="h-4 w-4" />
                  Get Started
                </Button>
              </Link>
            </CardContent>
          </Card>
        )}
      </main>
    </div>
  )
}
