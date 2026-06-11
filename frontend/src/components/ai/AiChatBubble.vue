<template>
  <div class="fixed bottom-6 right-6 z-40 flex flex-col items-end gap-3">

    <!-- Chat window -->
    <Transition
      enter-active-class="transition duration-200 ease-out"
      enter-from-class="opacity-0 translate-y-4 scale-95"
      enter-to-class="opacity-100 translate-y-0 scale-100"
      leave-active-class="transition duration-150 ease-in"
      leave-from-class="opacity-100 translate-y-0 scale-100"
      leave-to-class="opacity-0 translate-y-4 scale-95"
    >
      <AiChatWindow v-if="open" @close="open = false" />
    </Transition>

    <!-- FAB button -->
    <button
      @click="open = !open"
      class="w-14 h-14 rounded-full text-white flex items-center justify-center
             transition-all duration-200 hover:scale-105 active:scale-95"
      :style="open
        ? 'background:#1e293b;box-shadow:0 8px 25px rgba(0,0,0,.3);'
        : 'background:linear-gradient(135deg,#4f46e5,#7c3aed);box-shadow:0 8px 25px rgba(79,70,229,.4);'"
      :title="open ? 'Fechar assistente' : 'Abrir assistente de dados'"
    >
      <Transition mode="out-in"
        enter-active-class="transition duration-150"
        enter-from-class="opacity-0 rotate-90 scale-50"
        enter-to-class="opacity-100 rotate-0 scale-100"
        leave-active-class="transition duration-100"
        leave-from-class="opacity-100"
        leave-to-class="opacity-0">
        <XMarkIcon v-if="open" class="w-6 h-6" />
        <SparklesIcon v-else class="w-6 h-6" />
      </Transition>
    </button>

    <!-- Tooltip -->
    <Transition
      enter-active-class="transition duration-500 delay-1000"
      enter-from-class="opacity-0 translate-x-4"
      enter-to-class="opacity-100 translate-x-0"
    >
      <div v-if="showTooltip && !open"
        class="relative text-xs px-3 py-2 rounded-xl text-center max-w-48"
        style="background:#0f172a;color:#e2e8f0;box-shadow:0 4px 12px rgba(0,0,0,.3);">
        Pergunte ao seu<br/>
        <span style="color:#818cf8;" class="font-semibold">Data Assistant</span>
        <span class="absolute -right-1.5 bottom-3 w-3 h-3 rotate-45 rounded-sm"
          style="background:#0f172a;" />
      </div>
    </Transition>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { SparklesIcon, XMarkIcon } from '@heroicons/vue/24/outline'
import AiChatWindow from './AiChatWindow.vue'

const open        = ref(false)
const showTooltip = ref(false)

onMounted(() => {
  if (!sessionStorage.getItem('ai_tooltip_shown')) {
    showTooltip.value = true
    sessionStorage.setItem('ai_tooltip_shown', '1')
    setTimeout(() => { showTooltip.value = false }, 6000)
  }
})
</script>
