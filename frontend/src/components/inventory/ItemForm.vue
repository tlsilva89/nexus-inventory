<template>
  <div class="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/50 backdrop-blur-sm"
    @click.self="$emit('close')">
    <div class="bg-white rounded-2xl shadow-2xl w-full max-w-lg max-h-[90vh] overflow-y-auto
                ring-1 ring-slate-900/5">

      <!-- Header -->
      <div class="sticky top-0 bg-white flex items-center justify-between px-6 py-4
                  border-b border-slate-100 z-10">
        <div>
          <h3 class="text-base font-semibold text-slate-900">
            {{ isEditing ? 'Editar Item' : 'Novo Item' }}
          </h3>
          <p class="text-xs text-slate-400 mt-0.5">{{ isEditing ? 'Atualize as informações do item' : 'Preencha os dados do novo item' }}</p>
        </div>
        <button @click="$emit('close')"
          class="p-2 rounded-xl text-slate-400 hover:text-slate-600 hover:bg-slate-100 transition-colors">
          <XMarkIcon class="w-5 h-5" />
        </button>
      </div>

      <form @submit.prevent="handleSubmit" class="px-6 py-5 space-y-5">

        <div>
          <label class="lbl">Nome *</label>
          <input v-model="form.name" type="text" required class="field" placeholder="Nome do item" />
        </div>

        <div class="grid grid-cols-2 gap-4">
          <div>
            <label class="lbl">Categoria *</label>
            <select v-model="form.category" required :disabled="isEditing" class="field"
              :class="isEditing ? 'opacity-60 cursor-not-allowed' : ''">
              <option value="">Selecione...</option>
              <option value="TOOL">Ferramenta</option>
              <option value="CHEMICAL">Químico</option>
              <option value="CONSUMABLE">Consumível</option>
            </select>
          </div>
          <div>
            <label class="lbl">Unidade *</label>
            <input v-model="form.unit" type="text" required class="field" placeholder="un, L, kg, m..." />
          </div>
        </div>

        <div class="grid grid-cols-2 gap-4">
          <div v-if="!isEditing">
            <label class="lbl">Qtd. inicial</label>
            <input v-model.number="form.quantity" type="number" min="0" step="0.001" class="field" placeholder="0" />
          </div>
          <div>
            <label class="lbl">Estoque mínimo</label>
            <input v-model.number="form.minimumStock" type="number" min="0" step="0.001" class="field" placeholder="0" />
          </div>
        </div>

        <div>
          <label class="lbl">Localização</label>
          <input v-model="form.location" list="location-options" type="text" class="field"
            placeholder="Ex: Prateleira A3, Galpão B..." autocomplete="off" />
          <datalist id="location-options">
            <option v-for="loc in locationOptions" :key="loc.id" :value="loc.name" />
          </datalist>
        </div>

        <!-- Validade — somente químico -->
        <div v-if="form.category === 'CHEMICAL'">
          <label class="lbl">
            Data de validade *
            <span class="normal-case font-normal text-slate-400 ml-1">(obrigatório para químicos)</span>
          </label>
          <input v-model="form.expirationDate" type="date" required :min="minDate" class="field" />
          <p v-if="isExpired" class="text-xs text-red-500 mt-1.5 flex items-center gap-1">
            <ExclamationTriangleIcon class="w-3.5 h-3.5" /> Atenção: data já vencida.
          </p>
          <p v-else-if="isNearExpiry" class="text-xs text-amber-600 mt-1.5 flex items-center gap-1">
            <ExclamationTriangleIcon class="w-3.5 h-3.5" /> Vence em menos de 30 dias.
          </p>
        </div>

        <div>
          <label class="lbl">Descrição</label>
          <textarea v-model="form.description" rows="2" class="field resize-none" placeholder="Descrição opcional..." />
        </div>

        <div>
          <label class="lbl">Observações</label>
          <textarea v-model="form.notes" rows="2" class="field resize-none" placeholder="Observações opcionais..." />
        </div>

        <div v-if="errorMsg"
          class="flex items-center gap-2.5 text-sm text-red-700 bg-red-50 border border-red-200 rounded-xl px-4 py-3">
          <ExclamationCircleIcon class="w-4 h-4 shrink-0" />
          {{ errorMsg }}
        </div>

        <div class="flex gap-3 pt-1">
          <button type="button" @click="$emit('close')"
            class="flex-1 border border-slate-200 text-slate-700 font-medium py-2.5 rounded-xl hover:bg-slate-50 transition-colors text-sm">
            Cancelar
          </button>
          <button type="submit" :disabled="loading"
            class="flex-1 text-white font-semibold py-2.5 rounded-xl disabled:opacity-50 text-sm transition-all"
            style="background:linear-gradient(135deg,#4f46e5,#6366f1);">
            {{ loading ? 'Salvando...' : (isEditing ? 'Salvar alterações' : 'Cadastrar item') }}
          </button>
        </div>
      </form>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { XMarkIcon, ExclamationCircleIcon, ExclamationTriangleIcon } from '@heroicons/vue/24/outline'
import { useInventoryStore } from '@/store/inventory.store'
import { locationService } from '@/services/location.service'
import type { InventoryItem, Location as StockLocation } from '@/types'

const props = defineProps<{ item?: InventoryItem | null; defaultCategory?: string }>()
const emit  = defineEmits<{ close: []; saved: [] }>()

const store           = useInventoryStore()
const loading         = ref(false)
const errorMsg        = ref('')
const isEditing       = !!props.item
const locationOptions = ref<StockLocation[]>([])

onMounted(async () => {
  try {
    locationOptions.value = await locationService.getAll()
  } catch (_e) { /* non-critical — datalist falls back to free text */ }
})

const minDate = new Date().toISOString().slice(0, 10)
const today   = minDate

const form = ref({
  name:           props.item?.name           ?? '',
  description:    props.item?.description    ?? '',
  category:       props.item?.category       ?? props.defaultCategory ?? '',
  unit:           props.item?.unit           ?? '',
  quantity:       props.item?.quantity       ?? 0,
  minimumStock:   props.item?.minimumStock   ?? 0,
  location:       props.item?.location       ?? '',
  expirationDate: props.item?.expirationDate ?? '',
  notes:          props.item?.notes          ?? '',
})

const isExpired = computed(() =>
  !!form.value.expirationDate && form.value.expirationDate < today
)
const isNearExpiry = computed(() => {
  if (!form.value.expirationDate || isExpired.value) return false
  return (new Date(form.value.expirationDate).getTime() - Date.now()) / 86400000 <= 30
})

async function handleSubmit() {
  errorMsg.value = ''
  loading.value  = true
  try {
    if (isEditing && props.item) {
      await store.updateItem(props.item.id, {
        name:           form.value.name,
        description:    form.value.description    || undefined,
        unit:           form.value.unit,
        minimumStock:   form.value.minimumStock,
        location:       form.value.location       || undefined,
        expirationDate: form.value.expirationDate || undefined,
        notes:          form.value.notes          || undefined,
      })
    } else {
      await store.createItem({
        name:           form.value.name,
        description:    form.value.description    || undefined,
        category:       form.value.category,
        unit:           form.value.unit,
        quantity:       form.value.quantity,
        minimumStock:   form.value.minimumStock,
        location:       form.value.location       || undefined,
        expirationDate: form.value.expirationDate || undefined,
        notes:          form.value.notes          || undefined,
      })
    }
    emit('saved')
    emit('close')
  } catch (e: any) {
    const errs = e.response?.data?.errors
    errorMsg.value = errs
      ? Object.values(errs).flat().join(' ')
      : (e.response?.data?.message ?? 'Erro ao salvar item.')
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
@reference "tailwindcss";
.lbl   { @apply block text-xs font-semibold text-slate-500 mb-1.5 uppercase tracking-wider; }
.field { @apply w-full px-4 py-2.5 bg-white border border-slate-200 rounded-xl text-sm text-slate-900
               placeholder-slate-400 focus:outline-none focus:ring-2 focus:border-indigo-400 transition-all; }
</style>
