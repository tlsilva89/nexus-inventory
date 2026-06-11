<template>
  <div class="flex h-screen overflow-hidden" style="background:#f1f5f9;">
    <AppSidebar />
    <div class="flex flex-col flex-1 overflow-hidden">
      <main class="flex-1 overflow-y-auto">
        <RouterView />
      </main>
      <AppFooter />
    </div>
    <AiChatBubble />
  </div>
</template>

<script setup lang="ts">
import AppSidebar from './AppSidebar.vue'
import AppFooter from './AppFooter.vue'
import AiChatBubble from '@/components/ai/AiChatBubble.vue'
</script>
