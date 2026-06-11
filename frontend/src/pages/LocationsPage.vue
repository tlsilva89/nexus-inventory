<template>
  <div class="p-6 space-y-6">

    <!-- Header -->
    <div class="flex items-center justify-between">
      <div>
        <h1 class="text-xl font-bold text-slate-900">Localizações</h1>
        <p class="text-sm text-slate-500 mt-0.5">Gerencie os locais de armazenamento do estoque</p>
      </div>
      <button @click="openCreate"
        class="flex items-center gap-2 px-4 py-2.5 text-white text-sm font-semibold rounded-xl transition-all"
        style="background:linear-gradient(135deg,#4f46e5,#6366f1);box-shadow:0 4px 14px rgba(79,70,229,.3);">
        <PlusIcon class="w-4 h-4" />
        Nova localização
      </button>
    </div>

    <!-- Filter bar -->
    <div class="flex items-center gap-3">
      <div class="relative flex-1 max-w-xs">
        <MagnifyingGlassIcon class="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-slate-400" />
        <input v-model="search" type="text" placeholder="Buscar localização..."
          class="w-full pl-9 pr-4 py-2 bg-white border border-slate-200 rounded-xl text-sm
                 placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all"
          style="--tw-ring-color:rgba(99,102,241,.2);" />
      </div>
      <label class="flex items-center gap-2 text-sm text-slate-500 cursor-pointer select-none">
        <input v-model="showInactive" type="checkbox"
          class="w-4 h-4 rounded border-slate-300 text-indigo-600 focus:ring-indigo-500" />
        Exibir inativas
      </label>
    </div>

    <!-- Loading skeleton -->
    <div v-if="loading" class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
      <div v-for="n in 6" :key="n"
        class="h-32 bg-white rounded-2xl border border-slate-200/80 animate-pulse" />
    </div>

    <!-- Empty state -->
    <div v-else-if="filtered.length === 0"
      class="bg-white rounded-2xl border border-slate-200/80 p-12 text-center">
      <div class="w-14 h-14 rounded-2xl flex items-center justify-center mx-auto mb-4"
        style="background:rgba(99,102,241,.08);">
        <MapPinIcon class="w-7 h-7 text-indigo-400" />
      </div>
      <p class="font-semibold text-slate-700 text-base">Nenhuma localização encontrada</p>
      <p class="text-sm text-slate-400 mt-1 mb-5">
        {{ search ? 'Tente outro termo de busca.' : 'Crie a primeira localização para organizar seu estoque.' }}
      </p>
      <button v-if="!search" @click="openCreate"
        class="px-4 py-2 text-sm font-semibold text-white rounded-xl"
        style="background:linear-gradient(135deg,#4f46e5,#6366f1);">
        Criar primeira localização
      </button>
    </div>

    <!-- Cards grid -->
    <div v-else class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-4">
      <div v-for="loc in filtered" :key="loc.id"
        class="group bg-white rounded-2xl border border-slate-200/80 p-5 hover:shadow-md hover:border-indigo-200/60 transition-all duration-200"
        :class="!loc.isActive ? 'opacity-60' : ''">

        <!-- Card header -->
        <div class="flex items-start justify-between mb-3">
          <div class="w-9 h-9 rounded-xl flex items-center justify-center shrink-0"
            :style="loc.isActive
              ? 'background:linear-gradient(135deg,#6366f1,#8b5cf6);box-shadow:0 3px 10px rgba(99,102,241,.3);'
              : 'background:#e2e8f0;'">
            <MapPinIcon class="w-4 h-4 text-white" :class="!loc.isActive ? 'opacity-50' : ''" />
          </div>
          <div class="flex items-center gap-1 opacity-0 group-hover:opacity-100 transition-opacity">
            <button @click="openEdit(loc)"
              class="p-1.5 rounded-lg text-slate-400 hover:text-indigo-600 hover:bg-indigo-50 transition-colors"
              title="Editar">
              <PencilIcon class="w-3.5 h-3.5" />
            </button>
            <button @click="handleDelete(loc)"
              class="p-1.5 rounded-lg text-slate-400 hover:text-red-600 hover:bg-red-50 transition-colors"
              title="Desativar">
              <TrashIcon class="w-3.5 h-3.5" />
            </button>
          </div>
        </div>

        <!-- Name & code -->
        <div>
          <p class="font-semibold text-slate-900 text-sm leading-snug">{{ loc.name }}</p>
          <div class="flex items-center gap-2 mt-1.5 flex-wrap">
            <span v-if="loc.code"
              class="inline-flex items-center px-2 py-0.5 rounded-md text-xs font-medium bg-indigo-50 text-indigo-700">
              {{ loc.code }}
            </span>
            <span v-if="loc.type"
              class="inline-flex items-center px-2 py-0.5 rounded-md text-xs font-medium bg-slate-100 text-slate-600">
              {{ loc.type }}
            </span>
            <span v-if="!loc.isActive"
              class="inline-flex items-center px-2 py-0.5 rounded-md text-xs font-medium bg-red-50 text-red-600">
              Inativa
            </span>
          </div>
        </div>

        <!-- Description -->
        <p v-if="loc.description" class="text-xs text-slate-400 mt-2 line-clamp-2 leading-relaxed">
          {{ loc.description }}
        </p>
      </div>
    </div>

    <!-- Modal -->
    <div v-if="modal.open"
      class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-sm"
      @click.self="closeModal">
      <div class="bg-white rounded-2xl shadow-2xl w-full max-w-md ring-1 ring-slate-900/5">

        <!-- Modal header -->
        <div class="flex items-center justify-between px-6 py-4 border-b border-slate-100">
          <div>
            <h3 class="text-base font-semibold text-slate-900">
              {{ modal.isEdit ? 'Editar localização' : 'Nova localização' }}
            </h3>
            <p class="text-xs text-slate-400 mt-0.5">
              {{ modal.isEdit ? 'Atualize os dados da localização' : 'Defina um local padronizado para o estoque' }}
            </p>
          </div>
          <button @click="closeModal"
            class="p-2 rounded-xl text-slate-400 hover:text-slate-600 hover:bg-slate-100 transition-colors">
            <XMarkIcon class="w-5 h-5" />
          </button>
        </div>

        <!-- Modal body -->
        <form @submit.prevent="handleSave" class="px-6 py-5 space-y-4">

          <div>
            <label class="lbl">Nome *</label>
            <input v-model="form.name" type="text" required class="field"
              placeholder="Ex: Prateleira A-3, Câmara Fria 2..." />
          </div>

          <div class="grid grid-cols-2 gap-4">
            <div>
              <label class="lbl">Código</label>
              <input v-model="form.code" type="text" class="field" placeholder="A3, CF2..."
                style="text-transform:uppercase;" />
              <p class="text-xs text-slate-400 mt-1">Máx. 20 caracteres</p>
            </div>
            <div>
              <label class="lbl">Tipo</label>
              <select v-model="form.type" class="field">
                <option value="">Selecione...</option>
                <option value="Prateleira">Prateleira</option>
                <option value="Galpão">Galpão</option>
                <option value="Câmara Fria">Câmara Fria</option>
                <option value="Almoxarifado">Almoxarifado</option>
                <option value="Corredor">Corredor</option>
                <option value="Área Externa">Área Externa</option>
                <option value="Outro">Outro</option>
              </select>
            </div>
          </div>

          <div>
            <label class="lbl">Descrição</label>
            <textarea v-model="form.description" rows="2" class="field resize-none"
              placeholder="Descrição opcional sobre esse local..." />
          </div>

          <div v-if="errorMsg"
            class="flex items-center gap-2.5 text-sm text-red-700 bg-red-50 border border-red-200 rounded-xl px-4 py-3">
            <ExclamationCircleIcon class="w-4 h-4 shrink-0" />
            {{ errorMsg }}
          </div>

          <div class="flex gap-3 pt-1">
            <button type="button" @click="closeModal"
              class="flex-1 border border-slate-200 text-slate-700 font-medium py-2.5 rounded-xl
                     hover:bg-slate-50 transition-colors text-sm">
              Cancelar
            </button>
            <button type="submit" :disabled="saving"
              class="flex-1 text-white font-semibold py-2.5 rounded-xl disabled:opacity-50 text-sm transition-all"
              style="background:linear-gradient(135deg,#4f46e5,#6366f1);">
              {{ saving ? 'Salvando...' : (modal.isEdit ? 'Salvar alterações' : 'Criar localização') }}
            </button>
          </div>
        </form>
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch } from 'vue'
import { useToast } from 'vue-toastification'
import {
  PlusIcon, MagnifyingGlassIcon, MapPinIcon,
  PencilIcon, TrashIcon, XMarkIcon, ExclamationCircleIcon
} from '@heroicons/vue/24/outline'
import { useConfirm } from '@/composables/useConfirm'
import { locationService } from '@/services/location.service'
import type { Location } from '@/types'

const toast   = useToast()
const confirm = useConfirm()

const locations   = ref<Location[]>([])
const loading     = ref(false)
const saving      = ref(false)
const errorMsg    = ref('')
const search      = ref('')
const showInactive = ref(false)

const modal = ref({ open: false, isEdit: false, editId: '' })
const form  = ref({ name: '', code: '', type: '', description: '' })

const filtered = computed(() => {
  let list = locations.value
  if (!showInactive.value) list = list.filter(l => l.isActive)
  const q = search.value.trim().toLowerCase()
  if (!q) return list
  return list.filter(l =>
    l.name.toLowerCase().includes(q) ||
    l.code?.toLowerCase().includes(q) ||
    l.type?.toLowerCase().includes(q) ||
    l.description?.toLowerCase().includes(q)
  )
})

async function load() {
  loading.value = true
  try {
    locations.value = await locationService.getAll(true)
  } finally {
    loading.value = false
  }
}

function openCreate() {
  form.value = { name: '', code: '', type: '', description: '' }
  modal.value = { open: true, isEdit: false, editId: '' }
  errorMsg.value = ''
}

function openEdit(loc: Location) {
  form.value = {
    name:        loc.name,
    code:        loc.code        ?? '',
    type:        loc.type        ?? '',
    description: loc.description ?? '',
  }
  modal.value = { open: true, isEdit: true, editId: loc.id }
  errorMsg.value = ''
}

function closeModal() {
  modal.value.open = false
}

async function handleSave() {
  errorMsg.value = ''
  saving.value   = true
  try {
    const payload = {
      name:        form.value.name.trim(),
      code:        form.value.code.trim()        || undefined,
      type:        form.value.type               || undefined,
      description: form.value.description.trim() || undefined,
    }
    if (modal.value.isEdit) {
      await locationService.update(modal.value.editId, payload)
      toast.success('Localização atualizada!')
    } else {
      await locationService.create(payload)
      toast.success('Localização criada!')
    }
    closeModal()
    await load()
  } catch (e: any) {
    const errs = e.response?.data?.errors
    errorMsg.value = errs
      ? Object.values(errs).flat().join(' ')
      : (e.response?.data?.message ?? 'Erro ao salvar localização.')
  } finally {
    saving.value = false
  }
}

function handleDelete(loc: Location) {
  confirm.require({
    header:      'Desativar localização',
    message:     `Deseja desativar "${loc.name}"? Ela não aparecerá mais nas opções de cadastro, mas os itens existentes não serão alterados.`,
    acceptLabel: 'Desativar',
    variant:     'danger',
    accept: async () => {
      try {
        await locationService.remove(loc.id)
        toast.success('Localização desativada.')
        await load()
      } catch {
        toast.error('Erro ao desativar localização.')
      }
    },
  })
}

onMounted(load)
</script>

<style scoped>
@reference "tailwindcss";
.lbl   { @apply block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider; }
.field { @apply w-full px-4 py-2.5 bg-white border border-slate-200 rounded-xl text-sm text-slate-900
               placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all; }
</style>
