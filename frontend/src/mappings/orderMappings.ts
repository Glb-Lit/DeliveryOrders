import type { CreateOrderRequest, OrderFormState } from '../types/order'

export function toIsoDate(date: Date): string {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}

export function todayIsoDate(): string {
  return toIsoDate(new Date())
}

export function formatPickupDate(isoDate: string): string {
  const [year, month, day] = isoDate.split('-').map(Number)
  if (!year || !month || !day) return isoDate

  return new Date(year, month - 1, day).toLocaleDateString(undefined, {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  })
}

export function formatCreatedAt(isoTimestamp: string): string {
  const date = new Date(isoTimestamp)
  if (Number.isNaN(date.getTime())) return isoTimestamp

  const day = String(date.getDate()).padStart(2, '0')
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const year = date.getFullYear()
  const hours = String(date.getHours()).padStart(2, '0')
  const minutes = String(date.getMinutes()).padStart(2, '0')

  return `${day}.${month}.${year} ${hours}:${minutes}`
}

export function toCreateOrderRequest(form: OrderFormState): CreateOrderRequest {
  return {
    senderCity: form.senderCity.trim(),
    senderAddress: form.senderAddress.trim(),
    receiverCity: form.receiverCity.trim(),
    receiverAddress: form.receiverAddress.trim(),
    weight: Number(form.weight),
    pickupDate: form.pickupDate,
  }
}
