import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { resolveApiError } from '../api/errors'
import { getOrders } from '../api/ordersApi'
import { ErrorMessage } from '../components/ErrorMessage'
import { LoadingState } from '../components/LoadingState'
import { OrderCard } from '../components/OrderCard'
import { PageHeader } from '../components/PageHeader'
import { Pagination } from '../components/Pagination'
import type { Order } from '../types/order'

const PAGE_SIZE = 25

export function OrdersListPage() {
  const [orders, setOrders] = useState<Order[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)
  const [page, setPage] = useState(1)

  const totalPages = Math.max(1, Math.ceil(orders.length / PAGE_SIZE))
  const pageOrders = orders.slice((page - 1) * PAGE_SIZE, page * PAGE_SIZE)

  useEffect(() => {
    let isMounted = true
    setIsLoading(true)
    setError(null)
    setPage(1)

    getOrders()
      .then((data) => {
        if (isMounted) setOrders(data)
      })
      .catch((err: unknown) => {
        if (isMounted) setError(resolveApiError(err).message)
      })
      .finally(() => {
        if (isMounted) setIsLoading(false)
      })

    return () => {
      isMounted = false
    }
  }, [reloadKey])

  if (isLoading) return <LoadingState label="Loading orders…" />

  if (error) {
    return (
      <>
        <PageHeader title="Orders" actionLabel="New order" actionTo="/orders/create" />
        <ErrorMessage message={error} />
        <button type="button" className="button button--ghost" onClick={() => setReloadKey((k) => k + 1)}>
          Retry
        </button>
      </>
    )
  }

  return (
    <>
      <PageHeader
        title="Orders"
        subtitle={`${orders.length} order${orders.length === 1 ? '' : 's'} in total`}
        actionLabel="New order"
        actionTo="/orders/create"
      />
      {orders.length === 0 ? (
        <div className="status">
          <strong>No orders yet</strong>
          <span>Create your first delivery order to get started.</span>
        </div>
      ) : (
        <>
          <ul className="order-list">
            {pageOrders.map((order) => (
              <li key={order.orderNumber} className="order-list__item">
                <Link to={`/orders/${order.orderNumber}`} className="order-list__link">
                  <OrderCard order={order} />
                </Link>
              </li>
            ))}
          </ul>
          <Pagination page={page} totalPages={totalPages} onChange={setPage} />
        </>
      )}
    </>
  )
}
