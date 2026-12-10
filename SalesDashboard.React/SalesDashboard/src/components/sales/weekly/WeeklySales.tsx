import { getIsoWeek } from '../../../utils/isoWeek'

type WeeklySalesProps = {
  salesValue: number | null
  weekContainingDate: string
}

function WeeklySales({ salesValue, weekContainingDate }: WeeklySalesProps) {
  const week = getIsoWeek(weekContainingDate)

  return (
    <>
      <p>
        {week
          ? `Week ${week.weekNumber} ${week.year}`
          : 'Select a valid date'}
      </p>
      {salesValue !== null && <p>{salesValue.toFixed(2)}</p>}
    </>
  )
}

export default WeeklySales
