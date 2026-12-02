import { Button } from '../../components/Button'
import { Icon } from '../../components/Icon'
import { StatusPanel } from '../../components/StatusPanel'
import type { Beneficiario } from '../../types/beneficiario'
import { formatBirthDate } from '../../utils/dates'

export function BeneficiarioTable({ beneficiarios, onView, onEdit, onDelete, onCreate }: {
  beneficiarios: Beneficiario[]
  onView: (id: number) => void
  onEdit: (id: number) => void
  onDelete: (id: number) => void
  onCreate: () => void
}) {
  if (!beneficiarios.length) return <div className="empty-state">
    <div className="empty-icon"><Icon name="people" /></div>
    <StatusPanel title="Aún no hay beneficiarios" message="Registra el primer beneficiario para comenzar a gestionar su información." />
    <Button onClick={onCreate}><Icon name="plus" />Registrar primer beneficiario</Button>
  </div>

  return <div className="table-container">
    <table>
      <caption className="sr-only">Beneficiarios registrados y acciones para consultar, editar o eliminar cada registro.</caption>
      <thead><tr><th scope="col">Beneficiario</th><th scope="col">Documento</th><th scope="col">País</th><th scope="col">Nacimiento</th><th scope="col">Sexo</th><th scope="col" className="actions-heading">Acciones</th></tr></thead>
      <tbody>{beneficiarios.map(beneficiario => <tr key={beneficiario.id}>
        <td data-label="Beneficiario"><div className="person-name"><span>{beneficiario.nombres}</span><span>{beneficiario.apellidos}</span></div></td>
        <td data-label="Documento"><div className="document-cell"><span className="document-type" title={beneficiario.documentoNombre}>{beneficiario.documentoAbreviatura}</span><span className="tabular-nums">{beneficiario.numeroDocumento}</span></div></td>
        <td data-label="País">{beneficiario.pais}</td>
        <td data-label="Nacimiento" className="tabular-nums">{formatBirthDate(beneficiario.fechaNacimiento)}</td>
        <td data-label="Sexo">{beneficiario.sexo === 'F' ? 'Femenino' : 'Masculino'}</td>
        <td data-label="Acciones"><div className="row-actions">
          <button type="button" className="icon-button" aria-label={`Consultar a ${beneficiario.nombres} ${beneficiario.apellidos}`} title="Consultar" onClick={() => onView(beneficiario.id)}><Icon name="eye" /></button>
          <button type="button" className="icon-button" aria-label={`Editar a ${beneficiario.nombres} ${beneficiario.apellidos}`} title="Editar" onClick={() => onEdit(beneficiario.id)}><Icon name="edit" /></button>
          <button type="button" className="icon-button icon-danger" aria-label={`Eliminar a ${beneficiario.nombres} ${beneficiario.apellidos}`} title="Eliminar" onClick={() => onDelete(beneficiario.id)}><Icon name="trash" /></button>
        </div></td>
      </tr>)}</tbody>
    </table>
  </div>
}
