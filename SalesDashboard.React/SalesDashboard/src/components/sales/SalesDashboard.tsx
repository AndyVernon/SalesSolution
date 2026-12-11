import { useEffect, useState } from 'react'
import {
  getDailySales,
  getWeeklySales,
  type SalesResponse,
} from '../../api/salesApi'
import DailySales from './daily/DailySales'
import WeeklySales from './weekly/WeeklySales'
import DatePicker from '../shared/DatePicker'
import DropDownPicker from '../shared/DropDownPicker'
import { getIsoWeek } from '../../utils/isoWeek'

type SalesView = 'daily' | 'weekly'

type SalesLoadState =
  | {
      requestKey: string
      status: 'success'
      response: SalesResponse
    }
  | {
      requestKey: string
      status: 'error'
      message: string
    }

function SalesDashboard() {
  const [salesView, setSalesView] = useState<SalesView>('daily')
  const [customerId, setCustomerId] = useState<string | null>(null)
  const [branchId, setBranchId] = useState<string | null>(null)
  const [selectedDate, setSelectedDate] = useState(() => {
    const today = new Date()
    const month = String(today.getMonth() + 1).padStart(2, '0')
    const day = String(today.getDate()).padStart(2, '0')

    return `${today.getFullYear()}-${month}-${day}`
  })
  const [salesLoadState, setSalesLoadState] =
    useState<SalesLoadState | null>(null)
  const requestKey = `${salesView}:${selectedDate}`
  const currentSalesLoad =
    salesLoadState?.requestKey === requestKey ? salesLoadState : null

  useEffect(() => {
    const controller = new AbortController()

    if (!selectedDate) {
      return () => controller.abort()
    }

    const loadSales = async () => {
      try {
        let response: SalesResponse

        if (salesView === 'daily') {
          response = await getDailySales(
            { date: selectedDate },
            controller.signal,
          )
        } else {
          const week = getIsoWeek(selectedDate)

          if (!week) {
            throw new Error('The selected date is invalid.')
          }

          response = await getWeeklySales(
            { weekNumber: week.weekNumber, year: week.year },
            controller.signal,
          )
        }

        if (!controller.signal.aborted) {
          setSalesLoadState({
            requestKey,
            status: 'success',
            response,
          })
        }
      } catch (error) {
        if (!controller.signal.aborted) {
          setSalesLoadState({
            requestKey,
            status: 'error',
            message:
              error instanceof Error
                ? error.message
                : 'An unknown error occurred while loading sales.',
          })
        }
      }
    }

    void loadSales()

    return () => controller.abort()
  }, [requestKey, salesView, selectedDate])

  return (
    <>
      <fieldset>
        <legend>Sales period</legend>
        <label>
          <input
            type="radio"
            name="sales-period"
            value="daily"
            checked={salesView === 'daily'}
            onChange={() => setSalesView('daily')}
          />
          Daily
        </label>
        <label>
          <input
            type="radio"
            name="sales-period"
            value="weekly"
            checked={salesView === 'weekly'}
            onChange={() => setSalesView('weekly')}
          />
          Weekly
        </label>
      </fieldset>
      <DropDownPicker<string>
        label="Customer"
        endpoint="/reference/customers"
        value={customerId}
        onChange={setCustomerId}
      />
      <DropDownPicker<string>
        label="Branch"
        endpoint="/reference/branches"
        value={branchId}
        onChange={setBranchId}
      />
      <DatePicker value={selectedDate} onChange={setSelectedDate} />
      {!selectedDate && <p role="status">Select a date</p>}
      {selectedDate && !currentSalesLoad && (
        <p role="status">Loading sales...</p>
      )}
      {currentSalesLoad?.status === 'error' && (
        <p role="alert">
          Unable to load sales: {currentSalesLoad.message}
        </p>
      )}
      {selectedDate &&
        salesView === 'daily' &&
        currentSalesLoad?.status === 'success' && (
          <DailySales salesValue={currentSalesLoad.response.amount} />
      )}
      {selectedDate && salesView === 'weekly' && (
        <WeeklySales
          salesValue={
            currentSalesLoad?.status === 'success'
              ? currentSalesLoad.response.amount
              : null
          }
          weekContainingDate={selectedDate}
        />
      )}
    </>
  )
}

export default SalesDashboard
