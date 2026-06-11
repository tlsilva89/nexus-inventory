<template>
  <footer class="shrink-0 px-6 py-2.5 border-t border-slate-200/80 bg-white"
    style="font-size:11px;">
    <div class="flex items-center justify-between text-slate-400">
      <span>© {{ year }} Nexus Inventory · Todos os direitos reservados</span>
      <span style="color:#94a3b8;">Powered by <span class="font-semibold text-indigo-400">Digital Spark</span></span>
    </div>
  </footer>
</template>

<script setup lang="ts">
const year = new Date().getFullYear()
</script>
