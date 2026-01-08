export interface Pipeline {
  id: number
  name: string
  runDate: string
  durationMinutes: number
  cpuUsage: number
  memoryUsage: number
  carbonKg: number
  projectId: number
}

export interface Project {
  id: number
  name: string
  url: string
  createdAt: string
  pipelines: Pipeline[]
}

export const mockProjects: Project[] = [
  {
    id: 1,
    name: "test-1",
    url: "https://gitlab.com/khalil_benkhali/test-1.git",
    createdAt: "2026-01-07T10:00:00Z",
    pipelines: [
      {
        id: 1,
        name: ".gitlab-ci",
        runDate: "2026-01-07T10:30:00Z",
        durationMinutes: 0.44,
        cpuUsage: 128.88,
        memoryUsage: 0.18,
        carbonKg: 0.000695,
        projectId: 1,
      },
      {
        id: 2,
        name: ".gitlab-ci",
        runDate: "2026-01-07T11:00:00Z",
        durationMinutes: 0.46,
        cpuUsage: 165.73,
        memoryUsage: 0.18,
        carbonKg: 0.000818,
        projectId: 1,
      },
      {
        id: 3,
        name: ".gitlab-ci",
        runDate: "2026-01-07T11:30:00Z",
        durationMinutes: 0.42,
        cpuUsage: 142.55,
        memoryUsage: 0.17,
        carbonKg: 0.000742,
        projectId: 1,
      },
      {
        id: 4,
        name: ".gitlab-ci",
        runDate: "2026-01-07T12:00:00Z",
        durationMinutes: 0.45,
        cpuUsage: 156.32,
        memoryUsage: 0.19,
        carbonKg: 0.000789,
        projectId: 1,
      },
      {
        id: 5,
        name: ".gitlab-ci",
        runDate: "2026-01-07T12:30:00Z",
        durationMinutes: 0.43,
        cpuUsage: 138.21,
        memoryUsage: 0.18,
        carbonKg: 0.000721,
        projectId: 1,
      },
    ],
  },
  {
    id: 2,
    name: "backend-api",
    url: "https://gitlab.com/example/backend-api.git",
    createdAt: "2026-01-06T09:00:00Z",
    pipelines: [
      {
        id: 6,
        name: ".gitlab-ci",
        runDate: "2026-01-06T09:30:00Z",
        durationMinutes: 1.24,
        cpuUsage: 245.67,
        memoryUsage: 0.32,
        carbonKg: 0.001456,
        projectId: 2,
      },
      {
        id: 7,
        name: ".gitlab-ci",
        runDate: "2026-01-06T14:00:00Z",
        durationMinutes: 1.18,
        cpuUsage: 232.14,
        memoryUsage: 0.29,
        carbonKg: 0.001389,
        projectId: 2,
      },
      {
        id: 8,
        name: ".gitlab-ci",
        runDate: "2026-01-07T10:00:00Z",
        durationMinutes: 1.31,
        cpuUsage: 258.92,
        memoryUsage: 0.35,
        carbonKg: 0.001523,
        projectId: 2,
      },
    ],
  },
  {
    id: 3,
    name: "frontend-app",
    url: "https://gitlab.com/example/frontend-app.git",
    createdAt: "2026-01-05T15:00:00Z",
    pipelines: [
      {
        id: 9,
        name: ".gitlab-ci",
        runDate: "2026-01-05T15:30:00Z",
        durationMinutes: 0.67,
        cpuUsage: 189.43,
        memoryUsage: 0.23,
        carbonKg: 0.000923,
        projectId: 3,
      },
      {
        id: 10,
        name: ".gitlab-ci",
        runDate: "2026-01-06T08:00:00Z",
        durationMinutes: 0.71,
        cpuUsage: 198.76,
        memoryUsage: 0.25,
        carbonKg: 0.000987,
        projectId: 3,
      },
    ],
  },
]
