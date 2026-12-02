import type { Beneficiario } from '../../types/beneficiario'
import { formatBirthDate } from '../../utils/dates'

export function BeneficiarioDetails({ beneficiario }: { beneficiario: Beneficiario }) {
  return <dl className="details-grid">
    <div><dt>Nombres</dt><dd>{beneficiario.nombres}</dd></div>
    <div><dt>Apellidos</dt><dd>{beneficiario.apellidos}</dd></div>
    <div className="field-full"><dt>Tipo de documento</dt><dd>{beneficiario.documentoNombre} ({beneficiario.documentoAbreviatura})</dd></div>
    <div><dt>Número de documento</dt><dd className="tabular-nums">{beneficiario.numeroDocumento}</dd></div>
    <div><dt>País del documento</dt><dd>{beneficiario.pais}</dd></div>
    <div><dt>Fecha de nacimiento</dt><dd>{formatBirthDate(beneficiario.fechaNacimiento)}</dd></div>
    <div><dt>Sexo</dt><dd>{beneficiario.sexo === 'F' ? 'Femenino' : 'Masculino'}</dd></div>
  </dl>
}
