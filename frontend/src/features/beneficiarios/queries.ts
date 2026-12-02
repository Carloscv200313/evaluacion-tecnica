import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { apiRequest } from '../../services/api'
import type { Beneficiario, BeneficiarioRequest, DocumentoIdentidad } from '../../types/beneficiario'

export const beneficiarioKeys = {
  all: ['beneficiarios'] as const,
  list: ['beneficiarios', 'lista'] as const,
  detail: (id: number) => ['beneficiarios', 'detalle', id] as const,
}

export const documentoKeys = { active: ['documentos-identidad', 'activos'] as const }

export function useBeneficiarios() {
  return useQuery({
    queryKey: beneficiarioKeys.list,
    queryFn: ({ signal }) => apiRequest<Beneficiario[]>('/beneficiarios', { signal }),
  })
}

export function useBeneficiario(id: number | undefined) {
  return useQuery({
    queryKey: beneficiarioKeys.detail(id ?? 0),
    queryFn: ({ signal }) => apiRequest<Beneficiario>(`/beneficiarios/${id}`, { signal }),
    enabled: id !== undefined,
    staleTime: 0,
  })
}

export function useDocumentosIdentidad() {
  return useQuery({
    queryKey: documentoKeys.active,
    queryFn: ({ signal }) => apiRequest<DocumentoIdentidad[]>('/documentos-identidad', { signal }),
    staleTime: 60_000,
  })
}

export function useCrearBeneficiario() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (data: BeneficiarioRequest) => apiRequest<Beneficiario>('/beneficiarios', {
      method: 'POST', body: JSON.stringify(data),
    }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: beneficiarioKeys.all }),
  })
}

export function useActualizarBeneficiario() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: ({ id, data }: { id: number; data: BeneficiarioRequest }) => apiRequest<Beneficiario>(`/beneficiarios/${id}`, {
      method: 'PUT', body: JSON.stringify(data),
    }),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: beneficiarioKeys.all }),
  })
}

export function useEliminarBeneficiario() {
  const queryClient = useQueryClient()
  return useMutation({
    mutationFn: (id: number) => apiRequest<void>(`/beneficiarios/${id}`, { method: 'DELETE' }),
    onSuccess: (_, id) => {
      queryClient.removeQueries({ queryKey: beneficiarioKeys.detail(id) })
      return queryClient.invalidateQueries({ queryKey: beneficiarioKeys.list })
    },
  })
}
