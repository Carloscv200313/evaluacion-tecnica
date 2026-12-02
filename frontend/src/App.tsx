import { useState } from 'react'
import { Button } from './components/Button'
import { Icon } from './components/Icon'
import { StatusPanel } from './components/StatusPanel'
import { BeneficiarioModal } from './features/beneficiarios/BeneficiarioModal'
import type { BeneficiarioAction } from './features/beneficiarios/BeneficiarioModal'
import { BeneficiarioTable } from './features/beneficiarios/BeneficiarioTable'
import { useBeneficiarios } from './features/beneficiarios/queries'
import { errorMessage } from './services/api'

export default function App() {
  const beneficiarios = useBeneficiarios()
  const [action, setAction] = useState<BeneficiarioAction | null>(null)
  const [notice, setNotice] = useState<string | null>(null)

  function completeOperation(message: string) {
    setAction(null)
    setNotice(message)
  }

  return <>
    <a className="skip-link" href="#contenido">Ir al contenido</a>
    <header className="site-header"><div className="header-inner">
      <a className="brand" href="/" aria-label="PowerMas, inicio"><span className="brand-symbol" aria-hidden="true"><Icon name="people" /></span><span>Power<span className="brand-accent">Mas</span></span></a>
      <div className="header-divider" aria-hidden="true" /><span className="header-product">Gestión de beneficiarios</span>
      <span className="header-context">Programas sociales</span>
    </div></header>
    <main id="contenido" className="main-container">
      <div className="page-heading"><div><h1>Beneficiarios</h1><p>Administra la información de los beneficiarios de tus programas sociales.</p></div><Button onClick={() => setAction({ type: 'create' })}><Icon name="plus" />Nuevo beneficiario</Button></div>
      {notice && <div className="alert alert-success notice" role="status"><span>{notice}</span><button type="button" className="icon-button" aria-label="Cerrar notificación" onClick={() => setNotice(null)}><Icon name="close" /></button></div>}
      <section className="registry" aria-labelledby="registry-heading" aria-busy={beneficiarios.isPending}>
        <div className="registry-heading"><h2 id="registry-heading">Registro de beneficiarios</h2><div className="registry-status">{beneficiarios.isFetching && !beneficiarios.isPending ? <span>Actualizando…</span> : beneficiarios.data && <span>{beneficiarios.data.length} {beneficiarios.data.length === 1 ? 'beneficiario registrado' : 'beneficiarios registrados'}</span>}</div></div>
        {beneficiarios.isPending ? <StatusPanel title="Cargando beneficiarios…" loading />
          : beneficiarios.isError ? <StatusPanel title="No se pudieron cargar los beneficiarios" message={errorMessage(beneficiarios.error)} onRetry={() => { void beneficiarios.refetch() }} />
          : <BeneficiarioTable beneficiarios={beneficiarios.data} onView={id => setAction({ type: 'view', id })} onEdit={id => setAction({ type: 'edit', id })} onDelete={id => setAction({ type: 'delete', id })} onCreate={() => setAction({ type: 'create' })} />}
      </section>
      <p className="registry-note">Los formatos de identificación se validan según el tipo de documento y su país.</p>
    </main>
    <footer className="site-footer"><span>Grupo PowerMas</span><span>Sistema de Gestión de Beneficiarios</span></footer>
    {action && <BeneficiarioModal key={`${action.type}-${'id' in action ? action.id : 'new'}`} action={action} onClose={() => setAction(null)} onSuccess={completeOperation} />}
  </>
}
