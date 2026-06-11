import api from './api'
import type { BalanceReportItem, MovementReportItem } from '@/types'

export const reportService = {
  async getBalance(category?: string): Promise<BalanceReportItem[]> {
    const params = category ? { category } : {}
    const res = await api.get('/reports/balance', { params })
    return res.data.data ?? res.data
  },

  async getMovements(params: {
    from?: string; to?: string; category?: string
  }): Promise<MovementReportItem[]> {
    const res = await api.get('/reports/movements', { params })
    return res.data.data ?? res.data
  }
}
