<template>
  <div class="min-h-screen flex">
    <!-- Left branding panel -->
    <div class="hidden lg:flex w-[45%] flex-col justify-between p-12"
      style="background:linear-gradient(145deg,#0f172a 0%,#1e1b4b 55%,#1e0a3c 100%);">

      <div class="flex items-center gap-3">
        <div class="w-9 h-9 rounded-xl flex items-center justify-center"
          style="background:linear-gradient(135deg,#6366f1,#8b5cf6);box-shadow:0 4px 14px rgba(99,102,241,.4);">
          <CubeIcon class="w-5 h-5 text-white" />
        </div>
        <span class="text-white font-bold text-lg tracking-tight">Nexus Inventory</span>
      </div>

      <div>
        <h2 class="text-4xl font-bold text-white leading-snug mb-4">
          Controle total<br/>do seu estoque
        </h2>
        <p class="text-slate-400 text-base leading-relaxed mb-8">
          Gerencie ferramentas, produtos químicos e consumíveis com precisão, segurança e eficiência.
        </p>
        <div class="space-y-3">
          <div v-for="f in features" :key="f" class="flex items-center gap-3">
            <div class="w-5 h-5 rounded-full flex items-center justify-center shrink-0"
              style="background:rgba(99,102,241,.2);">
              <CheckIcon class="w-3 h-3 text-indigo-400" />
            </div>
            <span class="text-sm text-slate-400">{{ f }}</span>
          </div>
        </div>
      </div>

      <p class="text-xs" style="color:#334155;">© {{ currentYear }} Nexus Inventory · Todos os direitos reservados</p>
    </div>

    <!-- Right form panel -->
    <div class="flex-1 flex items-center justify-center p-8 bg-slate-50">
      <div class="w-full max-w-sm">

        <!-- Mobile logo -->
        <div class="lg:hidden flex flex-col items-center mb-8">
          <div class="w-12 h-12 rounded-2xl flex items-center justify-center mb-3"
            style="background:linear-gradient(135deg,#6366f1,#8b5cf6);">
            <CubeIcon class="w-6 h-6 text-white" />
          </div>
          <h1 class="text-xl font-bold text-slate-900">Nexus Inventory</h1>
        </div>

        <h2 class="text-2xl font-bold text-slate-900 mb-1">Bem-vindo de volta</h2>
        <p class="text-slate-500 text-sm mb-7">Entre com suas credenciais para continuar.</p>

        <form @submit.prevent="handleLogin" class="space-y-4">
          <div>
            <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Username</label>
            <input
              v-model="form.username" type="text" required autocomplete="username"
              class="w-full px-4 py-3 bg-white border border-slate-200 rounded-xl text-sm placeholder-slate-400
                     focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all"
              style="--tw-ring-color:rgba(99,102,241,.25);"
              placeholder="seu_usuario"
            />
          </div>
          <div>
            <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Senha</label>
            <div class="relative">
              <input
                v-model="form.password" :type="showPassword ? 'text' : 'password'"
                required autocomplete="current-password"
                class="w-full px-4 py-3 pr-11 bg-white border border-slate-200 rounded-xl text-sm placeholder-slate-400
                       focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all"
                placeholder="••••••••"
              />
              <button type="button" @click="showPassword = !showPassword"
                class="absolute right-3.5 top-1/2 -translate-y-1/2 text-slate-400 hover:text-slate-600 transition-colors">
                <EyeIcon v-if="!showPassword" class="w-4 h-4" />
                <EyeSlashIcon v-else class="w-4 h-4" />
              </button>
            </div>
          </div>

          <div v-if="errorMsg"
            class="flex items-center gap-2.5 text-sm text-red-700 bg-red-50 border border-red-200 rounded-xl px-4 py-3">
            <ExclamationCircleIcon class="w-4 h-4 shrink-0" />
            {{ errorMsg }}
          </div>

          <button type="submit" :disabled="loading"
            class="w-full text-white font-semibold py-3 rounded-xl transition-all duration-150 disabled:opacity-50 disabled:cursor-not-allowed text-sm mt-1"
            style="background:linear-gradient(135deg,#4f46e5 0%,#6366f1 100%);box-shadow:0 4px 14px rgba(79,70,229,.4);">
            <span v-if="!loading">Entrar no sistema</span>
            <span v-else class="flex items-center justify-center gap-2">
              <svg class="animate-spin w-4 h-4" viewBox="0 0 24 24" fill="none">
                <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"/>
                <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4z"/>
              </svg>
              Entrando...
            </span>
          </button>
        </form>

        <div class="flex flex-col items-center gap-2 mt-6">
          <RouterLink to="/register" class="text-sm font-semibold text-indigo-600 hover:text-indigo-700 transition-colors">
            Criar nova conta
          </RouterLink>
          <RouterLink to="/recover-password" class="text-xs text-slate-400 hover:text-slate-600 transition-colors">
            Esqueci minha senha
          </RouterLink>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { CubeIcon, EyeIcon, EyeSlashIcon, ExclamationCircleIcon, CheckIcon } from '@heroicons/vue/24/outline'

const currentYear = computed(() => new Date().getFullYear())
import { useAuthStore } from '@/store/auth.store'

const router       = useRouter()
const auth         = useAuthStore()
const loading      = ref(false)
const errorMsg     = ref('')
const showPassword = ref(false)
const form         = ref({ username: '', password: '' })

const features = [
  'Controle de ferramentas e empréstimos',
  'Gestão de produtos químicos com validade',
  'Relatórios completos e exportáveis',
  'Assistente de dados com IA local (Ollama)',
]

async function handleLogin() {
  errorMsg.value = ''
  loading.value  = true
  try {
    await auth.login(form.value)
    router.push('/dashboard')
  } catch (e: any) {
    errorMsg.value = e.response?.data?.message ?? 'Credenciais inválidas.'
  } finally {
    loading.value = false
  }
}
</script>
