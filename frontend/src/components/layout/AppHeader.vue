<template>
  <header class="flex items-center justify-between px-6 py-4 bg-white border-b border-slate-200/80 shrink-0">
    <div>
      <h1 class="text-lg font-semibold text-slate-900 leading-none">{{ title }}</h1>
      <p v-if="subtitle" class="text-sm text-slate-400 mt-1">{{ subtitle }}</p>
    </div>
    <div class="flex items-center gap-2.5">
      <div class="flex items-center gap-2 text-xs text-slate-400 bg-slate-50 border border-slate-200 rounded-lg px-3 py-1.5">
        <CalendarDaysIcon class="w-3.5 h-3.5" />
        <span>{{ formattedDate }}</span>
      </div>
    </div>
  </header>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { CalendarDaysIcon } from '@heroicons/vue/24/outline'

defineProps<{ title: string; subtitle?: string }>()

const formattedDate = computed(() =>
  new Date().toLocaleDateString('pt-BR', {
    weekday: 'short', day: '2-digit', month: 'short', year: 'numeric'
  })
)
</script>
