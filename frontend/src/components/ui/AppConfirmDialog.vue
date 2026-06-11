<template>
  <Teleport to="body">
    <Transition name="modal-fade">
      <div v-if="state.isOpen"
        class="fixed inset-0 z-[500] flex items-end sm:items-center justify-center p-4"
        @keydown.esc="handleReject">

        <!-- Backdrop -->
        <div class="absolute inset-0 bg-black/50 backdrop-blur-sm" @click="handleReject" />

        <!-- Dialog -->
        <Transition name="modal-slide">
          <div v-if="state.isOpen"
            class="relative bg-white rounded-2xl shadow-2xl w-full max-w-sm overflow-hidden ring-1 ring-slate-900/5">

            <!-- Color accent bar -->
            <div class="h-1 w-full"
              :class="{
                'bg-red-500':    state.variant === 'danger',
                'bg-amber-500':  state.variant === 'warning',
                'bg-indigo-500': state.variant === 'primary',
              }" />

            <div class="p-6">
              <!-- Icon + Content -->
              <div class="flex items-start gap-4">
                <div class="shrink-0 w-10 h-10 rounded-xl flex items-center justify-center"
                  :class="{
                    'bg-red-50':    state.variant === 'danger',
                    'bg-amber-50':  state.variant === 'warning',
                    'bg-indigo-50': state.variant === 'primary',
                  }">
                  <TrashIcon v-if="state.variant === 'danger'"
                    class="w-5 h-5 text-red-600" />
                  <ExclamationTriangleIcon v-else-if="state.variant === 'warning'"
                    class="w-5 h-5 text-amber-600" />
                  <QuestionMarkCircleIcon v-else
                    class="w-5 h-5 text-indigo-600" />
                </div>
                <div class="flex-1 min-w-0">
                  <h3 class="text-sm font-semibold text-slate-900 leading-5">{{ state.header }}</h3>
                  <p class="text-sm text-slate-500 mt-1 leading-relaxed">{{ state.message }}</p>
                </div>
              </div>

              <!-- Actions -->
              <div class="flex justify-end gap-2.5 mt-5">
                <button @click="handleReject"
                  class="px-4 py-2 text-sm font-medium text-slate-700 bg-white border border-slate-200 rounded-lg hover:bg-slate-50 transition-colors">
                  {{ state.rejectLabel }}
                </button>
                <button @click="handleAccept"
                  :class="{
                    'bg-red-600 hover:bg-red-700 focus:ring-red-500':       state.variant === 'danger',
                    'bg-amber-500 hover:bg-amber-600 focus:ring-amber-400':  state.variant === 'warning',
                    'bg-indigo-600 hover:bg-indigo-700 focus:ring-indigo-500': state.variant === 'primary',
                  }"
                  class="px-4 py-2 text-sm font-medium text-white rounded-lg transition-colors focus:outline-none focus:ring-2 focus:ring-offset-2">
                  {{ state.acceptLabel }}
                </button>
              </div>
            </div>
          </div>
        </Transition>
      </div>
    </Transition>
  </Teleport>
</template>

<script setup lang="ts">
import { TrashIcon, ExclamationTriangleIcon, QuestionMarkCircleIcon } from '@heroicons/vue/24/outline'
import { getConfirmState } from '@/composables/useConfirm'

const state = getConfirmState()

async function handleAccept() {
  state.isOpen = false
  await state.accept()
}

function handleReject() {
  state.isOpen = false
  state.reject?.()
}
</script>

<style scoped>
.modal-fade-enter-active,
.modal-fade-leave-active { transition: opacity 0.2s ease; }
.modal-fade-enter-from,
.modal-fade-leave-to    { opacity: 0; }

.modal-slide-enter-active { transition: all 0.25s cubic-bezier(0.34, 1.56, 0.64, 1); }
.modal-slide-leave-active { transition: all 0.15s ease-in; }
.modal-slide-enter-from   { opacity: 0; transform: scale(0.92) translateY(12px); }
.modal-slide-leave-to     { opacity: 0; transform: scale(0.95) translateY(4px); }
</style>
