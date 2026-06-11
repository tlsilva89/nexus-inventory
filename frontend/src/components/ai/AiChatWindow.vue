<template>
  <div class="flex flex-col rounded-2xl overflow-hidden ring-1 ring-slate-900/10"
    style="width:380px;height:520px;background:#0f172a;box-shadow:0 25px 50px -12px rgba(0,0,0,.5);">

    <!-- Header -->
    <div class="flex items-center justify-between px-4 py-3 shrink-0"
      style="background:linear-gradient(135deg,#1e1b4b,#312e81);">
      <div class="flex items-center gap-2.5">
        <div class="w-8 h-8 rounded-xl flex items-center justify-center"
          style="background:linear-gradient(135deg,#6366f1,#8b5cf6);">
          <SparklesIcon class="w-4 h-4 text-white" />
        </div>
        <div>
          <p class="text-sm font-semibold text-white leading-none">Data Assistant</p>
          <p class="text-xs mt-0.5" style="color:#818cf8;">{{ modelName }} · Ollama local</p>
        </div>
      </div>
      <button @click="$emit('close')"
        class="p-1 rounded-lg transition-colors hover:bg-white/10"
        style="color:#818cf8;">
        <XMarkIcon class="w-5 h-5" />
      </button>
    </div>

    <!-- Messages area -->
    <div ref="messagesEl" class="flex-1 overflow-y-auto px-4 py-4 space-y-4"
      style="background:#0f172a;">

      <!-- Welcome state -->
      <div v-if="messages.length === 0"
        class="flex flex-col items-center justify-center h-full text-center px-2">
        <div class="w-12 h-12 rounded-2xl flex items-center justify-center mb-3"
          style="background:linear-gradient(135deg,rgba(99,102,241,.2),rgba(139,92,246,.2));">
          <SparklesIcon class="w-6 h-6" style="color:#818cf8;" />
        </div>
        <p class="text-sm font-semibold text-white mb-1">Assistente de Dados</p>
        <p class="text-xs leading-relaxed mb-4" style="color:#475569;">
          Faça perguntas sobre o estoque em linguagem natural.
        </p>
        <div class="space-y-2 w-full">
          <button v-for="q in suggestions" :key="q" @click="sendSuggestion(q)"
            class="w-full text-left text-xs px-3 py-2 rounded-xl transition-all duration-150"
            style="background:rgba(255,255,255,.04);border:1px solid rgba(255,255,255,.07);color:#94a3b8;"
            @mouseenter="(e) => ((e.target as HTMLElement).style.background = 'rgba(99,102,241,.15)')"
            @mouseleave="(e) => ((e.target as HTMLElement).style.background = 'rgba(255,255,255,.04)')">
            {{ q }}
          </button>
        </div>
      </div>

      <!-- Message history -->
      <template v-else>
        <div v-for="(msg, i) in messages" :key="i"
          :class="msg.role === 'user' ? 'flex justify-end' : 'flex justify-start'">
          <div class="max-w-[85%] rounded-2xl px-3.5 py-2.5 text-sm leading-relaxed"
            :style="msg.role === 'user'
              ? 'background:linear-gradient(135deg,#4f46e5,#6366f1);color:white;border-radius:16px 16px 4px 16px;'
              : 'background:rgba(255,255,255,.07);border:1px solid rgba(255,255,255,.08);color:#cbd5e1;border-radius:16px 16px 16px 4px;'">
            <div v-if="msg.role === 'assistant'"
              class="chat-md text-xs leading-5"
              v-html="renderMd(msg.content)" />
            <p v-else class="text-xs leading-5">{{ msg.content }}</p>
            <p class="text-xs mt-1.5" :style="msg.role === 'user' ? 'color:rgba(255,255,255,.5)' : 'color:#334155'">
              {{ fmtTime(msg.timestamp) }}
            </p>
          </div>
        </div>

        <!-- Typing indicator -->
        <div v-if="thinking" class="flex justify-start">
          <div class="rounded-2xl px-4 py-3" style="background:rgba(255,255,255,.07);border:1px solid rgba(255,255,255,.08);">
            <div class="flex items-center gap-1.5">
              <span v-for="n in 3" :key="n"
                class="w-1.5 h-1.5 rounded-full animate-bounce"
                style="background:#6366f1;"
                :style="`animation-delay:${(n - 1) * 0.15}s`" />
            </div>
          </div>
        </div>
      </template>
    </div>

    <!-- Input area -->
    <div class="px-3 py-3 shrink-0" style="background:#0f172a;border-top:1px solid rgba(255,255,255,.06);">
      <form @submit.prevent="sendMessage" class="flex items-end gap-2">
        <textarea
          v-model="input" ref="inputEl"
          rows="1"
          :disabled="thinking"
          @keydown.enter.exact.prevent="sendMessage"
          class="flex-1 px-3 py-2.5 text-sm resize-none focus:outline-none disabled:opacity-50
                 placeholder-slate-600 transition-colors rounded-xl"
          style="background:rgba(255,255,255,.07);border:1px solid rgba(255,255,255,.08);
                 color:#e2e8f0;max-height:100px;overflow-y:auto;"
          placeholder="Pergunte sobre o estoque..."
        />
        <button type="submit" :disabled="!input.trim() || thinking"
          class="w-9 h-9 rounded-xl flex items-center justify-center transition-all shrink-0
                 disabled:opacity-30 disabled:cursor-not-allowed"
          style="background:linear-gradient(135deg,#4f46e5,#6366f1);">
          <PaperAirplaneIcon class="w-4 h-4 text-white" />
        </button>
      </form>
      <p class="text-xs text-center mt-1.5" style="color:#1e293b;">
        Enter para enviar · Shift+Enter para nova linha
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, nextTick } from 'vue'
import { SparklesIcon, XMarkIcon, PaperAirplaneIcon } from '@heroicons/vue/24/outline'
import { marked } from 'marked'
import DOMPurify from 'dompurify'
import { aiService } from '@/services/ai.service'
import type { ChatMessage } from '@/types'

marked.use({
  gfm: true,
  breaks: true,
})

function renderMd(text: string): string {
  const raw = marked.parse(text) as string
  return DOMPurify.sanitize(raw)
}

defineEmits<{ close: [] }>()

const messages   = ref<ChatMessage[]>([])
const input      = ref('')
const thinking   = ref(false)
const messagesEl = ref<HTMLElement>()
const inputEl    = ref<HTMLTextAreaElement>()
const modelName  = ref('gemma4')

const suggestions = [
  'Qual ferramenta foi mais usada este mês?',
  'Quais itens estão com estoque baixo?',
  'Há algum empréstimo em atraso?',
  'Qual o total de tintas em estoque?',
]

const fmtTime = (d: Date) =>
  d.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' })

function scrollToBottom() {
  nextTick(() => {
    if (messagesEl.value) messagesEl.value.scrollTop = messagesEl.value.scrollHeight
  })
}

function sendSuggestion(text: string) {
  input.value = text
  sendMessage()
}

async function sendMessage() {
  const text = input.value.trim()
  if (!text || thinking.value) return

  messages.value.push({ role: 'user', content: text, timestamp: new Date() })
  input.value   = ''
  thinking.value = true
  scrollToBottom()

  try {
    const res = await aiService.ask(text)
    messages.value.push({
      role:      'assistant',
      content:   res.answer ?? 'Sem resposta.',
      timestamp: new Date(),
    })
  } catch {
    messages.value.push({
      role:      'assistant',
      content:   'Não foi possível conectar ao assistente. Verifique se o Ollama está acessível.',
      timestamp: new Date(),
    })
  } finally {
    thinking.value = false
    scrollToBottom()
    nextTick(() => inputEl.value?.focus())
  }
}
</script>

<style>
.chat-md { color: #cbd5e1; }
.chat-md p  { margin: 0 0 .5em; line-height: 1.55; }
.chat-md p:last-child { margin-bottom: 0; }
.chat-md strong { color: #e2e8f0; font-weight: 600; }
.chat-md em     { color: #a5b4fc; font-style: italic; }
.chat-md ul, .chat-md ol { margin: .4em 0 .5em 1.1em; padding: 0; }
.chat-md li { margin-bottom: .25em; line-height: 1.5; }
.chat-md ul li { list-style-type: disc; }
.chat-md ol li { list-style-type: decimal; }
.chat-md h1,.chat-md h2,.chat-md h3 {
  color: #e2e8f0; font-weight: 600; margin: .6em 0 .3em;
}
.chat-md h1 { font-size: 1em; }
.chat-md h2 { font-size: .95em; }
.chat-md h3 { font-size: .9em; }
.chat-md code {
  background: rgba(99,102,241,.2);
  color: #a5b4fc;
  padding: .1em .35em;
  border-radius: 4px;
  font-size: .85em;
  font-family: monospace;
}
.chat-md pre {
  background: rgba(0,0,0,.35);
  border: 1px solid rgba(255,255,255,.08);
  border-radius: 8px;
  padding: .6em .8em;
  overflow-x: auto;
  margin: .4em 0;
}
.chat-md pre code { background: none; padding: 0; color: #94a3b8; }
.chat-md blockquote {
  border-left: 3px solid #4f46e5;
  margin: .4em 0;
  padding: .2em .6em;
  color: #94a3b8;
}
.chat-md hr { border-color: rgba(255,255,255,.1); margin: .5em 0; }
.chat-md a  { color: #818cf8; text-decoration: underline; }
</style>
