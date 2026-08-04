# Frontend Agent Instructions

## Purpose

Build the frontend for the Delivery Orders test task. The app must be simple, clean, production-like, and easy to run locally.

## Tech Stack

* React
* TypeScript
* Vite
* Axios for HTTP requests
* React Router for routing

## Hard Constraints

* Do not use Redux, MobX, Zustand, or any other global state library.
* Do not use form libraries unless absolutely necessary.
* Do not use a UI kit unless a task requirement explicitly changes.
* Do not use class components.
* Do not use `any`.
* Keep dependencies minimal.

## UX / Visual Style

* Use a clean, restrained, corporate-style UI.
* Prefer a light theme.
* Use white backgrounds, subtle gray borders, and one calm accent color.
* Use generous whitespace and simple card-based layouts.
* Keep the design minimal and readable.
* The visual tone should feel close to a calm logistics/company website, not a consumer app.

## Routing

Use React Router with these pages:

* `/orders` — orders list
* `/orders/create` — create order form
* `/orders/:orderId` — order details (read-only)

## API Integration

The backend exposes these endpoints:

* `POST /api/orders`
* `GET /api/orders`
* `GET /api/orders/{orderId}`

Use Axios for all API calls.
Keep the API client in a dedicated file, for example:

* `src/api/http.ts`
* `src/api/ordersApi.ts`

## Data Contracts

Frontend DTOs must match the backend contracts exactly.

### CreateOrderRequest

* `senderCity`
* `senderAddress`
* `receiverCity`
* `receiverAddress`
* `weight`
* `pickupDate`

### GetOrderResponse

* `id`
* `orderNumber`
* `senderCity`
* `senderAddress`
* `receiverCity`
* `receiverAddress`
* `weight`
* `pickupDate`

## Forms

* Use controlled components.
* Use `useState` and `useEffect` for local state.
* All create form fields are required.
* Use native HTML validation where it helps, but do not rely on browser validation alone.
* Use `<input type="date">` for `pickupDate`.
* Convert dates to and from ISO-compatible string values consistently.

## Pages

### Orders List

* Show all created orders.
* Display the automatically generated order number.
* Show the user-facing fields from the order.
* Each row/card must be clickable and navigate to the read-only details page.

### Create Order

* Include all required fields from the backend contract.
* On successful creation, navigate to the created order details page.
* Show loading and error states.

### Order Details

* Read-only view only.
* Show all order fields.
* No editing on this page.

## Error Handling

* Show API errors in the UI.
* Show loading states during requests.
* Do not fail silently.
* Do not leave the user without feedback after a failed request.

## Project Structure

Use a simple and readable structure such as:

* `src/api/`
* `src/components/`
* `src/pages/`
* `src/types/`
* `src/mappings/`
* `src/styles/`

## Code Style

* Keep components small and focused.
* Prefer explicit types for API responses and form state.
* Use clear names for components, functions, and files.
* Keep mapping logic separate from pages where it makes sense.
* Do not over-engineer the architecture.

## Environment

* Read the API base URL from an environment variable, for example `VITE_API_BASE_URL`.
* Provide a sensible local default for development.

## Delivery Goal

The frontend should feel like a finished but compact product:

* easy to launch,
* easy to read,
* easy to test,
* visually clean,
* and aligned with the Delivery Orders test task.
