<template>
  <div>
    <AppHeader title="Relatórios" subtitle="Saldo atual e histórico de movimentações" />

    <div class="p-6 space-y-5">
      <!-- Tabs -->
      <div class="flex gap-1 bg-white border border-slate-200/80 p-1 rounded-xl w-fit shadow-sm">
        <button v-for="tab in ['balance', 'movements']" :key="tab"
          @click="activeTab = tab as any"
          class="px-4 py-2 rounded-lg text-sm font-medium transition-all duration-150"
          :class="activeTab === tab
            ? 'bg-indigo-600 text-white shadow-sm'
            : 'text-slate-500 hover:text-slate-700 hover:bg-slate-50'">
          {{ tab === 'balance' ? 'Saldo Atual' : 'Movimentações' }}
        </button>
      </div>

      <!-- Filters -->
      <div class="flex flex-wrap items-end gap-4 bg-white rounded-2xl border border-slate-200/80 shadow-sm p-5">
        <div>
          <label class="lbl">Categoria</label>
          <select v-model="filters.category" class="field w-44">
            <option value="">Todas as categorias</option>
            <option value="TOOL">Ferramentas</option>
            <option value="CHEMICAL">Químicos</option>
            <option value="CONSUMABLE">Consumíveis</option>
          </select>
        </div>
        <template v-if="activeTab === 'movements'">
          <div>
            <label class="lbl">De</label>
            <input v-model="filters.from" type="date" class="field" />
          </div>
          <div>
            <label class="lbl">Até</label>
            <input v-model="filters.to" type="date" class="field" />
          </div>
        </template>
        <button @click="loadReport"
          class="flex items-center gap-2 text-white font-semibold px-5 py-2.5 rounded-xl text-sm transition-all"
          style="background:linear-gradient(135deg,#4f46e5,#6366f1);">
          <ChartBarIcon class="w-4 h-4" />
          Gerar relatório
        </button>
      </div>

      <!-- Loading -->
      <div v-if="loading" class="bg-white rounded-2xl border border-slate-200/80 shadow-sm p-10 text-center">
        <svg class="animate-spin w-6 h-6 mx-auto text-indigo-500 mb-3" viewBox="0 0 24 24" fill="none">
          <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"/>
          <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"/>
        </svg>
        <p class="text-sm text-slate-400">Gerando relatório...</p>
      </div>

      <!-- Saldo Atual -->
      <div v-else-if="activeTab === 'balance' && balanceData.length"
        class="bg-white rounded-2xl border border-slate-200/80 shadow-sm overflow-hidden">
        <div class="overflow-x-auto">
          <table class="w-full text-sm">
            <thead>
              <tr class="border-b border-slate-100" style="background:#f8fafc;">
                <th class="th">Item</th>
                <th class="th">Categoria</th>
                <th class="th text-right">Quantidade</th>
                <th class="th text-right">Mín.</th>
                <th class="th">Local</th>
                <th class="th text-center">Status</th>
                <th class="th">Atualizado</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-for="r in balanceData" :key="r.id"
                class="hover:bg-slate-50/70 transition-colors">
                <td class="td font-medium text-slate-900">{{ r.name }}</td>
                <td class="td">
                  <span class="text-xs px-2.5 py-1 rounded-full font-medium bg-indigo-50 text-indigo-700">
                    {{ catLabel(r.category) }}
                  </span>
                </td>
                <td class="td text-right font-mono font-semibold text-slate-900">{{ r.currentQuantity }} {{ r.unit }}</td>
                <td class="td text-right font-mono text-slate-400">{{ r.minimumStock }}</td>
                <td class="td text-slate-500 text-xs">{{ r.location ?? '—' }}</td>
                <td class="td text-center">
                  <span :class="statusClass(r.stockStatus)"
                    class="inline-flex items-center gap-1 px-2.5 py-0.5 rounded-full text-xs font-medium">
                    <span class="w-1.5 h-1.5 rounded-full" :class="statusDot(r.stockStatus)" />
                    {{ statusLabel(r.stockStatus) }}
                  </span>
                </td>
                <td class="td text-slate-400 text-xs">{{ fmtDate(r.lastUpdated) }}</td>
              </tr>
            </tbody>
          </table>
        </div>
        <div class="px-5 py-3 border-t border-slate-100 bg-slate-50/50 text-xs text-slate-400">
          {{ balanceData.length }} itens encontrados
        </div>
      </div>

      <!-- Movimentações -->
      <div v-else-if="activeTab === 'movements' && movementData.length"
        class="bg-white rounded-2xl border border-slate-200/80 shadow-sm overflow-hidden">
        <div class="overflow-x-auto">
          <table class="w-full text-sm">
            <thead>
              <tr class="border-b border-slate-100" style="background:#f8fafc;">
                <th class="th">Data</th>
                <th class="th">Tipo</th>
                <th class="th">Motivo</th>
                <th class="th">Item</th>
                <th class="th text-right">Quantidade</th>
                <th class="th">Responsável</th>
                <th class="th">Tomador</th>
              </tr>
            </thead>
            <tbody class="divide-y divide-slate-100">
              <tr v-for="r in movementData" :key="r.movementId + r.itemId"
                class="hover:bg-slate-50/70 transition-colors">
                <td class="td text-xs text-slate-500 whitespace-nowrap">{{ fmtDate(r.performedAt) }}</td>
                <td class="td">
                  <span class="text-xs font-semibold px-2.5 py-1 rounded-full"
                    :class="r.movementType === 'ENTRY'
                      ? 'bg-green-100 text-green-700'
                      : 'bg-orange-100 text-orange-700'">
                    {{ r.movementType === 'ENTRY' ? 'Entrada' : 'Saída' }}
                  </span>
                </td>
                <td class="td text-xs text-slate-500">{{ reasonLabel(r.reason) }}</td>
                <td class="td font-medium text-slate-900">{{ r.itemName }}</td>
                <td class="td text-right font-mono text-slate-900">{{ r.quantity }} {{ r.unit }}</td>
                <td class="td text-xs text-slate-500">{{ r.performedByName }}</td>
                <td class="td text-xs text-slate-500">{{ r.borrowerName ?? '—' }}</td>
              </tr>
            </tbody>
          </table>
        </div>
        <div class="px-5 py-3 border-t border-slate-100 bg-slate-50/50 text-xs text-slate-400">
          {{ movementData.length }} registros
        </div>
      </div>

      <!-- Empty state -->
      <div v-else-if="!loading && !balanceData.length && !movementData.length"
        class="bg-white rounded-2xl border border-slate-200/80 shadow-sm p-14 text-center">
        <ChartBarIcon class="w-10 h-10 text-slate-300 mx-auto mb-3" />
        <p class="text-sm font-medium text-slate-500">Nenhum dado para exibir</p>
        <p class="text-xs text-slate-400 mt-1">Clique em "Gerar relatório" para visualizar os dados.</p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { ChartBarIcon } from '@heroicons/vue/24/outline'
import AppHeader from '@/components/layout/AppHeader.vue'
import { reportService } from '@/services/report.service'
import type { BalanceReportItem, MovementReportItem } from '@/types'

const activeTab    = ref<'balance' | 'movements'>('balance')
const loading      = ref(false)
const balanceData  = ref<BalanceReportItem[]>([])
const movementData = ref<MovementReportItem[]>([])

const today    = new Date().toISOString().slice(0, 10)
const monthAgo = new Date(Date.now() - 30 * 86400000).toISOString().slice(0, 10)
const filters  = ref({ category: '', from: monthAgo, to: today })

async function loadReport() {
  loading.value = true
  try {
    if (activeTab.value === 'balance') {
      balanceData.value = await reportService.getBalance(filters.value.category || undefined)
    } else {
      movementData.value = await reportService.getMovements({
        from: filters.value.from, to: filters.value.to,
        category: filters.value.category || undefined
      })
    }
  } finally {
    loading.value = false
  }
}

const catLabel    = (c: string) => ({ TOOL: 'Ferramenta', CHEMICAL: 'Químico', CONSUMABLE: 'Consumível' }[c] ?? c)
const statusClass = (s: string) => ({ OK: 'bg-green-100 text-green-700', LOW_STOCK: 'bg-amber-100 text-amber-700', OUT_OF_STOCK: 'bg-red-100 text-red-700' }[s] ?? 'bg-slate-100 text-slate-600')
const statusDot   = (s: string) => ({ OK: 'bg-green-500', LOW_STOCK: 'bg-amber-500', OUT_OF_STOCK: 'bg-red-500' }[s] ?? 'bg-slate-400')
const statusLabel = (s: string) => ({ OK: 'Normal', LOW_STOCK: 'Baixo', OUT_OF_STOCK: 'Esgotado' }[s] ?? s)
const reasonLabel = (r: string) => ({ PURCHASE: 'Compra', LOAN: 'Empréstimo', CONSUMPTION: 'Consumo', RETURN: 'Devolução', ADJUSTMENT: 'Ajuste' }[r] ?? r)
const fmtDate     = (d: string) => new Date(d).toLocaleString('pt-BR', { day: '2-digit', month: '2-digit', year: 'numeric', hour: '2-digit', minute: '2-digit' })
</script>

<style scoped>
@reference "tailwindcss";
.lbl   { @apply block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider; }
.field { @apply px-3 py-2.5 bg-white border border-slate-200 rounded-xl text-sm text-slate-900
               placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all; }
.th    { @apply text-left px-5 py-3 text-xs font-semibold text-slate-500 uppercase tracking-wider; }
.td    { @apply px-5 py-3.5; }
</style>
