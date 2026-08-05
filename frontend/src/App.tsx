import { Navigate, Route, Routes } from 'react-router-dom'
import { Layout } from './components/Layout'
import { CreateOrderPage } from './pages/CreateOrderPage'
import { OrderDetailsPage } from './pages/OrderDetailsPage'
import { OrdersListPage } from './pages/OrdersListPage'

export function App() {
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route path="/" element={<Navigate to="/orders" replace />} />
        <Route path="/orders" element={<OrdersListPage />} />
        <Route path="/orders/create" element={<CreateOrderPage />} />
        <Route path="/orders/:orderNumber" element={<OrderDetailsPage />} />
        <Route path="*" element={<Navigate to="/orders" replace />} />
      </Route>
    </Routes>
  )
}
