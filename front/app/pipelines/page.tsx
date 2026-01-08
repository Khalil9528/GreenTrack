"use client"

import { FolderGit2, BarChart3, Loader2 } from "lucide-react"
import { Card, CardContent, CardHeader, CardTitle } from "@/components/ui/card"
import { Badge } from "@/components/ui/badge"
import { Navigation } from "@/components/navigation"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { api, type Pipeline } from "@/lib/api"
import { useEffect, useState } from "react"

interface PipelineWithProject extends Pipeline {
  projectName: string
  projectUrl: string
}

export default function AllPipelinesPage() {
  const [allPipelines, setAllPipelines] = useState<PipelineWithProject[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const fetchData = async () => {
      try {
        const projects = await api.getProjects()
        const pipelines = projects
          .flatMap((project) =>
            project.pipelines.map((pipeline) => ({
              ...pipeline,
              projectName: project.name,
              projectUrl: project.url,
            })),
          )
          .sort((a, b) => new Date(b.runDate).getTime() - new Date(a.runDate).getTime())
        setAllPipelines(pipelines)
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to fetch pipelines')
      } finally {
        setLoading(false)
      }
    }
    fetchData()
  }, [])

  return (
    <div className="min-h-screen bg-background">
      <Navigation />

      <main className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
        <div className="mb-8">
          <div className="flex items-center gap-2 mb-3">
            <BarChart3 className="h-8 w-8 text-primary" />
            <h1 className="text-3xl font-bold">All Pipeline Executions</h1>
          </div>
          <p className="text-muted-foreground">Complete history of all pipeline executions across all projects</p>
        </div>

        {loading ? (
          <Card>
            <CardContent className="flex items-center justify-center py-12">
              <Loader2 className="h-8 w-8 animate-spin text-primary" />
            </CardContent>
          </Card>
        ) : error ? (
          <Card>
            <CardContent className="py-12">
              <p className="text-center text-destructive">{error}</p>
            </CardContent>
          </Card>
        ) : (
          <Card>
            <CardHeader>
              <CardTitle>{allPipelines.length} Total Executions</CardTitle>
            </CardHeader>
            <CardContent>
            <div className="overflow-x-auto">
              <Table>
                <TableHeader>
                  <TableRow>
                    <TableHead>Project</TableHead>
                    <TableHead>Pipeline</TableHead>
                    <TableHead>Date & Time</TableHead>
                    <TableHead className="text-right">Duration (min)</TableHead>
                    <TableHead className="text-right">CPU (W)</TableHead>
                    <TableHead className="text-right">Memory (W)</TableHead>
                    <TableHead className="text-right">CO₂ (kg)</TableHead>
                  </TableRow>
                </TableHeader>
                <TableBody>
                  {allPipelines.map((pipeline) => {
                    const carbonColor =
                      pipeline.carbonKg < 0.0001
                        ? "bg-primary/20 text-primary border-primary/40"
                        : pipeline.carbonKg < 0.001
                          ? "bg-yellow-500/20 text-yellow-700 dark:text-yellow-400 border-yellow-500/40"
                          : "bg-red-500/20 text-red-700 dark:text-red-400 border-red-500/40"

                    return (
                      <TableRow key={pipeline.id}>
                        <TableCell>
                          <div className="flex items-center gap-2">
                            <FolderGit2 className="h-4 w-4 text-primary" />
                            <span className="font-medium">{pipeline.projectName}</span>
                          </div>
                        </TableCell>
                        <TableCell>
                          <Badge variant="outline">{pipeline.name}</Badge>
                        </TableCell>
                        <TableCell className="font-mono text-xs">
                          {new Date(pipeline.runDate).toLocaleString()}
                        </TableCell>
                        <TableCell className="text-right font-mono text-sm">
                          {pipeline.durationMinutes.toFixed(2)}
                        </TableCell>
                        <TableCell className="text-right font-mono text-sm">{pipeline.cpuUsage.toFixed(2)}</TableCell>
                        <TableCell className="text-right font-mono text-sm">
                          {pipeline.memoryUsage.toFixed(2)}
                        </TableCell>
                        <TableCell className="text-right">
                          <Badge variant="outline" className={carbonColor}>
                            {pipeline.carbonKg.toFixed(6)}
                          </Badge>
                        </TableCell>
                      </TableRow>
                    )
                  })}
                </TableBody>
              </Table>
            </div>
          </CardContent>
        </Card>
        )}
      </main>
    </div>
  )
}
