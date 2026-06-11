import api from './api'
import type {
  LoginRequest, RegisterRequest, RecoverPasswordRequest,
  SecretQuestionDto, AuthUser
} from '@/types'

export const authService = {
  async login(data: LoginRequest): Promise<{ token: string; userId: string; username: string; fullName: string; role: string }> {
    const res = await api.post('/auth/login', data)
    return res.data.data ?? res.data
  },

  async register(data: RegisterRequest): Promise<{ token: string }> {
    const res = await api.post('/auth/register', data)
    return res.data.data ?? res.data
  },

  async getSecretQuestions(username: string): Promise<SecretQuestionDto[]> {
    const res = await api.get(`/auth/secret-questions/${username}`)
    return res.data.data ?? res.data
  },

  async recoverPassword(data: RecoverPasswordRequest): Promise<void> {
    await api.post('/auth/recover-password', data)
  }
}
