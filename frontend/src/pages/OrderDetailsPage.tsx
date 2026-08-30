import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { resolveApiError } from '../api/errors'
import { getOrderByNumber } from '../api/ordersApi'
import { ErrorMessage } from '../components/ErrorMessage'
import { LoadingState } from '../components/LoadingState'
import { PageHeader } from '../components/PageHeader'
import { formatCreatedAt, formatPickupDate } from '../mappings/orderMappings'
import type { Order } from '../types/order'

export function OrderDetailsPage() {
  const { orderNumber } = useParams<{ orderNumber: string }>()
  const [order, setOrder] = useState<Order | null>(null)
  const [isLoading, setIsLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    if (!orderNumber) {
      setError('Order not found.')
      setIsLoading(false)
      return
    }

    let isMounted = true
    setIsLoading(true)
    setError(null)

    getOrderByNumber(orderNumber)
      .then((data) => {
        if (isMounted) setOrder(data)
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
  }, [orderNumber])

  if (isLoading) return <LoadingState label="Loading order…" />

  if (error || !order) {
    return (
      <>
        <PageHeader title="Order" />
        <ErrorMessage message={error ?? 'Order not found.'} />
        <Link to="/orders" className="button button--ghost">
          Back to orders
        </Link>
      </>
    )
  }

  return (
    <>
      <PageHeader title={order.orderNumber} subtitle="Order details" />

      <div className="card details">
        <section className="details__section">
          <h2 className="details__heading">Route</h2>
          <div className="details__grid">
            <dl className="details__group">
              <dt>From</dt>
              <dd>
                <strong>{order.senderCity}</strong>
              </dd>
              <dd>{order.senderAddress}</dd>
            </dl>
            <dl className="details__group">
              <dt>To</dt>
              <dd>
                <strong>{order.receiverCity}</strong>
              </dd>
              <dd>{order.receiverAddress}</dd>
            </dl>
          </div>
        </section>

        <section className="details__section">
          <h2 className="details__heading">Cargo</h2>
          <dl className="details__group details__group--row">
            <div>
              <dt>Weight</dt>
              <dd>{order.weight} kg</dd>
            </div>
            <div>
              <dt>Pickup date</dt>
              <dd>{formatPickupDate(order.pickupDate)}</dd>
            </div>
          </dl>
        </section>

        <section className="details__section">
          <h2 className="details__heading">Reference</h2>
          <dl className="details__group details__group--row">
            <div>
              <dt>Order number</dt>
              <dd>{order.orderNumber}</dd>
            </div>
            <div>
              <dt>Created at</dt>
              <dd>{formatCreatedAt(order.createdAt)}</dd>
            </div>
          </dl>
        </section>
      </div>

      <Link to="/orders" className="button button--ghost">
        Back to orders
      </Link>
    </>
  )
}
