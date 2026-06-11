export interface AuthUser {
  userId: string
  username: string
  fullName: string
  role: string
  token: string
}

export interface SecretQuestionDto {
  id: number
  question: string
}

export interface SecretAnswerDto {
  questionId: number
  answer: string
}

export interface LoginRequest {
  username: string
  password: string
}

export interface RegisterRequest {
  username: string
  email: string
  fullName: string
  password: string
  confirmPassword: string
  secretAnswers: SecretAnswerDto[]
}

export interface RecoverPasswordRequest {
  username: string
  answers: SecretAnswerDto[]
  newPassword: string
  confirmPassword: string
}

export type StockStatus = 'OK' | 'LOW_STOCK' | 'OUT_OF_STOCK'
export type ItemCategory = 'TOOL' | 'CHEMICAL' | 'CONSUMABLE'

export interface InventoryItem {
  id: string
  name: string
  description?: string
  category: ItemCategory
  unit: string
  quantity: number
  minimumStock: number
  location?: string
  expirationDate?: string
  notes?: string
  stockStatus: StockStatus
  createdAt: string
  updatedAt: string
}

export interface CreateItemRequest {
  name: string
  description?: string
  category: string
  unit: string
  quantity: number
  minimumStock: number
  location?: string
  expirationDate?: string
  notes?: string
}

export interface UpdateItemRequest {
  name: string
  description?: string
  unit: string
  minimumStock: number
  location?: string
  expirationDate?: string
  notes?: string
}

export interface MovementItemRequest {
  itemId: string
  quantity: number
  unitCost?: number
  borrowerName?: string
  expectedReturnAt?: string
  notes?: string
}

export interface RegisterEntryRequest {
  reason: string
  referenceCode?: string
  notes?: string
  items: MovementItemRequest[]
}

export interface RegisterExitRequest {
  reason: string
  referenceCode?: string
  notes?: string
  items: MovementItemRequest[]
}

export interface MovementResponse {
  id: string
  movementType: string
  reason: string
  referenceCode?: string
  notes?: string
  performedBy: string
  performedAt: string
  items: MovementItemResponse[]
}

export interface MovementItemResponse {
  id: number
  itemId: string
  itemName: string
  quantity: number
  unit: string
  unitCost?: number
  borrowerName?: string
  expectedReturnAt?: string
  returnedAt?: string
}

export interface BalanceReportItem {
  id: string
  name: string
  category: string
  unit: string
  currentQuantity: number
  minimumStock: number
  location?: string
  expirationDate?: string
  stockStatus: string
  lastUpdated: string
}

export interface MovementReportItem {
  movementId: string
  movementType: string
  reason: string
  referenceCode?: string
  performedAt: string
  performedBy: string
  performedByName: string
  itemId: string
  itemName: string
  category: string
  quantity: number
  unit: string
  unitCost?: number
  borrowerName?: string
  expectedReturnAt?: string
  returnedAt?: string
}

export interface ApiResponse<T> {
  success: boolean
  data: T
  message?: string
  errors?: Record<string, string[]>
}

export interface ChatMessage {
  role: 'user' | 'assistant'
  content: string
  timestamp: Date
}

export interface Location {
  id: string
  name: string
  code?: string
  type?: string
  description?: string
  isActive: boolean
  createdAt: string
  updatedAt: string
}

export interface CreateLocationRequest {
  name: string
  code?: string
  type?: string
  description?: string
}

export interface UpdateLocationRequest {
  name: string
  code?: string
  type?: string
  description?: string
}
