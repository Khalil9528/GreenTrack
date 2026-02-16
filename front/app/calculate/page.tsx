"use client"

import type React from "react"

import { useState, useEffect } from "react"
import { useRouter } from "next/navigation"
import { Calculator, LinkIcon, History, Loader2, Sparkles, ArrowRight } from "lucide-react"
import Link from "next/link"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import { Input } from "@/components/ui/input"
import { Label } from "@/components/ui/label"
import { Badge } from "@/components/ui/badge"
import { Alert, AlertDescription } from "@/components/ui/alert"
import { Navigation } from "@/components/navigation"
import { Progress } from "@/components/ui/progress"
import { api, type Project } from "@/lib/api"

export default function CalculatePage() {
  const router = useRouter()
  const [gitUrl, setGitUrl] = useState("")
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [success, setSuccess] = useState(false)
  const [recentProjects, setRecentProjects] = useState<Project[]>([])
  const [loadingProjects, setLoadingProjects] = useState(true)
  const [processingStatus, setProcessingStatus] = useState("")
  const [progress, setProgress] = useState(0)

  useEffect(() => {
    const fetchProjects = async () => {
      try {
        const projects = await api.getProjects()
        setRecentProjects(
          projects
            .slice(0, 5)
            .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
        )
      } catch (err) {
        console.error('Failed to fetch projects:', err)
      } finally {
        setLoadingProjects(false)
      }
    }
    fetchProjects()
  }, [])

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault()
    setError(null)
    setSuccess(false)
    setLoading(true)
    setProgress(10)
    setProcessingStatus("Cloning repository...")

    try {
      // Trigger pipeline execution
      setProgress(20)
      await api.addProjectFromGit(gitUrl)
      
      setProgress(40)
      setProcessingStatus("Executing pipeline...")
      
      // Poll for pipeline completion
      let attempts = 0
      const maxAttempts = 30 // 30 attempts * 2 seconds = 60 seconds max
      
      const checkPipeline = async (): Promise<boolean> => {
        try {
          const projects = await api.getProjects()
          const project = projects.find(p => p.url === gitUrl)
          
          if (project && project.pipelines && project.pipelines.length > 0) {
            return true
          }
          return false
        } catch {
          return false
        }
      }

      // Wait for pipeline to complete
      while (attempts < maxAttempts) {
        const hasData = await checkPipeline()
        
        if (hasData) {
          // Si on a les données, on fait un bond final rapide et propre
          setProgress(95)
          setProcessingStatus("Data received! Finalizing calculation...")
          await new Promise(resolve => setTimeout(resolve, 800))
          
          setProgress(100)
          setProcessingStatus("Complete!")
          setSuccess(true)
          
          setTimeout(() => {
            router.push(`/project/${encodeURIComponent(gitUrl)}`)
          }, 1000)
          return
        }
        
        attempts++
        
        /* 
           On ralentit la barre au fur et à mesure qu'on approche de 90%.
           Elle ne passera à 100% que SI hasData est true.
        */
        setProgress((prev) => {
          if (prev < 20) return prev + 2; // Rapide au début
          if (prev < 70) return prev + 1; // Ralentit pendant l'attente
          return prev + 0.06; // Presque à l'arrêt tant que le container tourne
        })

        setProcessingStatus(`Pipeline execution in progress... (${attempts}/${maxAttempts})`)
        await new Promise(resolve => setTimeout(resolve, 3000)) 
      }

      // If we reach here, pipeline took too long
      setProgress(100)
      setProcessingStatus("Pipeline execution taking longer than expected...")
      setSuccess(true)
      setTimeout(() => {
        router.push(`/project/${encodeURIComponent(gitUrl)}`)
      }, 1500)
      
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to calculate carbon footprint')
      setLoading(false)
      setProgress(0)
      setProcessingStatus("")
    }
  }

  return (
    <div className="min-h-screen bg-background">
      <Navigation />

      <main className="mx-auto max-w-3xl px-4 py-12 sm:px-6 lg:px-8">
        <Card className="overflow-hidden border-border/50 bg-gradient-to-br from-card via-card to-primary/5 shadow-xl animate-slide-up">
          <div className="absolute right-0 top-0 h-64 w-64 bg-gradient-to-br from-primary/20 to-transparent blur-3xl" />

          <CardHeader className="relative text-center pb-8 pt-10">
            <div className="mb-4 flex justify-center">
              <div className="relative">
                <div className="absolute inset-0 animate-pulse rounded-full bg-primary/30 blur-2xl" />
                <div className="relative flex h-16 w-16 items-center justify-center rounded-2xl bg-gradient-to-br from-primary to-secondary shadow-lg shadow-primary/30">
                  <Calculator className="h-8 w-8 text-primary-foreground drop-shadow-sm" />
                </div>
              </div>
            </div>
            <CardTitle className="text-4xl font-bold text-balance bg-gradient-to-br from-foreground to-foreground/70 bg-clip-text text-transparent">
              Calculate Carbon Footprint
            </CardTitle>
            <CardDescription className="mt-3 text-base leading-relaxed text-balance max-w-xl mx-auto">
              Enter your Git repository URL to analyze its CI/CD pipeline carbon emissions and receive detailed insights
            </CardDescription>
          </CardHeader>

          <CardContent className="relative space-y-6 pb-10">
            <form onSubmit={handleSubmit} className="space-y-5">
              <div className="space-y-3">
                <Label htmlFor="git-url" className="flex items-center gap-2 text-sm font-semibold">
                  <LinkIcon className="h-4 w-4 text-primary" />
                  Git Repository URL
                </Label>
                <Input
                  id="git-url"
                  type="url"
                  placeholder="https://gitlab.com/username/repository.git"
                  value={gitUrl}
                  onChange={(e) => setGitUrl(e.target.value)}
                  required
                  disabled={loading}
                  className="h-12 border-border/50 bg-background/50 font-mono text-sm shadow-sm transition-all focus:border-primary/50 focus:shadow-md focus:shadow-primary/10"
                />
                <div className="flex items-center gap-2 rounded-lg bg-muted/50 px-3 py-2">
                  <Sparkles className="h-3.5 w-3.5 text-primary" />
                  <p className="text-xs text-muted-foreground">
                    Example: https://gitlab.com/khalil_benkhali/test-1.git
                  </p>
                </div>
              </div>

              <Button
                type="submit"
                size="lg"
                className="group h-14 w-full gap-2 text-base font-semibold shadow-lg shadow-primary/25 transition-all hover:shadow-xl hover:shadow-primary/35 hover:scale-[1.02]"
                disabled={!gitUrl || loading}
              >
                {loading ? (
                  <>
                    <Loader2 className="h-5 w-5 animate-spin" />
                    Calculating Carbon Footprint...
                  </>
                ) : (
                  <>
                    <Calculator className="h-5 w-5 transition-transform group-hover:rotate-12" />
                    Calculate Carbon Footprint
                    <ArrowRight className="h-4 w-4 transition-transform group-hover:translate-x-1" />
                  </>
                )}
              </Button>
            </form>

            {loading && (
              <div className="space-y-3 rounded-xl border border-primary/20 bg-gradient-to-br from-primary/5 to-primary/10 p-5 shadow-lg shadow-primary/10 animate-fade-in">
                <Progress value={progress} className="h-2.5" />
                <p className="text-sm font-semibold text-foreground">{processingStatus}</p>
                <p className="text-xs leading-relaxed text-muted-foreground">
                  Waiting for pipeline execution to complete and data to be stored in database...
                </p>
              </div>
            )}

            {success && (
              <Alert className="animate-scale-in border-primary/50 bg-gradient-to-r from-primary/10 to-primary/5 shadow-lg shadow-primary/20">
                <div className="flex items-center gap-3">
                  <div className="flex h-8 w-8 items-center justify-center rounded-full bg-primary/20">
                    <Sparkles className="h-4 w-4 text-primary" />
                  </div>
                  <AlertDescription className="text-sm font-semibold text-primary">
                    Carbon footprint calculated successfully! Redirecting to results...
                  </AlertDescription>
                </div>
              </Alert>
            )}

            {error && (
              <Alert variant="destructive">
                <AlertDescription>{error}</AlertDescription>
              </Alert>
            )}
          </CardContent>
        </Card>

        {recentProjects.length > 0 && (
          <Card className="mt-8 border-border/50 bg-gradient-to-br from-card to-muted/20 animate-fade-in">
            <CardHeader>
              <CardTitle className="flex items-center gap-2.5 text-xl">
                <div className="flex h-8 w-8 items-center justify-center rounded-lg bg-primary/10 ring-1 ring-primary/20">
                  <History className="h-4 w-4 text-primary" />
                </div>
                Recent Projects
              </CardTitle>
            </CardHeader>
            <CardContent>
              <div className="space-y-3">
                {recentProjects.map((project, index) => (
                  <Link
                    key={project.id}
                    href={`/project/${encodeURIComponent(project.url)}`}
                    style={{ animationDelay: `${index * 50}ms` }}
                    className="animate-fade-in group block rounded-xl border border-border/50 bg-card/50 p-4 transition-all hover:border-primary/30 hover:bg-card hover:shadow-lg hover:shadow-primary/5"
                  >
                    <div className="flex items-start justify-between gap-4">
                      <div className="min-w-0 flex-1 space-y-2">
                        <p className="font-semibold text-foreground group-hover:text-primary transition-colors">
                          {project.name}
                        </p>
                        <p className="truncate font-mono text-xs text-muted-foreground">{project.url}</p>
                        <p className="text-xs text-muted-foreground">
                          Created: {new Date(project.createdAt).toLocaleDateString()}
                        </p>
                      </div>
                      <Badge variant="secondary" className="mt-1 font-semibold shadow-sm">
                        {project.pipelines.length} runs
                      </Badge>
                    </div>
                  </Link>
                ))}
              </div>
            </CardContent>
          </Card>
        )}
      </main>
    </div>
  )
}
