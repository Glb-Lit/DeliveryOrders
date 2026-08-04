import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { extractErrorMessage } from '../api/http'
import { getOrders } from '../api/ordersApi'
import { ErrorMessage } from '../components/ErrorMessage'
import { LoadingState } from '../components/LoadingState'
import { OrderCard } from '../components/OrderCard'
import { PageHeader } from '../components/PageHeader'
import type { Order } from '../types/order'

export function OrdersListPage() {
  const [orders, setOrders] = useState<Order[]>([])
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [reloadKey, setReloadKey] = useState(0)

  useEffect(() => {
    let isMounted = true
    setIsLoading(true)
    setError(null)

    getOrders()
      .then((data) => {
        if (isMounted) setOrders(data)
      })
      .catch((err: unknown) => {
        if (isMounted) setError(extractErrorMessage(err))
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
        <ul className="order-list">
          {orders.map((order) => (
            <li key={order.id} className="order-list__item">
              <Link to={`/orders/${order.id}`} className="order-list__link">
                <OrderCard order={order} />
              </Link>
            </li>
          ))}
        </ul>
      )}
    </>
  )
}
