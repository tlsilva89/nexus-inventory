<template>
  <div>
    <AppHeader title="Estoque" subtitle="Gerencie ferramentas, químicos e consumíveis" />

    <div class="p-6">
      <!-- Tab selector -->
      <div class="flex gap-1 bg-white border border-slate-200/80 p-1 rounded-xl w-fit shadow-sm mb-6">
        <button
          v-for="tab in tabs" :key="tab.value"
          @click="selectTab(tab.value)"
          class="flex items-center gap-2 px-4 py-2 rounded-lg text-sm font-medium transition-all duration-150"
          :class="activeTab === tab.value
            ? 'bg-indigo-600 text-white shadow-sm'
            : 'text-slate-500 hover:text-slate-700 hover:bg-slate-50'"
        >
          <component :is="tab.icon" class="w-4 h-4" />
          {{ tab.label }}
          <span class="text-xs px-1.5 py-0.5 rounded-full font-semibold"
            :class="activeTab === tab.value
              ? 'bg-white/20 text-white'
              : 'bg-slate-100 text-slate-500'">
            {{ countByCategory(tab.value) }}
          </span>
        </button>
      </div>

      <!-- Table -->
      <ItemTable
        :items="store.items"
        :loading="store.loading"
        @add="openForm(null)"
        @edit="openForm"
        @delete="confirmDelete"
      />
    </div>

    <!-- Item form modal -->
    <ItemForm
      v-if="showForm"
      :item="editingItem"
      :default-category="activeTab"
      @close="showForm = false"
      @saved="onSaved"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useToast } from 'vue-toastification'
import { WrenchScrewdriverIcon, BeakerIcon, Squares2X2Icon } from '@heroicons/vue/24/outline'
import AppHeader from '@/components/layout/AppHeader.vue'
import ItemTable from '@/components/inventory/ItemTable.vue'
import ItemForm  from '@/components/inventory/ItemForm.vue'
import { useInventoryStore } from '@/store/inventory.store'
import { useConfirm } from '@/composables/useConfirm'
import type { InventoryItem } from '@/types'

const store   = useInventoryStore()
const toast   = useToast()
const confirm = useConfirm()

const activeTab   = ref<string>('TOOL')
const showForm    = ref(false)
const editingItem = ref<InventoryItem | null>(null)

const tabs = [
  { value: 'TOOL',       label: 'Ferramentas', icon: WrenchScrewdriverIcon },
  { value: 'CHEMICAL',   label: 'Químicos',    icon: BeakerIcon },
  { value: 'CONSUMABLE', label: 'Consumíveis', icon: Squares2X2Icon },
]

const countByCategory = (cat: string) => store.items.filter(i => i.category === cat).length

function selectTab(cat: string) {
  activeTab.value = cat
  store.fetchItems(cat)
}

function openForm(item: InventoryItem | null) {
  editingItem.value = item
  showForm.value    = true
}

function onSaved() {
  toast.success(editingItem.value ? 'Item atualizado com sucesso!' : 'Item cadastrado com sucesso!')
}

function confirmDelete(item: InventoryItem) {
  confirm.require({
    header:      'Excluir item',
    message:     `Deseja remover "${item.name}"? Esta ação é irreversível.`,
    acceptLabel: 'Excluir',
    rejectLabel: 'Cancelar',
    variant:     'danger',
    accept: async () => {
      await store.removeItem(item.id)
      toast.success('Item removido com sucesso.')
    }
  })
}

onMounted(() => store.fetchItems(activeTab.value))
</script>
