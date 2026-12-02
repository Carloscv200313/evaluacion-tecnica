import { useEffect, useRef } from 'react'
import { useForm, useWatch } from 'react-hook-form'
import type { Path } from 'react-hook-form'
import { Button } from '../../components/Button'
import { Field } from '../../components/Field'
import { StatusPanel } from '../../components/StatusPanel'
import { ApiError, errorMessage } from '../../services/api'
import type { Beneficiario, BeneficiarioRequest } from '../../types/beneficiario'
import { isValidBirthDate, todayDate } from '../../utils/dates'
import { useActualizarBeneficiario, useCrearBeneficiario, useDocumentosIdentidad } from './queries'

interface BeneficiarioFormProps {
  beneficiario?: Beneficiario
  onSuccess: (message: string) => void
  onCancel: () => void
  onBusyChange: (busy: boolean) => void
}

export function BeneficiarioForm({ beneficiario, onSuccess, onCancel, onBusyChange }: BeneficiarioFormProps) {
  const documentos = useDocumentosIdentidad()
  const crear = useCrearBeneficiario()
  const actualizar = useActualizarBeneficiario()
  const submitLock = useRef(false)
  const { register, control, handleSubmit, setError, clearErrors, trigger, getFieldState, formState: { errors, isSubmitting } } = useForm<BeneficiarioRequest>({
    defaultValues: {
      nombres: beneficiario?.nombres ?? '',
      apellidos: beneficiario?.apellidos ?? '',
      documentoIdentidadId: beneficiario?.documentoIdentidadId ?? 0,
      numeroDocumento: beneficiario?.numeroDocumento ?? '',
      fechaNacimiento: beneficiario?.fechaNacimiento ?? '',
      sexo: beneficiario?.sexo ?? '',
    },
    mode: 'onBlur',
    reValidateMode: 'onChange',
  })
  const documentoId = useWatch({ control, name: 'documentoIdentidadId' })
  const documento = documentos.data?.find(item => item.id === Number(documentoId))
  const busy = isSubmitting || crear.isPending || actualizar.isPending

  useEffect(() => { onBusyChange(busy) }, [busy, onBusyChange])
  useEffect(() => {
    const fieldState = getFieldState('numeroDocumento')
    if (fieldState.isDirty || fieldState.invalid) void trigger('numeroDocumento')
  }, [documentoId, documento?.longitud, documento?.soloNumeros, getFieldState, trigger])

  async function submit(data: BeneficiarioRequest) {
    if (submitLock.current) return
    submitLock.current = true
    clearErrors('root')
    try {
      if (beneficiario) await actualizar.mutateAsync({ id: beneficiario.id, data })
      else await crear.mutateAsync(data)
      onSuccess(beneficiario ? 'Los cambios del beneficiario se guardaron correctamente.' : 'El beneficiario se registró correctamente.')
    } catch (error) {
      if (error instanceof ApiError) {
        for (const [key, messages] of Object.entries(error.errors)) {
          const fieldName = `${key.charAt(0).toLowerCase()}${key.slice(1)}`
          if (['nombres', 'apellidos', 'documentoIdentidadId', 'numeroDocumento', 'fechaNacimiento', 'sexo'].includes(fieldName)) {
            setError(fieldName as Path<BeneficiarioRequest>, { type: 'server', message: messages.join(' ') })
          }
        }
        if (error.status === 409) setError('numeroDocumento', { type: 'server', message: error.message }, { shouldFocus: true })
      }
      setError('root', { message: errorMessage(error) })
    } finally {
      submitLock.current = false
    }
  }

  if (documentos.isPending) return <StatusPanel title="Cargando tipos de documento…" loading />
  if (documentos.isError) return <StatusPanel title="No se pudieron cargar los documentos" message={errorMessage(documentos.error)} onRetry={() => { void documentos.refetch() }} />
  if (!documentos.data.length) return <StatusPanel title="No hay tipos de documento activos" message="No es posible registrar beneficiarios hasta disponer de un documento activo." />

  return <form onSubmit={handleSubmit(submit)} noValidate aria-busy={busy}>
    <div className="form-body">
      <p className="form-instruction">Todos los campos son obligatorios.</p>
      {errors.root && <div className="alert alert-error" role="alert">{errors.root.message}</div>}
      {beneficiario && !documento && <div className="alert alert-info">El tipo de documento anterior ya no está activo. Selecciona uno activo para guardar los cambios.</div>}
      <fieldset disabled={busy} className="form-grid">
        <legend className="sr-only">Datos del beneficiario</legend>
        <Field label="Nombres" name="nombres" error={errors.nombres?.message}>
          {attributes => <input {...attributes} {...register('nombres', {
            required: 'Ingresa los nombres.',
            validate: value => value.trim().length > 0 || 'Los nombres no pueden contener solo espacios.',
            maxLength: { value: 100, message: 'Los nombres admiten hasta 100 caracteres.' },
          })} maxLength={100} autoComplete="given-name" placeholder="Ingresa los nombres" />}
        </Field>
        <Field label="Apellidos" name="apellidos" error={errors.apellidos?.message}>
          {attributes => <input {...attributes} {...register('apellidos', {
            required: 'Ingresa los apellidos.',
            validate: value => value.trim().length > 0 || 'Los apellidos no pueden contener solo espacios.',
            maxLength: { value: 100, message: 'Los apellidos admiten hasta 100 caracteres.' },
          })} maxLength={100} autoComplete="family-name" placeholder="Ingresa los apellidos" />}
        </Field>
        <Field label="Tipo de documento" name="documentoIdentidadId" className="field-full" error={errors.documentoIdentidadId?.message}>
          {attributes => <select {...attributes} {...register('documentoIdentidadId', {
            valueAsNumber: true,
            validate: value => documentos.data.some(item => item.id === value && item.activo) || 'Selecciona un tipo de documento activo.',
          })}>
            <option value={0}>Selecciona un tipo de documento</option>
            {documentos.data.map(item => <option key={item.id} value={item.id}>{item.abreviatura} — {item.nombre} · {item.pais}</option>)}
          </select>}
        </Field>
        <Field label="Número de documento" name="numeroDocumento" className="field-full" error={errors.numeroDocumento?.message}
          hint={documento ? `Formato esperado: exactamente ${documento.longitud} ${documento.soloNumeros ? 'dígitos del 0 al 9' : 'caracteres. Se permiten letras'}.` : 'Selecciona un tipo de documento para conocer el formato esperado.'}>
          {attributes => <input {...attributes} {...register('numeroDocumento', {
            required: 'Ingresa el número de documento.',
            validate: value => {
              if (!value.trim()) return 'El número de documento es obligatorio.'
              if (!documento) return 'Selecciona primero un tipo de documento activo.'
              if (value.length > 20) return 'El documento admite hasta 20 caracteres.'
              if (value.length !== documento.longitud) return `Ingresa exactamente ${documento.longitud} caracteres.`
              if (documento.soloNumeros && !/^[0-9]+$/.test(value)) return 'Este documento solo admite dígitos del 0 al 9.'
              return true
            },
          })} type="text" maxLength={20} inputMode={documento?.soloNumeros ? 'numeric' : 'text'} autoComplete="off" spellCheck={false} placeholder="Ingresa el número de documento" />}
        </Field>
        <Field label="Fecha de nacimiento" name="fechaNacimiento" error={errors.fechaNacimiento?.message}>
          {attributes => <input {...attributes} {...register('fechaNacimiento', {
            required: 'Ingresa la fecha de nacimiento.',
            validate: value => !isValidBirthDate(value) ? 'Ingresa una fecha válida.' : value <= todayDate() || 'La fecha de nacimiento no puede ser futura.',
          })} type="date" max={todayDate()} min="0001-01-01" autoComplete="bday" />}
        </Field>
        <Field label="Sexo" name="sexo" error={errors.sexo?.message}>
          {attributes => <select {...attributes} {...register('sexo', { validate: value => value === 'M' || value === 'F' || 'Selecciona el sexo.' })}>
            <option value="">Selecciona una opción</option><option value="F">Femenino</option><option value="M">Masculino</option>
          </select>}
        </Field>
      </fieldset>
    </div>
    <div className="modal-actions"><Button variant="secondary" onClick={onCancel} disabled={busy}>Cancelar</Button><Button type="submit" disabled={busy}>{busy ? 'Guardando…' : beneficiario ? 'Guardar cambios' : 'Registrar beneficiario'}</Button></div>
  </form>
}
