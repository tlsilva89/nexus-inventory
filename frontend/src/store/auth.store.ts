import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import { authService } from '@/services/auth.service'
import type { AuthUser, LoginRequest, RegisterRequest, RecoverPasswordRequest } from '@/types'

const STORAGE_KEY = 'nexus_user'
const TOKEN_KEY   = 'nexus_token'

export const useAuthStore = defineStore('auth', () => {
  const user  = ref<AuthUser | null>(null)
  const loading = ref(false)

  const isAuthenticated = computed(() => !!user.value?.token)
  const isAdmin         = computed(() => user.value?.role === 'admin')

  function init() {
    const raw = localStorage.getItem(STORAGE_KEY)
    if (raw) {
      try {
        user.value = JSON.parse(raw)
      } catch {
        localStorage.removeItem(STORAGE_KEY)
        localStorage.removeItem(TOKEN_KEY)
      }
    }
  }

  async function login(data: LoginRequest) {
    loading.value = true
    try {
      const res = await authService.login(data)
      user.value = { userId: res.userId, username: res.username, fullName: res.fullName, role: res.role, token: res.token }
      localStorage.setItem(TOKEN_KEY,   res.token)
      localStorage.setItem(STORAGE_KEY, JSON.stringify(user.value))
    } finally {
      loading.value = false
    }
  }

  async function register(data: RegisterRequest) {
    loading.value = true
    try {
      const res = await authService.register(data)
      // após registro faz login automático
      await login({ username: data.username, password: data.password })
    } finally {
      loading.value = false
    }
  }

  async function recoverPassword(data: RecoverPasswordRequest) {
    loading.value = true
    try {
      await authService.recoverPassword(data)
    } finally {
      loading.value = false
    }
  }

  function logout() {
    user.value = null
    localStorage.removeItem(TOKEN_KEY)
    localStorage.removeItem(STORAGE_KEY)
  }

  return { user, loading, isAuthenticated, isAdmin, init, login, register, recoverPassword, logout }
})
