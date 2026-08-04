export interface CreateOrderRequest {
  senderCity: string
  senderAddress: string
  receiverCity: string
  receiverAddress: string
  weight: number
  pickupDate: string
}

export interface Order {
  id: string
  orderNumber: string
  senderCity: string
  senderAddress: string
  receiverCity: string
  receiverAddress: string
  weight: number
  pickupDate: string
}

export interface OrderFormState {
  senderCity: string
  senderAddress: string
  receiverCity: string
  receiverAddress: string
  weight: string
  pickupDate: string
}
