import api from './api'
import type { InventoryItem, CreateItemRequest, UpdateItemRequest } from '@/types'

export const inventoryService = {
  async getAll(category?: string): Promise<InventoryItem[]> {
    const params = category ? { category } : {}
    const res = await api.get('/inventory/items', { params })
    return res.data.data ?? res.data
  },

  async getById(id: string): Promise<InventoryItem> {
    const res = await api.get(`/inventory/items/${id}`)
    return res.data.data ?? res.data
  },

  async create(data: CreateItemRequest): Promise<{ id: string }> {
    const res = await api.post('/inventory/items', data)
    return res.data.data ?? res.data
  },

  async update(id: string, data: UpdateItemRequest): Promise<void> {
    await api.put(`/inventory/items/${id}`, data)
  },

  async remove(id: string): Promise<void> {
    await api.delete(`/inventory/items/${id}`)
  }
}
