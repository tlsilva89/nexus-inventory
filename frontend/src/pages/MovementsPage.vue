<template>
  <div>
    <AppHeader title="Movimentação" subtitle="Registre entradas e saídas do estoque" />

    <div class="p-6 space-y-6">
      <div class="grid grid-cols-1 lg:grid-cols-2 gap-6">

        <!-- Entrada -->
        <div class="bg-white rounded-2xl border border-slate-200/80 shadow-sm overflow-hidden">
          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100">
            <div class="w-8 h-8 rounded-xl flex items-center justify-center"
              style="background:linear-gradient(135deg,#16a34a,#22c55e);">
              <ArrowDownTrayIcon class="w-4 h-4 text-white" />
            </div>
            <h3 class="text-sm font-semibold text-slate-900">Registrar Entrada</h3>
          </div>

          <form @submit.prevent="submitEntry" class="p-6 space-y-4">
            <div>
              <label class="lbl">Motivo *</label>
              <select v-model="entryForm.reason" required class="field">
                <option value="">Selecione...</option>
                <option value="PURCHASE">Compra</option>
                <option value="RETURN">Devolução</option>
                <option value="ADJUSTMENT">Ajuste de estoque</option>
              </select>
            </div>
            <div>
              <label class="lbl">Nº Referência</label>
              <input v-model="entryForm.referenceCode" type="text" class="field" placeholder="NF, pedido..." />
            </div>

            <div class="border border-slate-200 rounded-xl p-4 space-y-3">
              <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider">Itens</p>
              <div v-for="(item, i) in entryForm.items" :key="i"
                class="grid items-end gap-2" style="grid-template-columns:1fr 90px auto;">
                <div>
                  <label class="lbl text-xs">Item *</label>
                  <select v-model="item.itemId" required class="field text-xs">
                    <option value="">Selecione...</option>
                    <option v-for="inv in allItems" :key="inv.id" :value="inv.id">
                      {{ inv.name }} ({{ inv.unit }})
                    </option>
                  </select>
                </div>
                <div>
                  <label class="lbl text-xs">Qtd *</label>
                  <input v-model.number="item.quantity" type="number" min="0.001" step="0.001"
                    required class="field text-xs" placeholder="0" />
                </div>
                <button type="button" @click="entryForm.items.splice(i, 1)"
                  class="mb-0.5 p-1.5 text-slate-400 hover:text-red-500 hover:bg-red-50 rounded-lg transition-colors">
                  <TrashIcon class="w-4 h-4" />
                </button>
              </div>
              <button type="button" @click="entryForm.items.push({ itemId: '', quantity: 1 })"
                class="flex items-center gap-1.5 text-sm text-indigo-600 hover:text-indigo-700 font-medium transition-colors">
                <PlusIcon class="w-4 h-4" /> Adicionar item
              </button>
            </div>

            <div>
              <label class="lbl">Observações</label>
              <textarea v-model="entryForm.notes" rows="2" class="field resize-none" />
            </div>

            <button type="submit" :disabled="entryLoading"
              class="w-full text-white font-semibold py-2.5 rounded-xl text-sm disabled:opacity-50 transition-all"
              style="background:linear-gradient(135deg,#16a34a,#22c55e);">
              {{ entryLoading ? 'Registrando...' : 'Registrar entrada' }}
            </button>
          </form>
        </div>

        <!-- Saída -->
        <div class="bg-white rounded-2xl border border-slate-200/80 shadow-sm overflow-hidden">
          <div class="flex items-center gap-3 px-6 py-4 border-b border-slate-100">
            <div class="w-8 h-8 rounded-xl flex items-center justify-center"
              style="background:linear-gradient(135deg,#ea580c,#f97316);">
              <ArrowUpTrayIcon class="w-4 h-4 text-white" />
            </div>
            <h3 class="text-sm font-semibold text-slate-900">Registrar Saída</h3>
          </div>

          <form @submit.prevent="submitExit" class="p-6 space-y-4">
            <div>
              <label class="lbl">Motivo *</label>
              <select v-model="exitForm.reason" required class="field">
                <option value="">Selecione...</option>
                <option value="LOAN">Empréstimo (ferramenta)</option>
                <option value="CONSUMPTION">Consumo</option>
                <option value="ADJUSTMENT">Ajuste de estoque</option>
              </select>
            </div>

            <div class="border border-slate-200 rounded-xl p-4 space-y-3">
              <p class="text-xs font-semibold text-slate-500 uppercase tracking-wider">Itens</p>
              <div v-for="(item, i) in exitForm.items" :key="i"
                class="space-y-2 pb-3 border-b border-slate-100 last:border-0 last:pb-0">
                <div class="grid items-end gap-2" style="grid-template-columns:1fr 90px auto;">
                  <div>
                    <label class="lbl text-xs">Item *</label>
                    <select v-model="item.itemId" required class="field text-xs">
                      <option value="">Selecione...</option>
                      <option v-for="inv in allItems" :key="inv.id" :value="inv.id">
                        {{ inv.name }} ({{ inv.quantity }} {{ inv.unit }})
                      </option>
                    </select>
                  </div>
                  <div>
                    <label class="lbl text-xs">Qtd *</label>
                    <input v-model.number="item.quantity" type="number" min="0.001" step="0.001"
                      required class="field text-xs" />
                  </div>
                  <button type="button" @click="exitForm.items.splice(i, 1)"
                    class="mb-0.5 p-1.5 text-slate-400 hover:text-red-500 hover:bg-red-50 rounded-lg transition-colors">
                    <TrashIcon class="w-4 h-4" />
                  </button>
                </div>
                <div v-if="exitForm.reason === 'LOAN'" class="grid grid-cols-2 gap-2">
                  <div>
                    <label class="lbl text-xs">Tomador *</label>
                    <input v-model="item.borrowerName" type="text" required class="field text-xs" placeholder="Nome do tomador" />
                  </div>
                  <div>
                    <label class="lbl text-xs">Devolução prevista</label>
                    <input v-model="item.expectedReturnAt" type="date" class="field text-xs" />
                  </div>
                </div>
              </div>
              <button type="button" @click="exitForm.items.push({ itemId: '', quantity: 1 })"
                class="flex items-center gap-1.5 text-sm text-indigo-600 hover:text-indigo-700 font-medium transition-colors">
                <PlusIcon class="w-4 h-4" /> Adicionar item
              </button>
            </div>

            <div>
              <label class="lbl">Observações</label>
              <textarea v-model="exitForm.notes" rows="2" class="field resize-none" />
            </div>

            <button type="submit" :disabled="exitLoading"
              class="w-full text-white font-semibold py-2.5 rounded-xl text-sm disabled:opacity-50 transition-all"
              style="background:linear-gradient(135deg,#ea580c,#f97316);">
              {{ exitLoading ? 'Registrando...' : 'Registrar saída' }}
            </button>
          </form>
        </div>
      </div>

      <!-- Histórico recente -->
      <div class="bg-white rounded-2xl border border-slate-200/80 shadow-sm overflow-hidden">
        <div class="flex items-center gap-2 px-6 py-4 border-b border-slate-100">
          <ClockIcon class="w-4 h-4 text-slate-400" />
          <h3 class="text-sm font-semibold text-slate-900">Histórico recente</h3>
        </div>

        <div v-if="movementsLoading" class="p-6 space-y-3">
          <div v-for="n in 4" :key="n" class="h-12 bg-slate-100 rounded-xl animate-pulse" />
        </div>
        <div v-else-if="!movements.length" class="p-10 text-center">
          <ClockIcon class="w-8 h-8 text-slate-300 mx-auto mb-2" />
          <p class="text-sm text-slate-400">Nenhuma movimentação registrada.</p>
        </div>
        <div v-else class="divide-y divide-slate-100">
          <div v-for="m in movements.slice(0, 10)" :key="m.id"
            class="flex items-center gap-4 px-6 py-3.5 hover:bg-slate-50/70 transition-colors">
            <span class="text-xs font-semibold px-2.5 py-1 rounded-full shrink-0"
              :class="m.movementType === 'ENTRY'
                ? 'bg-green-100 text-green-700'
                : 'bg-orange-100 text-orange-700'">
              {{ m.movementType === 'ENTRY' ? '↓ Entrada' : '↑ Saída' }}
            </span>
            <div class="flex-1 min-w-0">
              <p class="text-sm font-medium text-slate-900 truncate">
                {{ m.items.map((i: any) => i.itemName || 'Item').join(', ') }}
              </p>
              <p class="text-xs text-slate-400">{{ reasonLabel(m.reason) }} · {{ fmtDate(m.performedAt) }}</p>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useToast } from 'vue-toastification'
import { ArrowDownTrayIcon, ArrowUpTrayIcon, PlusIcon, TrashIcon, ClockIcon } from '@heroicons/vue/24/outline'
import AppHeader from '@/components/layout/AppHeader.vue'
import { movementService } from '@/services/movement.service'
import { inventoryService } from '@/services/inventory.service'
import type { InventoryItem, MovementResponse } from '@/types'

const toast = useToast()
const allItems         = ref<InventoryItem[]>([])
const movements        = ref<MovementResponse[]>([])
const movementsLoading = ref(false)
const entryLoading     = ref(false)
const exitLoading      = ref(false)

const entryForm = ref({
  reason: '', referenceCode: '', notes: '',
  items: [{ itemId: '', quantity: 1 }] as { itemId: string; quantity: number }[]
})

const exitForm = ref({
  reason: '', notes: '',
  items: [{ itemId: '', quantity: 1, borrowerName: '', expectedReturnAt: '' }] as any[]
})

const reasonLabel = (r: string) =>
  ({ PURCHASE: 'Compra', LOAN: 'Empréstimo', CONSUMPTION: 'Consumo', RETURN: 'Devolução', ADJUSTMENT: 'Ajuste' }[r] ?? r)

const fmtDate = (d: string) =>
  new Date(d).toLocaleString('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })

async function loadData() {
  movementsLoading.value = true
  const [items, mvs] = await Promise.all([inventoryService.getAll(), movementService.getAll()])
  allItems.value  = items
  movements.value = mvs
  movementsLoading.value = false
}

async function submitEntry() {
  entryLoading.value = true
  try {
    await movementService.registerEntry({
      reason:        entryForm.value.reason,
      referenceCode: entryForm.value.referenceCode || undefined,
      notes:         entryForm.value.notes || undefined,
      items:         entryForm.value.items
    })
    toast.success('Entrada registrada com sucesso!')
    entryForm.value = { reason: '', referenceCode: '', notes: '', items: [{ itemId: '', quantity: 1 }] }
    await loadData()
  } catch (e: any) {
    const msg = e.response?.data?.errors
      ? Object.values(e.response.data.errors).flat().join(' ')
      : (e.response?.data?.message ?? 'Erro ao registrar entrada.')
    toast.error(msg)
  } finally {
    entryLoading.value = false
  }
}

async function submitExit() {
  exitLoading.value = true
  try {
    await movementService.registerExit({
      reason: exitForm.value.reason,
      notes:  exitForm.value.notes || undefined,
      items:  exitForm.value.items.map((i: any) => ({
        itemId: i.itemId, quantity: i.quantity,
        borrowerName:    i.borrowerName    || undefined,
        expectedReturnAt: i.expectedReturnAt || undefined
      }))
    })
    toast.success('Saída registrada com sucesso!')
    exitForm.value = { reason: '', notes: '', items: [{ itemId: '', quantity: 1, borrowerName: '', expectedReturnAt: '' }] }
    await loadData()
  } catch (e: any) {
    const msg = e.response?.data?.errors
      ? Object.values(e.response.data.errors).flat().join(' ')
      : (e.response?.data?.message ?? 'Erro ao registrar saída.')
    toast.error(msg)
  } finally {
    exitLoading.value = false
  }
}

onMounted(loadData)
</script>

<style scoped>
@reference "tailwindcss";
.lbl   { @apply block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider; }
.field { @apply w-full px-3 py-2.5 bg-white border border-slate-200 rounded-xl text-sm text-slate-900
               placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all; }
</style>
