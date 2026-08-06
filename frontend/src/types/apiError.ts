export interface ApiFieldError {
  field: string
  message: string
}

export interface ApiErrorEnvelope {
  statusCode: number
  message: string
  errorCode: string
  errors?: ApiFieldError[]
}
