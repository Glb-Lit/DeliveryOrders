import axios from 'axios'

const baseURL = import.meta.env.VITE_API_BASE_URL || ''

export const httpClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
})

export function extractErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error)) {
    if (error.response) {
      const data = error.response.data as Record<string, unknown> | undefined
      const message =
        typeof data?.message === 'string'
          ? data.message
          : typeof data?.title === 'string'
            ? data.title
            : ''
      if (message) return message
      return `Request failed with status ${error.response.status}`
    }
    return 'No response from the server. Please check your connection.'
  }
  return 'Something went wrong. Please try again.'
}
