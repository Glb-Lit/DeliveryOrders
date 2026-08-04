import { Link } from 'react-router-dom'

interface PageHeaderProps {
  title: string
  subtitle?: string
  actionLabel?: string
  actionTo?: string
}

export function PageHeader({ title, subtitle, actionLabel, actionTo }: PageHeaderProps) {
  return (
    <header className="page-header">
      <div>
        <h1 className="page-header__title">{title}</h1>
        {subtitle ? <p className="page-header__subtitle">{subtitle}</p> : null}
      </div>
      {actionLabel && actionTo ? (
        <Link to={actionTo} className="button">
          {actionLabel}
        </Link>
      ) : null}
    </header>
  )
}
