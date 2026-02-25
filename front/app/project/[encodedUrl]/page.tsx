"use client"

import { use, useEffect, useState } from "react"
import Link from "next/link"
import { useRouter } from "next/navigation"
import {
  ArrowLeft,
  FolderGit2,
  LinkIcon,
  PlayCircle,
  Leaf,
  TrendingUp,
  Clock,
  Cpu,
  MemoryStick,
  BarChart3,
  List,
  Info,
  ArrowUp,
  ArrowDown,
  Minus,
  Loader2,
} from "lucide-react"
import { Button } from "@/components/ui/button"
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card"
import { Badge } from "@/components/ui/badge"
import { Navigation } from "@/components/navigation"
import { LineChart, AreaChart, Area, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, defs } from "recharts"
import { useTheme } from "next-themes"
import { Table, TableBody, TableCell, TableHead, TableHeader, TableRow } from "@/components/ui/table"
import { api, type Project } from "@/lib/api"

function getCarbonBadgeColor(carbon: number) {
  if (carbon < 0.0001) return "bg-primary/20 text-primary border-primary/40"
  if (carbon < 0.001) return "bg-yellow-500/20 text-yellow-700 dark:text-yellow-400 border-yellow-500/40"
  return "bg-red-500/20 text-red-700 dark:text-red-400 border-red-500/40"
}

function getTrendIcon(current: number, previous: number | null) {
  if (previous === null) return <Minus className="h-4 w-4 text-muted-foreground" />
  if (current < previous) return <ArrowDown className="h-4 w-4 text-primary" />
  if (current > previous) return <ArrowUp className="h-4 w-4 text-destructive" />
  return <Minus className="h-4 w-4 text-muted-foreground" />
}

export default function ProjectHistoryPage({
  params,
}: {
  params: Promise<{ encodedUrl: string }>
}) {
  const { encodedUrl } = use(params)
  const router = useRouter()
  const { theme } = useTheme()
  const decodedUrl = decodeURIComponent(encodedUrl)
  
  // Dark mode = root theme (no class), light = .dark class (inverted in this project)
  const isDarkMode = theme !== "dark"
  
  const [project, setProject] = useState<Project | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    const fetchProject = async () => {
      try {
        const projects = await api.getProjects()
        const foundProject = projects.find((p) => p.url === decodedUrl)
        setProject(foundProject || null)
      } catch (err) {
        setError(err instanceof Error ? err.message : 'Failed to fetch project')
      } finally {
        setLoading(false)
      }
    }
    fetchProject()
  }, [decodedUrl])

  if (loading) {
    return (
      <div className="min-h-screen bg-background">
        <Navigation />
        <main className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
          <Card className="text-center py-12">
            <CardContent>
              <Loader2 className="h-8 w-8 animate-spin text-primary mx-auto" />
            </CardContent>
          </Card>
        </main>
      </div>
    )
  }

  if (error || !project) {
    return (
      <div className="min-h-screen bg-background">
        <Navigation />
        <main className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
          <Card className="text-center py-12">
            <CardContent>
              <p className="text-lg font-medium mb-4">{error || 'Project not found'}</p>
              <Link href="/">
                <Button>Back to Dashboard</Button>
              </Link>
            </CardContent>
          </Card>
        </main>
      </div>
    )
  }

  const totalExecutions = project.pipelines.length
  const totalCarbon = project.pipelines.reduce((sum, p) => sum + p.carbonKg, 0)
  const avgCarbon = totalCarbon / totalExecutions
  const totalDuration = project.pipelines.reduce((sum, p) => sum + p.durationMinutes, 0)

  const chartData = project.pipelines.map((pipeline, index) => ({
    name: `Run ${index + 1}`,
    date: new Date(pipeline.runDate).toLocaleDateString("en-GB", {
      day: "2-digit",
      month: "2-digit",
      hour: "2-digit",
      minute: "2-digit",
    }),
    carbon: pipeline.carbonKg,
    cpu: pipeline.cpuUsage,
    memory: pipeline.memoryUsage,
  }))

  const latestPipeline = project.pipelines[project.pipelines.length - 1]
  const smartphoneCharges = (latestPipeline.carbonKg / 0.000008).toFixed(0)

  return (
    <div className="min-h-screen bg-background">
      <Navigation />

      <main className="mx-auto max-w-7xl px-4 py-8 sm:px-6 lg:px-8">
        {/* Header */}
        <div className="mb-8">
          <Button variant="ghost" size="sm" className="mb-4 gap-2" onClick={() => router.push("/")}>
            <ArrowLeft className="h-4 w-4" />
            Back
          </Button>

          <div className="flex items-start justify-between gap-4">
            <div className="space-y-2">
              <div className="flex items-center gap-2">
                <FolderGit2 className="h-6 w-6 text-primary" />
                <h1 className="text-3xl font-bold">{project.name}</h1>
              </div>
              <div className="flex items-center gap-2 text-muted-foreground">
                <LinkIcon className="h-4 w-4" />
                <a
                  href={project.url}
                  target="_blank"
                  rel="noopener noreferrer"
                  className="font-mono text-sm hover:text-primary transition-colors"
                >
                  {project.url}
                </a>
              </div>
              <p className="text-sm text-muted-foreground">
                Created: {new Date(project.createdAt).toLocaleDateString()}
              </p>
            </div>
          </div>
        </div>

        {/* Statistics Cards */}
        <div className="grid gap-4 sm:grid-cols-2 lg:grid-cols-4 mb-8">
          <Card>
            <CardHeader className="pb-3">
              <CardDescription className="flex items-center gap-2">
                <PlayCircle className="h-4 w-4 text-blue-500" />
                Total Executions
              </CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-3xl font-bold">{totalExecutions}</p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="pb-3">
              <CardDescription className="flex items-center gap-2">
                <Leaf className="h-4 w-4 text-primary" />
                Total CO₂
              </CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-3xl font-bold">{totalCarbon.toFixed(6)}</p>
              <p className="text-xs text-muted-foreground">kg CO₂e</p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="pb-3">
              <CardDescription className="flex items-center gap-2">
                <TrendingUp className="h-4 w-4 text-yellow-500" />
                Average CO₂
              </CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-3xl font-bold">{avgCarbon.toFixed(6)}</p>
              <p className="text-xs text-muted-foreground">kg CO₂e per run</p>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="pb-3">
              <CardDescription className="flex items-center gap-2">
                <Clock className="h-4 w-4 text-cyan-500" />
                Total Duration
              </CardDescription>
            </CardHeader>
            <CardContent>
              <p className="text-3xl font-bold">{totalDuration.toFixed(2)}</p>
              <p className="text-xs text-muted-foreground">minutes</p>
            </CardContent>
          </Card>
        </div>

        {/* Carbon Footprint Evolution Chart */}
        <Card className="mb-8">
        <CardHeader>
          <CardTitle className="flex items-center gap-2">
            <BarChart3 className="h-5 w-5" />
            Carbon Footprint Evolution
          </CardTitle>
        </CardHeader>
        <CardContent>
          <ResponsiveContainer width="100%" height={300}>
            {isDarkMode ? (
            <AreaChart data={chartData}>
              <defs>
                <linearGradient id="greenGradient" x1="0" y1="0" x2="0" y2="1">
                  <stop offset="5%" stopColor="#22c55e" stopOpacity={0.3} />
                  <stop offset="95%" stopColor="#22c55e" stopOpacity={0.02} />
                </linearGradient>
              </defs>
              <CartesianGrid strokeDasharray="3 3" stroke="rgba(255,255,255,0.1)" />
              <XAxis
                dataKey="name"
                className="text-xs"
                tick={{ fill: "rgba(255,255,255,0.6)" }}
                axisLine={{ stroke: "var(--border)" }}
                tickLine={false}
              />
              <YAxis
                className="text-xs"
                tick={{ fill: "rgba(255,255,255,0.6)" }}
                axisLine={{ stroke: "var(--border)" }}
                tickLine={false}
                label={{
                  value: "kg CO₂e",
                  angle: -90,
                  position: "insideLeft",
                  style: { fill: "rgba(255,255,255,0.6)", fontWeight: 500 },
                  offset: 10
                }}
              />
              <Tooltip
                contentStyle={{
                  backgroundColor: "var(--popover)",
                  border: "1px solid var(--border)",
                  borderRadius: "var(--radius)",
                  color: "var(--popover-foreground)",
                }}
                itemStyle={{ color: "#22c55e" }}
              />
              <Area
                type="monotone"
                dataKey="carbon"
                stroke="#22c55e"
                strokeWidth={2.5}
                fill="url(#greenGradient)"
                dot={{ fill: "#22c55e", r: 4, strokeWidth: 2, stroke: "#16a34a" }}
                activeDot={{ r: 6, fill: "#22c55e", stroke: "#0f172a", strokeWidth: 2 }}
              />
            </AreaChart>
            ) : (
            <LineChart data={chartData}>
              <CartesianGrid strokeDasharray="3 3" stroke="var(--border)" opacity={0.4} />
              <XAxis
                dataKey="name"
                className="text-xs"
                tick={{ fill: "var(--foreground)", opacity: 0.7 }}
                axisLine={{ stroke: "var(--border)" }}
                tickLine={false}
              />
              <YAxis
                className="text-xs"
                tick={{ fill: "var(--foreground)", opacity: 0.7 }}
                axisLine={{ stroke: "var(--border)" }}
                tickLine={false}
                label={{
                  value: "kg CO₂e",
                  angle: -90,
                  position: "insideLeft",
                  style: { fill: "var(--foreground)", fontWeight: 500, opacity: 0.9 },
                  offset: 10
                }}
              />
              <Tooltip
                contentStyle={{
                  backgroundColor: "var(--popover)",
                  border: "1px solid var(--border)",
                  borderRadius: "var(--radius)",
                  color: "var(--popover-foreground)",
                }}
                itemStyle={{ color: "var(--primary)" }}
              />
              <Line
                type="monotone"
                dataKey="carbon"
                stroke="var(--primary)"
                strokeWidth={3}
                dot={{ fill: "var(--primary)", r: 4, strokeWidth: 2 }}
                activeDot={{ r: 6, fill: "var(--primary)", stroke: "var(--background)", strokeWidth: 2 }}
              />
            </LineChart>
            )}
          </ResponsiveContainer>
        </CardContent>
      </Card>
        <div className="grid gap-6 lg:grid-cols-2 mb-8">
          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-lg">
                <Cpu className="h-5 w-5 text-orange-500" />
                CPU Usage Evolution (Watts)
              </CardTitle>
            </CardHeader>
            <CardContent>
              <ResponsiveContainer width="100%" height={200}>
                <LineChart data={chartData}>
                  <CartesianGrid strokeDasharray="3 3" className="stroke-muted" />
                  <XAxis dataKey="name" className="text-xs" tick={{ fill: "var(--foreground)", opacity: 0.7 }}/>
                  <YAxis className="text-xs" tick={{ fill: "var(--foreground)", opacity: 0.7 } } />
                  <Tooltip
                    contentStyle={{
                      backgroundColor: "var(--popover)",
                      border: "1px solid var(--border)",
                      borderRadius: "var(--radius)",
                      color: "var(--popover-foreground)",
                    }}
                    itemStyle={{ color: "var(--primary)" }}
                  />
                  <Line
                    type="monotone"
                    dataKey="cpu"
                    stroke="#f97316"
                    strokeWidth={2}
                    dot={{ fill: "#f97316", r: 3 }}
                    activeDot={{ r: 5, fill: "#f97316", stroke: "hsl(var(--background))", strokeWidth: 2 }}
                  />
                </LineChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>

          <Card>
            <CardHeader>
              <CardTitle className="flex items-center gap-2 text-lg">
                <MemoryStick className="h-5 w-5 text-blue-500" />
                Memory Usage Evolution (Watts)
              </CardTitle>
            </CardHeader>
            <CardContent>
              <ResponsiveContainer width="100%" height={200}>
                <LineChart data={chartData}>
                  <CartesianGrid strokeDasharray="3 3" className="stroke-muted" />
                  <XAxis dataKey="name" className="text-xs" tick={{ fill: "var(--foreground)", opacity: 0.7 }} />
                  <YAxis className="text-xs" tick={{ fill: "var(--foreground)", opacity: 0.7 }} />
                  <Tooltip
                    contentStyle={{
                      backgroundColor: "var(--popover)",
                      border: "1px solid var(--border)",
                      borderRadius: "var(--radius)",
                      color: "var(--popover-foreground)",
                    }}
                    itemStyle={{ color: "var(--primary)" }}
                  />
                  <Line
                    type="monotone"
                    dataKey="memory"
                    stroke="#3b82f6"
                    strokeWidth={2}
                    dot={{ fill: "#3b82f6", r: 3 }}
                    activeDot={{ r: 5, fill: "#3b82f6", stroke: "hsl(var(--background))", strokeWidth: 2 }}
                  />
                </LineChart>
              </ResponsiveContainer>
            </CardContent>
          </Card>
        </div>

        {/* Execution History Table */}
        <Card className="mb-8">
      <CardHeader>
        <CardTitle className="flex items-center gap-2">
          <List className="h-5 w-5" />
          Execution History
        </CardTitle>
      </CardHeader>
    <CardContent>
    <div className="overflow-x-auto">
      <Table>
        <TableHeader>
          <TableRow>
            <TableHead className="w-12">#</TableHead>
            <TableHead>Date & Time</TableHead>
            <TableHead>Pipeline</TableHead>
            <TableHead className="text-right">Duration (min)</TableHead>
            <TableHead className="text-right">CPU (W)</TableHead>
            <TableHead className="text-right">Memory (W)</TableHead>
            <TableHead className="text-right">CO₂ (kg)</TableHead>
            <TableHead className="w-12 text-center">Trend</TableHead>
          </TableRow>
        </TableHeader>
        <TableBody>
          {/* 1. On crée une copie triée pour ne pas modifier l'original par référence */}
          {[...project.pipelines]
            /* 2. Tri décroissant : le plus récent (runDate la plus grande) en haut */
            .sort((a, b) => new Date(b.runDate).getTime() - new Date(a.runDate).getTime())
            .map((pipeline, index, sortedArray) => {
              /* 3. Dans un tableau trié du plus récent au plus ancien :
                 - Le "plus récent" est à l'index 0.
                 - Le "précédent chronologique" est à l'index suivant (index + 1). */
              const previousPipeline = index < sortedArray.length - 1 ? sortedArray[index + 1] : null;
              const isLatest = index === 0;

              return (
                <TableRow key={pipeline.id} className={isLatest ? "bg-accent/50" : ""}>
                  {/* Numérotation logique : le plus ancien est #1 */}
                  <TableCell className="font-medium">{sortedArray.length - index}</TableCell>
                  
                  <TableCell className="font-mono text-xs">
                    {new Date(pipeline.runDate).toLocaleString()}
                  </TableCell>
                  
                  <TableCell>
                    <Badge variant="outline">{pipeline.name}</Badge>
                  </TableCell>
                  
                  <TableCell className="text-right font-mono text-sm">
                    {pipeline.durationMinutes.toFixed(2)}
                  </TableCell>
                  
                  <TableCell className="text-right font-mono text-sm">
                    {pipeline.cpuUsage.toFixed(2)}
                  </TableCell>
                  
                  <TableCell className="text-right font-mono text-sm">
                    {pipeline.memoryUsage.toFixed(2)}
                  </TableCell>
                  
                  <TableCell className="text-right">
                    <Badge variant="outline" className={getCarbonBadgeColor(pipeline.carbonKg)}>
                      {pipeline.carbonKg.toFixed(6)}
                    </Badge>
                  </TableCell>
                  
                  <TableCell className="text-center">
                    {/* On compare avec le pipeline qui a eu lieu juste AVANT dans le temps */}
                    {getTrendIcon(pipeline.carbonKg, previousPipeline?.carbonKg ?? null)}
                  </TableCell>
                </TableRow>
              );
            })}
        </TableBody>
      </Table>
    </div>
  </CardContent>
</Card>

        {/* Latest Execution Details */}
        <Card>
          <CardHeader className="bg-blue-500/10">
            <CardTitle className="flex items-center gap-2">
              <Info className="h-5 w-5 text-blue-500" />
              Latest Execution Details
            </CardTitle>
          </CardHeader>
          <CardContent className="pt-6">
            <div className="grid gap-6 md:grid-cols-2">
              <div className="space-y-3">
                <div>
                  <p className="text-sm text-muted-foreground mb-1">Execution Date</p>
                  <p className="font-medium">{new Date(latestPipeline.runDate).toLocaleString()}</p>
                </div>
                <div>
                  <p className="text-sm text-muted-foreground mb-1">Duration</p>
                  <p className="font-medium">{latestPipeline.durationMinutes.toFixed(2)} minutes</p>
                </div>
                <div>
                  <p className="text-sm text-muted-foreground mb-1">CPU Usage</p>
                  <p className="font-medium">{latestPipeline.cpuUsage.toFixed(2)} Watts</p>
                </div>
                <div>
                  <p className="text-sm text-muted-foreground mb-1">Memory Usage</p>
                  <p className="font-medium">{latestPipeline.memoryUsage.toFixed(2)} Watts</p>
                </div>
              </div>
              <div className="space-y-3">
                <div>
                  <p className="text-sm text-muted-foreground mb-1">Carbon Footprint</p>
                  <Badge
                    variant="outline"
                    className={`${getCarbonBadgeColor(latestPipeline.carbonKg)} text-lg px-3 py-1`}
                  >
                    {latestPipeline.carbonKg.toFixed(6)} kg CO₂e
                  </Badge>
                </div>
                <div>
                  <p className="text-sm text-muted-foreground mb-1">Equivalent to</p>
                  <p className="font-medium">~{smartphoneCharges} smartphone charges</p>
                </div>
              </div>
            </div>
          </CardContent>
        </Card>
      </main>
    </div>
  )
}