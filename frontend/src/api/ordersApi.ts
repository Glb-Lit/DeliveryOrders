import type { CreateOrderRequest, Order, PagedResponse } from '../types/order'
import { httpClient } from './http'

export async function createOrder(request: CreateOrderRequest): Promise<Order> {
  const { data } = await httpClient.post<Order>('/api/orders', request)
  return data
}

export async function getOrders(page: number, pageSize: number): Promise<PagedResponse<Order>> {
  const { data } = await httpClient.get<PagedResponse<Order>>('/api/orders', {
    params: { page, pageSize },
  })
  return data
}

export async function getOrderByNumber(orderNumber: string): Promise<Order> {
  const { data } = await httpClient.get<Order>(`/api/orders/${orderNumber}`)
  return data
}
