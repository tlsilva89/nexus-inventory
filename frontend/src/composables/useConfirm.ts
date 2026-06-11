import { reactive } from 'vue'

export interface ConfirmOptions {
  header: string
  message: string
  acceptLabel?: string
  rejectLabel?: string
  variant?: 'danger' | 'warning' | 'primary'
  accept: () => void | Promise<void>
  reject?: () => void
}

interface ConfirmState extends ConfirmOptions {
  isOpen: boolean
}

const state = reactive<ConfirmState>({
  isOpen:      false,
  header:      '',
  message:     '',
  acceptLabel: 'Confirmar',
  rejectLabel: 'Cancelar',
  variant:     'primary',
  accept:      () => {},
  reject:      undefined,
})

export function useConfirm() {
  function require(options: ConfirmOptions) {
    state.isOpen      = true
    state.header      = options.header
    state.message     = options.message
    state.acceptLabel = options.acceptLabel ?? 'Confirmar'
    state.rejectLabel = options.rejectLabel ?? 'Cancelar'
    state.variant     = options.variant ?? 'primary'
    state.accept      = options.accept
    state.reject      = options.reject
  }

  return { require }
}

export function getConfirmState() {
  return state
}
