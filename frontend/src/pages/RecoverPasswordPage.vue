<template>
  <div class="min-h-screen bg-slate-50 flex items-center justify-center p-4">
    <div class="w-full max-w-md">

      <div class="flex flex-col items-center mb-8">
        <div class="w-11 h-11 rounded-2xl flex items-center justify-center mb-3"
          style="background:linear-gradient(135deg,#6366f1,#8b5cf6);box-shadow:0 4px 14px rgba(99,102,241,.4);">
          <CubeIcon class="w-6 h-6 text-white" />
        </div>
        <h1 class="text-xl font-bold text-slate-900">Recuperar senha</h1>
      </div>

      <div class="bg-white rounded-2xl shadow-sm border border-slate-200/80 p-8">

        <!-- Passo 1: username -->
        <div v-if="step === 'username'">
          <h3 class="text-base font-semibold text-slate-900 mb-1">Informe seu username</h3>
          <p class="text-sm text-slate-400 mb-5">Vamos localizar sua conta.</p>
          <form @submit.prevent="loadQuestions" class="space-y-4">
            <div>
              <label class="lbl">Username</label>
              <input v-model="username" type="text" required class="field" placeholder="seu_usuario" />
            </div>
            <div v-if="errorMsg" class="text-sm text-red-700 bg-red-50 border border-red-200 rounded-xl px-4 py-3">
              {{ errorMsg }}
            </div>
            <button type="submit" :disabled="loading" class="btn-primary w-full">
              {{ loading ? 'Buscando...' : 'Continuar' }}
            </button>
          </form>
        </div>

        <!-- Passo 2: pergunta -->
        <div v-if="step === 'questions'">
          <h3 class="text-base font-semibold text-slate-900 mb-1">Pergunta secreta</h3>
          <p class="text-sm text-slate-400 mb-5">Responda para redefinir sua senha.</p>
          <form @submit.prevent="verifyAnswers" class="space-y-4">
            <div v-for="(q, i) in questions" :key="q.id" class="space-y-1.5">
              <label class="lbl">{{ q.question }}</label>
              <input v-model="answers[i].answer" type="text" required class="field"
                placeholder="Sua resposta..." autocomplete="off" />
            </div>
            <div v-if="errorMsg" class="text-sm text-red-700 bg-red-50 border border-red-200 rounded-xl px-4 py-3">
              {{ errorMsg }}
            </div>
            <button type="submit" :disabled="loading" class="btn-primary w-full">
              {{ loading ? 'Verificando...' : 'Verificar resposta' }}
            </button>
          </form>
        </div>

        <!-- Passo 3: nova senha -->
        <div v-if="step === 'newPassword'">
          <h3 class="text-base font-semibold text-slate-900 mb-1">Nova senha</h3>
          <p class="text-sm text-slate-400 mb-5">Defina uma senha forte.</p>
          <form @submit.prevent="handleRecover" class="space-y-4">
            <div>
              <label class="lbl">Nova senha</label>
              <input v-model="newPassword" type="password" required class="field" placeholder="••••••••" />
            </div>
            <div>
              <label class="lbl">Confirmar senha</label>
              <input v-model="confirmPassword" type="password" required class="field" placeholder="••••••••" />
            </div>
            <div v-if="errorMsg" class="text-sm text-red-700 bg-red-50 border border-red-200 rounded-xl px-4 py-3">
              {{ errorMsg }}
            </div>
            <button type="submit" :disabled="loading" class="btn-primary w-full">
              {{ loading ? 'Salvando...' : 'Salvar nova senha' }}
            </button>
          </form>
        </div>

        <!-- Sucesso -->
        <div v-if="step === 'done'" class="text-center py-4">
          <div class="w-14 h-14 rounded-full flex items-center justify-center mx-auto mb-4"
            style="background:#f0fdf4;">
            <CheckCircleIcon class="w-8 h-8 text-green-500" />
          </div>
          <h3 class="text-base font-semibold text-slate-900 mb-1">Senha redefinida!</h3>
          <p class="text-sm text-slate-500 mb-6">Sua senha foi atualizada com sucesso.</p>
          <RouterLink to="/login" class="btn-primary inline-block">Entrar agora</RouterLink>
        </div>

        <p v-if="step !== 'done'" class="text-center text-sm text-slate-400 mt-5">
          <RouterLink to="/login" class="text-indigo-600 hover:text-indigo-700 font-medium transition-colors">
            Voltar ao login
          </RouterLink>
        </p>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { CubeIcon, CheckCircleIcon } from '@heroicons/vue/24/outline'
import { authService } from '@/services/auth.service'
import { useAuthStore } from '@/store/auth.store'
import type { SecretQuestionDto } from '@/types'

type Step = 'username' | 'questions' | 'newPassword' | 'done'

const auth     = useAuthStore()
const step     = ref<Step>('username')
const loading  = ref(false)
const errorMsg = ref('')

const username        = ref('')
const questions       = ref<SecretQuestionDto[]>([])
const answers         = ref<{ questionId: number; answer: string }[]>([])
const newPassword     = ref('')
const confirmPassword = ref('')

async function loadQuestions() {
  errorMsg.value = ''
  loading.value  = true
  try {
    questions.value = await authService.getSecretQuestions(username.value)
    answers.value   = questions.value.map(q => ({ questionId: q.id, answer: '' }))
    step.value = 'questions'
  } catch {
    errorMsg.value = 'Usuário não encontrado.'
  } finally {
    loading.value = false
  }
}

function verifyAnswers() {
  errorMsg.value = ''
  if (answers.value.some(a => !a.answer.trim())) {
    errorMsg.value = 'Responda todas as perguntas.'
    return
  }
  step.value = 'newPassword'
}

async function handleRecover() {
  errorMsg.value = ''
  if (newPassword.value !== confirmPassword.value) {
    errorMsg.value = 'As senhas não conferem.'
    return
  }
  loading.value = true
  try {
    await auth.recoverPassword({
      username:        username.value,
      answers:         answers.value,
      newPassword:     newPassword.value,
      confirmPassword: confirmPassword.value,
    })
    step.value = 'done'
  } catch (e: any) {
    errorMsg.value = e.response?.data?.message ?? 'Respostas incorretas ou erro ao redefinir.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
@reference "tailwindcss";
.lbl        { @apply block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider; }
.field      { @apply w-full px-4 py-2.5 bg-white border border-slate-200 rounded-xl text-sm text-slate-900
                     placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all; }
.btn-primary {
  @apply text-white font-semibold py-2.5 px-4 rounded-xl text-sm transition-all disabled:opacity-50;
  background: linear-gradient(135deg,#4f46e5 0%,#6366f1 100%);
}
</style>
