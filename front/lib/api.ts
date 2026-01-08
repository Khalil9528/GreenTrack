// Dynamically construct API URL based on environment
const getApiUrl = () => {
  if (typeof window !== 'undefined') {
    // In browser: replace port in Gitpod URL or use localhost
    const origin = window.location.origin;
    if (origin.includes('gitpod.dev')) {
      // Gitpod URL format: https://3001-xxx.gitpod.dev -> https://5000-xxx.gitpod.dev
      return origin.replace(/\/\/\d+-/, '//5000-');
    }
    // Local development
    return origin.replace(/:\d+/, ':5000');
  }
  // Server-side
  return process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5000';
};

const API_URL = getApiUrl();

export interface Pipeline {
  id: number;
  name: string;
  runDate: string;
  durationMinutes: number;
  cpuUsage: number;
  memoryUsage: number;
  carbonKg: number;
  projectId: number;
  project?: Project;
}

export interface Project {
  id: number;
  name: string;
  url: string;
  createdAt: string;
  pipelines: Pipeline[];
}

export interface AddProjectRequest {
  gitUrl: string;
}

export const api = {
  async getProjects(): Promise<Project[]> {
    const response = await fetch(`${API_URL}/api/projects`);
    if (!response.ok) {
      throw new Error('Failed to fetch projects');
    }
    return response.json();
  },

  async getPipelines(): Promise<Pipeline[]> {
    const response = await fetch(`${API_URL}/api/pipelines`);
    if (!response.ok) {
      throw new Error('Failed to fetch pipelines');
    }
    return response.json();
  },

  async addProjectFromGit(gitUrl: string): Promise<string> {
    const response = await fetch(`${API_URL}/api/pipelines/add-from-git`, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
      },
      body: JSON.stringify(gitUrl),
    });
    
    if (!response.ok) {
      const error = await response.text();
      throw new Error(error || 'Failed to add project');
    }
    
    return response.text();
  },

  async getPipelineHistory(name: string): Promise<Pipeline[]> {
    const response = await fetch(`${API_URL}/api/pipelines/${encodeURIComponent(name)}/historique`);
    if (!response.ok) {
      throw new Error('Failed to fetch pipeline history');
    }
    return response.json();
  },

  async getPipelineHistoryById(id: number): Promise<Pipeline[]> {
    const response = await fetch(`${API_URL}/api/pipelines/${id}/history`);
    if (!response.ok) {
      throw new Error('Failed to fetch pipeline history');
    }
    return response.json();
  },
};
