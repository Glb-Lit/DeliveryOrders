import { isAxiosError } from 'axios'
import type { ApiErrorEnvelope, ApiFieldError } from '../types/apiError'

export interface ApiErrorInfo {
  errorCode: string | null
  message: string
  fieldErrors: ApiFieldError[]
}

const USER_MESSAGES: Record<string, string> = {
  VALIDATION_ERROR: 'Please check the entered data.',
  INVALID_ORDER_NUMBER: 'Invalid order number format.',
  ORDER_NOT_FOUND: 'Order not found.',
  INTERNAL_SERVER_ERROR: 'Something went wrong. Please try again later.',
}

const NETWORK_MESSAGE = 'Network error. Check your connection and try again.'
const UNKNOWN_MESSAGE = 'Something went wrong. Please try again later.'

function parseEnvelope(data: unknown): ApiErrorEnvelope | null {
  if (typeof data !== 'object' || data === null) return null

  const d = data as Record<string, unknown>
  if (typeof d.errorCode !== 'string') return null

  const envelope: ApiErrorEnvelope = {
    statusCode: typeof d.statusCode === 'number' ? d.statusCode : 0,
    message: typeof d.message === 'string' ? d.message : '',
    errorCode: d.errorCode,
  }

  if (Array.isArray(d.errors)) {
    envelope.errors = d.errors.flatMap((item): ApiFieldError[] => {
      if (typeof item !== 'object' || item === null) return []
      const err = item as Record<string, unknown>
      if (typeof err.field !== 'string' || typeof err.message !== 'string') return []
      return [{ field: err.field, message: err.message }]
    })
  }

  return envelope
}

export function resolveApiError(error: unknown): ApiErrorInfo {
  if (!isAxiosError(error)) {
    return { errorCode: null, message: UNKNOWN_MESSAGE, fieldErrors: [] }
  }

  if (!error.response) {
    return { errorCode: null, message: NETWORK_MESSAGE, fieldErrors: [] }
  }

  const envelope = parseEnvelope(error.response.data)
  if (!envelope) {
    return { errorCode: null, message: UNKNOWN_MESSAGE, fieldErrors: [] }
  }

  return {
    errorCode: envelope.errorCode,
    message: USER_MESSAGES[envelope.errorCode] ?? UNKNOWN_MESSAGE,
    fieldErrors: envelope.errors ?? [],
  }
}
