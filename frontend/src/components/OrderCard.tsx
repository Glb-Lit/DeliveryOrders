import type { Order } from '../types/order'
import { formatCreatedAt, formatPickupDate } from '../mappings/orderMappings'

interface OrderCardProps {
  order: Order
}

export function OrderCard({ order }: OrderCardProps) {
  return (
    <article className="order-card">
      <header className="order-card__header">
        <div>
          <span className="order-card__number">{order.orderNumber}</span>
          <span className="order-card__created">{formatCreatedAt(order.createdAt)}</span>
        </div>
        <span className="order-card__weight">{order.weight} kg</span>
      </header>

      <dl className="order-card__route">
        <div className="order-card__leg">
          <dt className="order-card__label">From</dt>
          <dd className="order-card__value">
            <strong>{order.senderCity}</strong>
            <span>{order.senderAddress}</span>
          </dd>
        </div>
        <div className="order-card__leg">
          <dt className="order-card__label">To</dt>
          <dd className="order-card__value">
            <strong>{order.receiverCity}</strong>
            <span>{order.receiverAddress}</span>
          </dd>
        </div>
      </dl>

      <footer className="order-card__footer">
        <span>Pickup: {formatPickupDate(order.pickupDate)}</span>
        <span className="order-card__view">View details</span>
      </footer>
    </article>
  )
}
