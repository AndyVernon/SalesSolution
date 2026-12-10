type WeeklySalesProps = {
  salesValue: number
  weekContainingDate: string
}

function getIsoWeek(dateValue: string) {
  if (!dateValue) {
    return null
  }

  const [year, month, day] = dateValue.split('-').map(Number)
  const date = new Date(Date.UTC(year, month - 1, day))
  const dayOfWeek = date.getUTCDay() || 7

  date.setUTCDate(date.getUTCDate() + 4 - dayOfWeek)

  const weekYear = date.getUTCFullYear()
  const firstDayOfWeekYear = new Date(Date.UTC(weekYear, 0, 1))
  const weekNumber = Math.ceil(
    ((date.getTime() - firstDayOfWeekYear.getTime()) / 86400000 + 1) / 7,
  )

  return { number: weekNumber, year: weekYear }
}

function WeeklySales({ salesValue, weekContainingDate }: WeeklySalesProps) {
  const week = getIsoWeek(weekContainingDate)

  return (
    <>
      <p>{week ? `Week ${week.number} ${week.year}` : 'Select a date'}</p>
      <p>{salesValue.toFixed(2)}</p>
    </>
  )
}

export default WeeklySales
