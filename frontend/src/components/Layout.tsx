import { Link, NavLink, Outlet } from 'react-router-dom'

export function Layout() {
  return (
    <div className="app-shell">
      <header className="site-header">
        <div className="site-header__inner">
          <Link to="/" className="site-header__brand">
            Delivery Orders
          </Link>
          <nav className="site-nav" aria-label="Main navigation">
            <NavLink to="/orders" className="site-nav__link">
              Orders
            </NavLink>
            <NavLink to="/orders/create" className="site-nav__link site-nav__link--primary">
              New order
            </NavLink>
          </nav>
        </div>
      </header>

      <main className="page-content">
        <Outlet />
      </main>
    </div>
  )
}
