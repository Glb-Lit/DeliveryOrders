import { useState } from 'react'
import type { FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { resolveApiError } from '../api/errors'
import { createOrder } from '../api/ordersApi'
import { ErrorMessage } from '../components/ErrorMessage'
import { FormField } from '../components/FormField'
import { PageHeader } from '../components/PageHeader'
import { toCreateOrderRequest, todayIsoDate } from '../mappings/orderMappings'
import type { OrderFormState } from '../types/order'

const emptyForm: OrderFormState = {
  senderCity: '',
  senderAddress: '',
  receiverCity: '',
  receiverAddress: '',
  weight: '',
  pickupDate: todayIsoDate(),
}

const EMPTY_ERRORS: Record<keyof OrderFormState, string> = {
  senderCity: 'Sender city is required',
  senderAddress: 'Sender address is required',
  receiverCity: 'Receiver city is required',
  receiverAddress: 'Receiver address is required',
  weight: 'Weight is required and must be a positive number',
  pickupDate: 'Pickup date is required',
}

export function CreateOrderPage() {
  const navigate = useNavigate()
  const [form, setForm] = useState<OrderFormState>(emptyForm)
  const [errors, setErrors] = useState<Partial<Record<keyof OrderFormState, string>>>({})
  const [submitError, setSubmitError] = useState<string | null>(null)
  const [isSubmitting, setIsSubmitting] = useState(false)

  const handleChange = (field: keyof OrderFormState, value: string) => {
    setForm((prev) => ({ ...prev, [field]: value }))
    if (errors[field]) {
      setErrors((prev) => {
        const next = { ...prev }
        delete next[field]
        return next
      })
    }
  }

  const handleSubmit = async (event: FormEvent<HTMLFormElement>) => {
    event.preventDefault()

    const nextErrors: Partial<Record<keyof OrderFormState, string>> = {}

    if (!form.senderCity.trim()) nextErrors.senderCity = EMPTY_ERRORS.senderCity
    if (!form.senderAddress.trim()) nextErrors.senderAddress = EMPTY_ERRORS.senderAddress
    if (!form.receiverCity.trim()) nextErrors.receiverCity = EMPTY_ERRORS.receiverCity
    if (!form.receiverAddress.trim()) nextErrors.receiverAddress = EMPTY_ERRORS.receiverAddress

    const weight = Number(form.weight)
    if (!form.weight.trim() || !Number.isFinite(weight) || weight <= 0) {
      nextErrors.weight = EMPTY_ERRORS.weight
    }

    if (!form.pickupDate) nextErrors.pickupDate = EMPTY_ERRORS.pickupDate

    setErrors(nextErrors)
    if (Object.keys(nextErrors).length > 0) return

    setIsSubmitting(true)
    setSubmitError(null)

    try {
      const created = await createOrder(toCreateOrderRequest(form))
      navigate(`/orders/${created.orderNumber}`)
    } catch (err) {
      const info = resolveApiError(err)
      setSubmitError(info.message)

      if (info.fieldErrors.length > 0) {
        const fieldErrors: Partial<Record<keyof OrderFormState, string>> = {}
        for (const fieldError of info.fieldErrors) {
          if (fieldError.field in EMPTY_ERRORS) {
            fieldErrors[fieldError.field as keyof OrderFormState] = fieldError.message
          }
        }
        setErrors(fieldErrors)
      }
    } finally {
      setIsSubmitting(false)
    }
  }

  return (
    <>
      <PageHeader title="New order" subtitle="Fill in the delivery details to create an order." />

      <form className="card form" onSubmit={handleSubmit} noValidate>
        <fieldset className="form__section">
          <legend className="form__section-title">Sender</legend>
          <div className="form__grid">
            <FormField id="senderCity" label="City" error={errors.senderCity}>
              <input
                id="senderCity"
                type="text"
                value={form.senderCity}
                onChange={(e) => handleChange('senderCity', e.target.value)}
                autoComplete="off"
              />
            </FormField>
            <FormField id="senderAddress" label="Address" error={errors.senderAddress}>
              <input
                id="senderAddress"
                type="text"
                value={form.senderAddress}
                onChange={(e) => handleChange('senderAddress', e.target.value)}
                autoComplete="off"
              />
            </FormField>
          </div>
        </fieldset>

        <fieldset className="form__section">
          <legend className="form__section-title">Receiver</legend>
          <div className="form__grid">
            <FormField id="receiverCity" label="City" error={errors.receiverCity}>
              <input
                id="receiverCity"
                type="text"
                value={form.receiverCity}
                onChange={(e) => handleChange('receiverCity', e.target.value)}
                autoComplete="off"
              />
            </FormField>
            <FormField id="receiverAddress" label="Address" error={errors.receiverAddress}>
              <input
                id="receiverAddress"
                type="text"
                value={form.receiverAddress}
                onChange={(e) => handleChange('receiverAddress', e.target.value)}
                autoComplete="off"
              />
            </FormField>
          </div>
        </fieldset>

        <fieldset className="form__section">
          <legend className="form__section-title">Cargo</legend>
          <div className="form__grid">
            <FormField id="weight" label="Weight (kg)" error={errors.weight}>
              <input
                id="weight"
                type="number"
                min="0.01"
                step="0.01"
                inputMode="decimal"
                value={form.weight}
                onChange={(e) => handleChange('weight', e.target.value)}
              />
            </FormField>
            <FormField id="pickupDate" label="Pickup date" error={errors.pickupDate}>
              <input
                id="pickupDate"
                type="date"
                value={form.pickupDate}
                onChange={(e) => handleChange('pickupDate', e.target.value)}
              />
            </FormField>
          </div>
        </fieldset>

        {submitError ? <ErrorMessage message={submitError} /> : null}

        <div className="form__actions">
          <button type="button" className="button button--ghost" onClick={() => navigate('/orders')}>
            Cancel
          </button>
          <button type="submit" className="button" disabled={isSubmitting}>
            {isSubmitting ? 'Creating…' : 'Create order'}
          </button>
        </div>
      </form>
    </>
  )
}
