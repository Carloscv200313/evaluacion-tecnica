import { useId } from 'react'
import type { ReactNode } from 'react'

interface FieldProps {
  label: string
  name: string
  children: (attributes: { id: string; 'aria-invalid': boolean; 'aria-describedby': string | undefined }) => ReactNode
  error?: string
  hint?: string
  className?: string
}

export function Field({ label, name, children, error, hint, className = '' }: FieldProps) {
  const fieldId = useId()
  const descriptionId = `${fieldId}-description`
  return <div className={`field ${className}`}>
    <label htmlFor={fieldId}>{label} <span aria-hidden="true">*</span></label>
    {children({ id: fieldId, 'aria-invalid': Boolean(error), 'aria-describedby': error || hint ? descriptionId : undefined })}
    {(error || hint) && <p id={descriptionId} className={error ? 'field-error' : 'field-hint'} data-field={name}>{error || hint}</p>}
  </div>
}
