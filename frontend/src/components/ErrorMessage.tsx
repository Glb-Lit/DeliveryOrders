interface ErrorMessageProps {
  message: string
}

export function ErrorMessage({ message }: ErrorMessageProps) {
  return (
    <div className="status status--error" role="alert">
      <strong>Error</strong>
      <span>{message}</span>
    </div>
  )
}
