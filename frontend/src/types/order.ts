export interface CreateOrderRequest {
  senderCity: string
  senderAddress: string
  receiverCity: string
  receiverAddress: string
  weight: number
  pickupDate: string
}

export interface Order {
  orderNumber: string
  senderCity: string
  senderAddress: string
  receiverCity: string
  receiverAddress: string
  weight: number
  pickupDate: string
  createdAt: string
}

export interface OrderFormState {
  senderCity: string
  senderAddress: string
  receiverCity: string
  receiverAddress: string
  weight: string
  pickupDate: string
}

export interface PagedResponse<T> {
  items: T[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}
