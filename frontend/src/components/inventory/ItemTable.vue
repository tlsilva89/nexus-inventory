<template>
  <div>
    <!-- Toolbar -->
    <div class="flex items-center justify-between mb-4">
      <div class="relative">
        <MagnifyingGlassIcon class="absolute left-3.5 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
        <input
          v-model="search" type="text"
          class="pl-10 pr-4 py-2.5 bg-white border border-slate-200 rounded-xl text-sm text-slate-900
                 placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all w-64"
          placeholder="Buscar por nome ou local..."
        />
      </div>
      <button @click="$emit('add')"
        class="flex items-center gap-2 text-white text-sm font-semibold px-4 py-2.5 rounded-xl transition-all"
        style="background:linear-gradient(135deg,#4f46e5,#6366f1);box-shadow:0 4px 12px rgba(79,70,229,.3);">
        <PlusIcon class="w-4 h-4" />
        Novo item
      </button>
    </div>

    <!-- Table card -->
    <div class="bg-white rounded-2xl border border-slate-200/80 shadow-sm overflow-hidden">
      <div class="overflow-x-auto">
        <table class="w-full text-sm">
          <thead>
            <tr class="border-b border-slate-100" style="background:#f8fafc;">
              <th class="th">Item</th>
              <th class="th">Unidade</th>
              <th class="th text-right">Qtd. Atual</th>
              <th class="th text-right">Mín.</th>
              <th class="th">Localização</th>
              <th class="th">Validade</th>
              <th class="th text-center">Status</th>
              <th class="th w-20"></th>
            </tr>
          </thead>
          <tbody class="divide-y divide-slate-100">

            <!-- Loading skeleton -->
            <tr v-if="loading">
              <td colspan="8" class="px-5 py-10 text-center">
                <div class="flex flex-col items-center gap-3">
                  <svg class="animate-spin w-6 h-6 text-indigo-500" viewBox="0 0 24 24" fill="none">
                    <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"/>
                    <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"/>
                  </svg>
                  <span class="text-sm text-slate-400">Carregando itens...</span>
                </div>
              </td>
            </tr>

            <!-- Empty state -->
            <tr v-else-if="!filtered.length">
              <td colspan="8" class="px-5 py-12 text-center">
                <ArchiveBoxIcon class="w-10 h-10 text-slate-300 mx-auto mb-2.5" />
                <p class="text-sm font-medium text-slate-500">Nenhum item encontrado</p>
                <p class="text-xs text-slate-400 mt-1">Cadastre um novo item clicando em "Novo item"</p>
              </td>
            </tr>

            <!-- Rows -->
            <tr v-else v-for="item in filtered" :key="item.id"
              class="hover:bg-slate-50/60 transition-colors group">
              <td class="td">
                <p class="font-semibold text-slate-900">{{ item.name }}</p>
                <p v-if="item.description" class="text-xs text-slate-400 truncate max-w-50 mt-0.5">
                  {{ item.description }}
                </p>
              </td>
              <td class="td">
                <span class="text-xs font-medium px-2 py-0.5 bg-slate-100 text-slate-600 rounded-md">
                  {{ item.unit }}
                </span>
              </td>
              <td class="td text-right font-mono font-semibold text-slate-900">{{ formatQty(item.quantity) }}</td>
              <td class="td text-right font-mono text-slate-400 text-xs">{{ formatQty(item.minimumStock) }}</td>
              <td class="td text-xs text-slate-500">{{ item.location ?? '—' }}</td>

              <!-- Validade -->
              <td class="td text-xs">
                <template v-if="item.category === 'CHEMICAL' && item.expirationDate">
                  <span :class="expiryClass(item.expirationDate)"
                    class="inline-flex items-center gap-1 px-2 py-0.5 rounded-full font-medium">
                    <span class="w-1.5 h-1.5 rounded-full" :class="expiryDot(item.expirationDate)" />
                    {{ fmtDate(item.expirationDate) }}
                  </span>
                </template>
                <span v-else-if="item.category === 'CHEMICAL'"
                  class="text-red-500 font-semibold">Sem validade</span>
                <span v-else class="text-slate-300">—</span>
              </td>

              <!-- Status -->
              <td class="td text-center">
                <span :class="statusClass(item.stockStatus)"
                  class="inline-flex items-center gap-1.5 px-2.5 py-0.5 rounded-full text-xs font-semibold">
                  <span class="w-1.5 h-1.5 rounded-full" :class="statusDot(item.stockStatus)" />
                  {{ statusLabel(item.stockStatus) }}
                </span>
              </td>

              <!-- Actions -->
              <td class="td">
                <div class="flex items-center justify-end gap-0.5 opacity-0 group-hover:opacity-100 transition-opacity">
                  <button @click="$emit('edit', item)" title="Editar"
                    class="p-1.5 rounded-lg text-slate-400 hover:text-indigo-600 hover:bg-indigo-50 transition-colors">
                    <PencilSquareIcon class="w-4 h-4" />
                  </button>
                  <button @click="$emit('delete', item)" title="Excluir"
                    class="p-1.5 rounded-lg text-slate-400 hover:text-red-600 hover:bg-red-50 transition-colors">
                    <TrashIcon class="w-4 h-4" />
                  </button>
                </div>
              </td>
            </tr>
          </tbody>
        </table>
      </div>

      <div v-if="filtered.length" class="px-5 py-2.5 border-t border-slate-100 bg-slate-50/50">
        <p class="text-xs text-slate-400">
          {{ filtered.length }} {{ filtered.length === 1 ? 'item' : 'itens' }}
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { MagnifyingGlassIcon, PlusIcon, PencilSquareIcon, TrashIcon, ArchiveBoxIcon } from '@heroicons/vue/24/outline'
import type { InventoryItem } from '@/types'

const props = defineProps<{ items: InventoryItem[]; loading: boolean }>()
defineEmits<{ add: []; edit: [item: InventoryItem]; delete: [item: InventoryItem] }>()

const search = ref('')
const today  = new Date().toISOString().slice(0, 10)

const filtered = computed(() => {
  if (!search.value) return props.items
  const q = search.value.toLowerCase()
  return props.items.filter(i =>
    i.name.toLowerCase().includes(q) || (i.location ?? '').toLowerCase().includes(q)
  )
})

const formatQty = (n: number) =>
  Number.isInteger(n) ? n.toString() : n.toFixed(3).replace(/\.?0+$/, '')

const fmtDate = (d: string) => {
  const [y, m, day] = d.split('-')
  return `${day}/${m}/${y}`
}

const expiryClass = (d: string) => {
  if (d < today) return 'bg-red-100 text-red-700'
  const days = (new Date(d).getTime() - Date.now()) / 86400000
  return days <= 30 ? 'bg-amber-100 text-amber-700' : 'bg-green-100 text-green-700'
}

const expiryDot = (d: string) => {
  if (d < today) return 'bg-red-500'
  const days = (new Date(d).getTime() - Date.now()) / 86400000
  return days <= 30 ? 'bg-amber-500' : 'bg-green-500'
}

const statusClass = (s: string) =>
  ({ OK: 'bg-green-100 text-green-700', LOW_STOCK: 'bg-amber-100 text-amber-700', OUT_OF_STOCK: 'bg-red-100 text-red-700' }[s] ?? 'bg-slate-100 text-slate-600')

const statusDot = (s: string) =>
  ({ OK: 'bg-green-500', LOW_STOCK: 'bg-amber-500', OUT_OF_STOCK: 'bg-red-500' }[s] ?? 'bg-slate-400')

const statusLabel = (s: string) =>
  ({ OK: 'Normal', LOW_STOCK: 'Baixo', OUT_OF_STOCK: 'Esgotado' }[s] ?? s)
</script>

<style scoped>
@reference "tailwindcss";
.th { @apply text-left px-5 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider whitespace-nowrap; }
.td { @apply px-5 py-3.5; }
</style>
