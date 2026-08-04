interface LoadingStateProps {
  label?: string
}

export function LoadingState({ label = 'Loading…' }: LoadingStateProps) {
  return (
    <div className="status" role="status">
      <span className="status__spinner" aria-hidden="true" />
      {label}
    </div>
  )
}
