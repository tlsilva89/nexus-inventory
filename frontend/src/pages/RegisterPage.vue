<template>
  <div class="min-h-screen bg-slate-50 flex items-center justify-center p-4">
    <div class="w-full max-w-lg">

      <!-- Header -->
      <div class="flex flex-col items-center mb-8">
        <div class="w-11 h-11 rounded-2xl flex items-center justify-center mb-3"
          style="background:linear-gradient(135deg,#6366f1,#8b5cf6);box-shadow:0 4px 14px rgba(99,102,241,.4);">
          <CubeIcon class="w-6 h-6 text-white" />
        </div>
        <h1 class="text-xl font-bold text-slate-900">Criar conta</h1>
        <p class="text-slate-400 text-sm mt-1">Nexus Inventory · Sistema de Estoque</p>
      </div>

      <!-- Card -->
      <div class="bg-white rounded-2xl shadow-sm border border-slate-200/80 p-8">
        <form @submit.prevent="handleSubmit" class="space-y-4">

          <div>
            <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Nome completo</label>
            <input v-model="form.fullName" type="text" required class="field" placeholder="João da Silva" />
          </div>

          <div class="grid grid-cols-2 gap-4">
            <div>
              <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Username</label>
              <input v-model="form.username" type="text" required class="field" placeholder="joao_silva" />
            </div>
            <div>
              <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Email</label>
              <input v-model="form.email" type="email" required class="field" placeholder="joao@empresa.com" />
            </div>
            <div>
              <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Senha</label>
              <input v-model="form.password" type="password" required class="field" placeholder="••••••••" />
              <p class="text-xs text-slate-400 mt-1">Mín. 8 chars, maiúscula, número e especial</p>
            </div>
            <div>
              <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Confirmar senha</label>
              <input v-model="form.confirmPassword" type="password" required class="field" placeholder="••••••••" />
            </div>
          </div>

          <!-- Divisor segurança -->
          <div class="flex items-center gap-3 py-1">
            <div class="flex-1 h-px bg-slate-100" />
            <span class="text-xs text-slate-400 font-medium px-2 bg-white shrink-0">Pergunta de segurança</span>
            <div class="flex-1 h-px bg-slate-100" />
          </div>

          <div>
            <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Pergunta</label>
            <select v-model="selectedQuestionId" required class="field">
              <option value="" disabled>Selecione uma pergunta...</option>
              <option v-for="q in catalog" :key="q.id" :value="q.id">{{ q.question }}</option>
            </select>
          </div>

          <div>
            <label class="block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider">Resposta</label>
            <input
              v-model="secretAnswer" type="text" required class="field"
              placeholder="Sua resposta secreta..." autocomplete="off"
            />
            <p class="text-xs text-slate-400 mt-1">Usada para recuperar sua senha. Não diferencia maiúsculas/minúsculas.</p>
          </div>

          <div v-if="errorMsg"
            class="flex items-center gap-2.5 text-sm text-red-700 bg-red-50 border border-red-200 rounded-xl px-4 py-3">
            <ExclamationCircleIcon class="w-4 h-4 shrink-0" />
            {{ errorMsg }}
          </div>

          <button type="submit" :disabled="loading"
            class="w-full text-white font-semibold py-3 rounded-xl text-sm disabled:opacity-50 disabled:cursor-not-allowed mt-1 transition-all"
            style="background:linear-gradient(135deg,#4f46e5 0%,#6366f1 100%);box-shadow:0 4px 14px rgba(79,70,229,.35);">
            {{ loading ? 'Criando conta...' : 'Criar conta' }}
          </button>
        </form>

        <p class="text-center text-sm text-slate-500 mt-5">
          Já tem conta?
          <RouterLink to="/login" class="font-semibold text-indigo-600 hover:text-indigo-700 transition-colors">
            Entrar
          </RouterLink>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { CubeIcon, ExclamationCircleIcon } from '@heroicons/vue/24/outline'
import { useAuthStore } from '@/store/auth.store'

const router   = useRouter()
const auth     = useAuthStore()
const loading  = ref(false)
const errorMsg = ref('')

const catalog = [
  { id: 1, question: 'Qual o nome do seu primeiro animal de estimação?' },
  { id: 2, question: 'Qual o nome da cidade onde você nasceu?' },
  { id: 3, question: 'Qual o nome do seu professor favorito?' },
  { id: 4, question: 'Qual o modelo do seu primeiro carro?' },
  { id: 5, question: 'Qual o nome do seu melhor amigo de infância?' }
]

const selectedQuestionId = ref<number | ''>('')
const secretAnswer       = ref('')
const form = ref({ username: '', email: '', fullName: '', password: '', confirmPassword: '' })

async function handleSubmit() {
  errorMsg.value = ''
  if (form.value.password !== form.value.confirmPassword) {
    errorMsg.value = 'As senhas não conferem.'
    return
  }
  if (!selectedQuestionId.value) {
    errorMsg.value = 'Selecione uma pergunta de segurança.'
    return
  }
  if (!secretAnswer.value.trim()) {
    errorMsg.value = 'Informe a resposta para a pergunta selecionada.'
    return
  }
  loading.value = true
  try {
    await auth.register({
      ...form.value,
      secretAnswers: [{ questionId: selectedQuestionId.value as number, answer: secretAnswer.value }]
    })
    router.push('/dashboard')
  } catch (e: any) {
    const errs = e.response?.data?.errors
    errorMsg.value = errs
      ? Object.values(errs).flat().join(' ')
      : (e.response?.data?.message ?? 'Erro ao criar conta.')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
@reference "tailwindcss";
.field {
  @apply w-full px-4 py-2.5 bg-white border border-slate-200 rounded-xl text-sm text-slate-900
         placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all;
  --tw-ring-color: rgba(99,102,241,.25);
}
</style>
