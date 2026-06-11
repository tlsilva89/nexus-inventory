import api from './api'
import type { MovementResponse, RegisterEntryRequest, RegisterExitRequest } from '@/types'

export const movementService = {
  async getAll(params?: {
    from?: string; to?: string; movementType?: string; category?: string
  }): Promise<MovementResponse[]> {
    const res = await api.get('/movements', { params })
    return res.data.data ?? res.data
  },

  async registerEntry(data: RegisterEntryRequest): Promise<{ id: string }> {
    const res = await api.post('/movements/entry', data)
    return res.data.data ?? res.data
  },

  async registerExit(data: RegisterExitRequest): Promise<{ id: string }> {
    const res = await api.post('/movements/exit', data)
    return res.data.data ?? res.data
  }
}
