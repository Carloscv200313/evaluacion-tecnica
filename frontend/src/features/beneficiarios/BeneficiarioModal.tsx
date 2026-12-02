import { useCallback, useRef, useState } from 'react'
import { Button } from '../../components/Button'
import { Modal } from '../../components/Modal'
import { StatusPanel } from '../../components/StatusPanel'
import { errorMessage } from '../../services/api'
import { BeneficiarioDetails } from './BeneficiarioDetails'
import { BeneficiarioForm } from './BeneficiarioForm'
import { useBeneficiario, useEliminarBeneficiario } from './queries'

export type BeneficiarioAction = { type: 'create' } | { type: 'view' | 'edit' | 'delete'; id: number }

export function BeneficiarioModal({ action, onClose, onSuccess }: {
  action: BeneficiarioAction
  onClose: () => void
  onSuccess: (message: string) => void
}) {
  const [formBusy, setFormBusy] = useState(false)
  const onBusyChange = useCallback((busy: boolean) => setFormBusy(busy), [])
  const beneficiario = useBeneficiario(action.type === 'create' ? undefined : action.id)
  const eliminar = useEliminarBeneficiario()
  const deleteLock = useRef(false)
  const titles = { create: 'Nuevo beneficiario', edit: 'Editar beneficiario', view: 'Información del beneficiario', delete: 'Eliminar beneficiario' }
  const busy = formBusy || eliminar.isPending

  async function confirmDelete() {
    if (action.type !== 'delete' || deleteLock.current) return
    deleteLock.current = true
    try {
      await eliminar.mutateAsync(action.id)
      onSuccess('El beneficiario se eliminó correctamente.')
    } catch {
      return
    } finally {
      deleteLock.current = false
    }
  }

  return <Modal title={titles[action.type]} description={action.type === 'create' || action.type === 'edit' ? 'Completa los datos personales y de identificación.' : undefined}
    onClose={onClose} busy={busy} compact={action.type === 'delete'}>
    {action.type === 'create' ? <BeneficiarioForm onSuccess={onSuccess} onCancel={onClose} onBusyChange={onBusyChange} />
      : beneficiario.isPending ? <StatusPanel title="Cargando beneficiario…" loading />
      : beneficiario.isError ? <StatusPanel title="No se pudo consultar el beneficiario" message={errorMessage(beneficiario.error)} onRetry={() => { void beneficiario.refetch() }} />
      : action.type === 'edit' ? <BeneficiarioForm beneficiario={beneficiario.data} onSuccess={onSuccess} onCancel={onClose} onBusyChange={onBusyChange} />
      : action.type === 'view' ? <><BeneficiarioDetails beneficiario={beneficiario.data} /><div className="modal-actions"><Button variant="secondary" onClick={onClose}>Cerrar</Button></div></>
      : <><div className="delete-body"><p>¿Deseas eliminar a <strong>{beneficiario.data.nombres} {beneficiario.data.apellidos}</strong>?</p><p className="muted">Su información se eliminará de forma permanente. Esta acción no se puede deshacer.</p>{eliminar.isError && <div className="alert alert-error" role="alert">{errorMessage(eliminar.error)}</div>}</div><div className="modal-actions"><Button variant="secondary" onClick={onClose} disabled={busy}>Cancelar</Button><Button variant="danger" onClick={() => { void confirmDelete() }} disabled={busy}>{busy ? 'Eliminando…' : 'Eliminar beneficiario'}</Button></div></>}
  </Modal>
}
