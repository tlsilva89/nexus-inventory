<template>
  <aside class="flex flex-col w-64 min-h-screen shrink-0" style="background:#0f172a;">

    <!-- Logo -->
    <div class="flex items-center gap-3 px-5 py-4 border-b" style="border-color:#1e293b;">
      <div class="w-8 h-8 rounded-xl flex items-center justify-center shrink-0"
        style="background:linear-gradient(135deg,#6366f1 0%,#8b5cf6 100%);box-shadow:0 4px 14px rgba(99,102,241,.4);">
        <CubeIcon class="w-4 h-4 text-white" />
      </div>
      <div class="min-w-0">
        <p class="text-sm font-bold text-white tracking-tight leading-none">Nexus Inventory</p>
        <p class="text-xs mt-0.5" style="color:#334155;">v1.0 · Estoque</p>


      </div>
    </div>

    <!-- Nav -->
    <nav class="flex-1 px-3 py-4 space-y-0.5">
      <RouterLink
        v-for="item in navItems"
        :key="item.to"
        :to="item.to"
        class="relative flex items-center gap-3 px-3 py-2.5 rounded-xl text-sm font-medium transition-all duration-150"
        :style="isActive(item.to)
          ? 'background:rgba(99,102,241,.18);'
          : ''">

        <!-- Active left bar -->
        <span v-if="isActive(item.to)"
          class="absolute left-0 top-1/2 -translate-y-1/2 w-0.5 h-5 rounded-r-full"
          style="background:#6366f1;" />

        <component :is="item.icon"
          class="w-4 h-4 shrink-0"
          :style="isActive(item.to) ? 'color:#a5b4fc;' : 'color:#475569;'" />

        <span :style="isActive(item.to) ? 'color:#c7d2fe;' : 'color:#64748b;'">
          {{ item.label }}
        </span>
      </RouterLink>
    </nav>

    <!-- Divider -->
    <div class="mx-4 h-px" style="background:#1e293b;" />

    <!-- User section -->
    <div class="px-3 py-3">
      <div class="flex items-center gap-3 px-2 py-2.5 rounded-xl"
        style="background:rgba(255,255,255,.03);">
        <div class="w-8 h-8 rounded-full shrink-0 flex items-center justify-center text-xs font-bold text-white"
          style="background:linear-gradient(135deg,#4f46e5,#7c3aed);">
          {{ userInitial }}
        </div>
        <div class="flex-1 min-w-0">
          <p class="text-xs font-semibold text-white truncate leading-none">{{ auth.user?.fullName }}</p>
          <p class="text-xs mt-0.5 truncate" style="color:#334155;">{{ roleLabel(auth.user?.role) }}</p>
        </div>
        <button @click="handleLogout" title="Sair"
          class="p-1 rounded-lg transition-colors hover:bg-white/10"
          style="color:#475569;">
          <ArrowRightOnRectangleIcon class="w-4 h-4" />
        </button>
      </div>
    </div>
  </aside>
</template>

<script setup lang="ts">
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import {
  Squares2X2Icon, ArchiveBoxIcon, ArrowsRightLeftIcon,
  ChartBarIcon, CubeIcon, ArrowRightOnRectangleIcon, MapPinIcon
} from '@heroicons/vue/24/outline'
import { useAuthStore } from '@/store/auth.store'

const auth   = useAuthStore()
const route  = useRoute()
const router = useRouter()

const navItems = [
  { to: '/dashboard',  label: 'Dashboard',      icon: Squares2X2Icon },
  { to: '/inventory',  label: 'Estoque',         icon: ArchiveBoxIcon },
  { to: '/locations',  label: 'Localizações',    icon: MapPinIcon },
  { to: '/movements',  label: 'Movimentação',    icon: ArrowsRightLeftIcon },
  { to: '/reports',    label: 'Relatórios',      icon: ChartBarIcon },
]

const isActive    = (path: string) => route.path.startsWith(path)
const userInitial = computed(() => auth.user?.fullName?.charAt(0).toUpperCase() ?? '?')
const roleLabel   = (r?: string) =>
  ({ ADMIN: 'Administrador', USER: 'Usuário', MANAGER: 'Gestor' }[r ?? ''] ?? r ?? '')

function handleLogout() {
  auth.logout()
  router.push('/login')
}
</script>
