import api from './api'

export const aiService = {
  async ask(question: string): Promise<{ answer: string; success: boolean }> {
    const res = await api.post('/ai/chat', { question })
    return res.data.data ?? res.data
  }
}
