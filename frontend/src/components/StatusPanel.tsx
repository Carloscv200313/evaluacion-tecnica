import { Button } from './Button'

export function StatusPanel({ title, message, loading = false, onRetry }: {
  title: string
  message?: string
  loading?: boolean
  onRetry?: () => void
}) {
  return <div className="status-panel" role={onRetry ? 'alert' : 'status'}>
    {loading && <span className="loader" aria-hidden="true" />}
    <p className="status-title">{title}</p>
    {message && <p className="muted">{message}</p>}
    {onRetry && <Button variant="secondary" onClick={onRetry}>Volver a intentar</Button>}
  </div>
}
