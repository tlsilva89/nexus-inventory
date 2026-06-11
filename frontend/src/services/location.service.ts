import api from './api'
import type { Location, CreateLocationRequest, UpdateLocationRequest } from '@/types'

export const locationService = {
  async getAll(includeInactive = false): Promise<Location[]> {
    const res = await api.get('/locations', { params: { includeInactive } })
    return res.data.data ?? res.data
  },

  async create(request: CreateLocationRequest): Promise<{ id: string }> {
    const res = await api.post('/locations', request)
    return res.data.data ?? res.data
  },

  async update(id: string, request: UpdateLocationRequest): Promise<void> {
    await api.put(`/locations/${id}`, request)
  },

  async remove(id: string): Promise<void> {
    await api.delete(`/locations/${id}`)
  },
}
