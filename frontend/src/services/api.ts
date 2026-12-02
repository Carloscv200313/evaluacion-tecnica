interface ApiProblem {
  title?: string
  detail?: string
  errors?: Record<string, string[]>
}

export class ApiError extends Error {
  readonly status: number
  readonly errors: Record<string, string[]>

  constructor(status: number, problem: ApiProblem) {
    super(problem.title || 'No se pudo completar la operación. Inténtalo nuevamente.')
    this.status = status
    this.errors = problem.errors ?? {}
  }
}

const apiUrl = (import.meta.env.VITE_API_URL || 'http://localhost:5226/api').replace(/\/$/, '')

export async function apiRequest<T>(path: string, options: RequestInit = {}): Promise<T> {
  let response: Response
  try {
    response = await fetch(`${apiUrl}${path}`, {
      ...options,
      headers: { 'Content-Type': 'application/json', ...options.headers },
    })
  } catch (error) {
    if (error instanceof Error && error.name === 'AbortError') throw error
    throw new Error('No se pudo conectar con el servidor. Comprueba tu conexión e inténtalo nuevamente.')
  }
  if (!response.ok) {
    const problem = await response.json().catch(() => ({})) as ApiProblem
    throw new ApiError(response.status, problem)
  }
  if (response.status === 204) return undefined as T
  return response.json() as Promise<T>
}

export function errorMessage(error: unknown): string {
  return error instanceof Error ? error.message : 'Ocurrió un error. Inténtalo nuevamente.'
}
