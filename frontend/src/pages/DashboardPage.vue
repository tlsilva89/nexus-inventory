<template>
  <div>
    <AppHeader
      :title="`Olá, ${firstName}`"
      subtitle="Resumo do estoque em tempo real"
    />

    <div class="p-6 space-y-6">
      <!-- Stat cards -->
      <div class="grid grid-cols-2 lg:grid-cols-4 gap-4">
        <div v-for="card in statCards" :key="card.label"
          class="bg-white rounded-2xl border border-slate-200/80 p-5 shadow-sm">
          <div class="flex items-start justify-between mb-4">
            <div class="w-10 h-10 rounded-xl flex items-center justify-center shrink-0"
              :style="`background:${card.iconBg};`">
              <component :is="card.icon" class="w-5 h-5" :style="`color:${card.iconColor};`" />
            </div>
            <span v-if="card.badge"
              class="text-xs font-semibold px-2 py-0.5 rounded-full"
              :style="`background:${card.badgeBg};color:${card.badgeColor};`">
              {{ card.badge }}
            </span>
          </div>
          <p class="text-2xl font-bold text-slate-900 leading-none">{{ card.value }}</p>
          <p class="text-xs text-slate-400 mt-1.5 font-medium">{{ card.label }}</p>
        </div>
      </div>

      <div class="grid grid-cols-1 lg:grid-cols-5 gap-6">
        <!-- Alert items — 2 cols -->
        <div class="lg:col-span-2 bg-white rounded-2xl border border-slate-200/80 shadow-sm p-5">
          <div class="flex items-center gap-2 mb-4">
            <ExclamationTriangleIcon class="w-4 h-4 text-amber-500" />
            <h3 class="text-sm font-semibold text-slate-900">Alertas de Estoque</h3>
            <span v-if="alertItems.length" class="ml-auto text-xs font-semibold bg-amber-50 text-amber-600 px-2 py-0.5 rounded-full">
              {{ alertItems.length }}
            </span>
          </div>

          <div v-if="loading" class="space-y-3">
            <div v-for="n in 4" :key="n" class="h-10 bg-slate-100 rounded-lg animate-pulse" />
          </div>
          <div v-else-if="!alertItems.length" class="flex flex-col items-center justify-center py-8 text-center">
            <CheckCircleIcon class="w-8 h-8 text-green-400 mb-2" />
            <p class="text-sm font-medium text-slate-500">Estoque em dia</p>
            <p class="text-xs text-slate-400 mt-0.5">Nenhum item em alerta</p>
          </div>
          <div v-else class="space-y-2">
            <div v-for="item in alertItems" :key="item.id"
              class="flex items-center justify-between p-3 rounded-xl bg-slate-50 hover:bg-slate-100 transition-colors">
              <div class="min-w-0 mr-2">
                <p class="text-sm font-medium text-slate-900 truncate">{{ item.name }}</p>
                <p class="text-xs text-slate-400">{{ catLabel(item.category) }}</p>
              </div>
              <div class="text-right shrink-0">
                <p class="text-sm font-bold"
                  :class="item.stockStatus === 'OUT_OF_STOCK' ? 'text-red-600' : 'text-amber-600'">
                  {{ item.currentQuantity }} {{ item.unit }}
                </p>
                <p class="text-xs text-slate-400">mín: {{ item.minimumStock }}</p>
              </div>
            </div>
          </div>
        </div>

        <!-- Category distribution — 3 cols -->
        <div class="lg:col-span-3 bg-white rounded-2xl border border-slate-200/80 shadow-sm p-5">
          <div class="flex items-center gap-2 mb-5">
            <ChartBarIcon class="w-4 h-4 text-indigo-500" />
            <h3 class="text-sm font-semibold text-slate-900">Distribuição por Categoria</h3>
          </div>

          <div v-if="loading" class="space-y-4">
            <div v-for="n in 3" :key="n" class="h-8 bg-slate-100 rounded-lg animate-pulse" />
          </div>
          <div v-else class="space-y-5">
            <div v-for="cat in categoryStats" :key="cat.label">
              <div class="flex items-center justify-between mb-1.5">
                <div class="flex items-center gap-2">
                  <div class="w-2.5 h-2.5 rounded-full" :style="`background:${cat.dot};`" />
                  <span class="text-sm font-medium text-slate-700">{{ cat.label }}</span>
                </div>
                <span class="text-sm font-semibold text-slate-900">{{ cat.count }}</span>
              </div>
              <div class="h-2 bg-slate-100 rounded-full overflow-hidden">
                <div class="h-full rounded-full transition-all duration-700 ease-out"
                  :style="`width:${cat.pct}%;background:${cat.dot};`" />
              </div>
              <p class="text-xs text-slate-400 mt-1">{{ cat.pct }}% do total</p>
            </div>
          </div>

          <RouterLink to="/inventory"
            class="mt-5 flex items-center justify-center gap-2 w-full border border-indigo-200 text-indigo-600 text-sm font-medium py-2.5 rounded-xl hover:bg-indigo-50 transition-colors">
            <ArchiveBoxIcon class="w-4 h-4" />
            Ver estoque completo
          </RouterLink>
        </div>
      </div>

      <!-- Quick actions -->
      <div class="grid grid-cols-1 sm:grid-cols-3 gap-4">
        <RouterLink to="/movements"
          class="group flex items-center gap-4 bg-white rounded-2xl border border-slate-200/80 p-4 shadow-sm hover:shadow-md hover:border-green-200 transition-all duration-200">
          <div class="w-10 h-10 rounded-xl flex items-center justify-center shrink-0"
            style="background:linear-gradient(135deg,#16a34a,#22c55e);">
            <ArrowDownTrayIcon class="w-5 h-5 text-white" />
          </div>
          <div>
            <p class="text-sm font-semibold text-slate-900">Registrar Entrada</p>
            <p class="text-xs text-slate-400">Compra ou devolução</p>
          </div>
          <ChevronRightIcon class="w-4 h-4 text-slate-300 ml-auto group-hover:text-slate-500 transition-colors" />
        </RouterLink>

        <RouterLink to="/movements"
          class="group flex items-center gap-4 bg-white rounded-2xl border border-slate-200/80 p-4 shadow-sm hover:shadow-md hover:border-orange-200 transition-all duration-200">
          <div class="w-10 h-10 rounded-xl flex items-center justify-center shrink-0"
            style="background:linear-gradient(135deg,#ea580c,#f97316);">
            <ArrowUpTrayIcon class="w-5 h-5 text-white" />
          </div>
          <div>
            <p class="text-sm font-semibold text-slate-900">Registrar Saída</p>
            <p class="text-xs text-slate-400">Empréstimo ou consumo</p>
          </div>
          <ChevronRightIcon class="w-4 h-4 text-slate-300 ml-auto group-hover:text-slate-500 transition-colors" />
        </RouterLink>

        <RouterLink to="/reports"
          class="group flex items-center gap-4 bg-white rounded-2xl border border-slate-200/80 p-4 shadow-sm hover:shadow-md hover:border-indigo-200 transition-all duration-200">
          <div class="w-10 h-10 rounded-xl flex items-center justify-center shrink-0"
            style="background:linear-gradient(135deg,#4f46e5,#8b5cf6);">
            <ChartBarIcon class="w-5 h-5 text-white" />
          </div>
          <div>
            <p class="text-sm font-semibold text-slate-900">Ver Relatórios</p>
            <p class="text-xs text-slate-400">Saldo e movimentações</p>
          </div>
          <ChevronRightIcon class="w-4 h-4 text-slate-300 ml-auto group-hover:text-slate-500 transition-colors" />
        </RouterLink>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import {
  ArchiveBoxIcon, ExclamationTriangleIcon, ChartBarIcon,
  ArrowDownTrayIcon, ArrowUpTrayIcon, CheckCircleIcon, ChevronRightIcon
} from '@heroicons/vue/24/outline'
import AppHeader from '@/components/layout/AppHeader.vue'
import { reportService } from '@/services/report.service'
import { useAuthStore } from '@/store/auth.store'
import type { BalanceReportItem } from '@/types'

const auth    = useAuthStore()
const balance = ref<BalanceReportItem[]>([])
const loading = ref(false)

const firstName      = computed(() => auth.user?.fullName?.split(' ')[0] ?? 'Usuário')
const totalItems     = computed(() => balance.value.length)
const lowStockItems  = computed(() => balance.value.filter(i => i.stockStatus === 'LOW_STOCK').length)
const outOfStock     = computed(() => balance.value.filter(i => i.stockStatus === 'OUT_OF_STOCK').length)
const okItems        = computed(() => balance.value.filter(i => i.stockStatus === 'OK').length)
const alertItems     = computed(() => balance.value.filter(i => i.stockStatus !== 'OK').slice(0, 8))

const statCards = computed(() => [
  {
    label: 'Total de itens', value: totalItems.value,
    icon: ArchiveBoxIcon, iconBg: '#eef2ff', iconColor: '#4f46e5',
    badge: undefined, badgeBg: '', badgeColor: '',
  },
  {
    label: 'Estoque normal', value: okItems.value,
    icon: CheckCircleIcon, iconBg: '#f0fdf4', iconColor: '#16a34a',
    badge: okItems.value ? 'OK' : undefined, badgeBg: '#f0fdf4', badgeColor: '#16a34a',
  },
  {
    label: 'Estoque baixo', value: lowStockItems.value,
    icon: ExclamationTriangleIcon, iconBg: '#fffbeb', iconColor: '#d97706',
    badge: lowStockItems.value ? 'Atenção' : undefined, badgeBg: '#fffbeb', badgeColor: '#d97706',
  },
  {
    label: 'Esgotados', value: outOfStock.value,
    icon: ExclamationTriangleIcon, iconBg: '#fef2f2', iconColor: '#dc2626',
    badge: outOfStock.value ? 'Crítico' : undefined, badgeBg: '#fef2f2', badgeColor: '#dc2626',
  },
])

const categoryStats = computed(() => {
  const total = totalItems.value || 1
  return [
    { key: 'TOOL',       label: 'Ferramentas', dot: '#4f46e5' },
    { key: 'CHEMICAL',   label: 'Químicos',    dot: '#0d9488' },
    { key: 'CONSUMABLE', label: 'Consumíveis', dot: '#7c3aed' },
  ].map(c => ({
    ...c,
    count: balance.value.filter(i => i.category === c.key).length,
    pct:   Math.round((balance.value.filter(i => i.category === c.key).length / total) * 100),
  }))
})

const catLabel = (c: string) =>
  ({ TOOL: 'Ferramenta', CHEMICAL: 'Químico', CONSUMABLE: 'Consumível' }[c] ?? c)

onMounted(async () => {
  loading.value = true
  balance.value = await reportService.getBalance().finally(() => { loading.value = false })
})
</script>
