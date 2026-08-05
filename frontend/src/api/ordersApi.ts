import type { CreateOrderRequest, Order } from '../types/order'
import { httpClient } from './http'

export async function createOrder(request: CreateOrderRequest): Promise<Order> {
  const { data } = await httpClient.post<Order>('/api/orders', request)
  return data
}

export async function getOrders(): Promise<Order[]> {
  const { data } = await httpClient.get<Order[]>('/api/orders')
  return data
}

export async function getOrderByNumber(orderNumber: string): Promise<Order> {
  const { data } = await httpClient.get<Order>(`/api/orders/${orderNumber}`)
  return data
}
