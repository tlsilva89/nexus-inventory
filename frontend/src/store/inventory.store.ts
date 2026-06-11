import { defineStore } from 'pinia'
import { ref } from 'vue'
import { inventoryService } from '@/services/inventory.service'
import type { InventoryItem, CreateItemRequest, UpdateItemRequest } from '@/types'

export const useInventoryStore = defineStore('inventory', () => {
  const items   = ref<InventoryItem[]>([])
  const loading = ref(false)

  async function fetchItems(category?: string) {
    loading.value = true
    try {
      items.value = await inventoryService.getAll(category)
    } finally {
      loading.value = false
    }
  }

  async function createItem(data: CreateItemRequest): Promise<string> {
    const res = await inventoryService.create(data)
    await fetchItems()
    return res.id
  }

  async function updateItem(id: string, data: UpdateItemRequest) {
    await inventoryService.update(id, data)
    await fetchItems()
  }

  async function removeItem(id: string) {
    await inventoryService.remove(id)
    items.value = items.value.filter(i => i.id !== id)
  }

  return { items, loading, fetchItems, createItem, updateItem, removeItem }
})
