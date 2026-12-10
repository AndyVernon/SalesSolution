import { useState } from 'react'
import DailySales from './daily/DailySales'
import WeeklySales from './weekly/WeeklySales'
import DatePicker from '../shared/DatePicker'

type SalesView = 'daily' | 'weekly'

function SalesDashboard() {
  const [salesView, setSalesView] = useState<SalesView>('daily')
  const [selectedDate, setSelectedDate] = useState(() => {
    const today = new Date()
    const month = String(today.getMonth() + 1).padStart(2, '0')
    const day = String(today.getDate()).padStart(2, '0')

    return `${today.getFullYear()}-${month}-${day}`
  })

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
      <DatePicker value={selectedDate} onChange={setSelectedDate} />
      {salesView === 'daily' ? (
        <DailySales salesValue={0.0} />
      ) : (
        <WeeklySales
          salesValue={0.0}
          weekContainingDate={selectedDate}
        />
      )}
    </>
  )
}

export default SalesDashboard
