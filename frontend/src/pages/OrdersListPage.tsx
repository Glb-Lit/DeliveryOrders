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

const PAGE_SIZE = 20

export function OrdersListPage() {
  const [orders, setOrders] = useState<Order[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [page, setPage] = useState(1)
  const [totalCount, setTotalCount] = useState(0)
  const [totalPages, setTotalPages] = useState(0)

  useEffect(() => {
    let isMounted = true
    setIsLoading(true)
    setError(null)

    getOrders(page, PAGE_SIZE)
      .then((data) => {
        if (isMounted) {
          setOrders(data.items)
          setTotalCount(data.totalCount)
          setTotalPages(data.totalPages)
        }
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
  }, [page])

  if (isLoading) return <LoadingState label="Loading orders…" />

  if (error) {
    return (
      <>
        <PageHeader title="Orders" actionLabel="New order" actionTo="/orders/create" />
        <ErrorMessage message={error} />
        <button type="button" className="button button--ghost" onClick={() => setPage(1)}>
          Retry
        </button>
      </>
    )
  }

  return (
    <>
      <PageHeader
        title="Orders"
        subtitle={`${totalCount} order${totalCount === 1 ? '' : 's'} in total`}
        actionLabel="New order"
        actionTo="/orders/create"
      />
      {totalCount === 0 ? (
        <div className="status">
          <strong>No orders yet</strong>
          <span>Create your first delivery order to get started.</span>
        </div>
      ) : (
        <>
          <ul className="order-list">
            {orders.map((order) => (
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
