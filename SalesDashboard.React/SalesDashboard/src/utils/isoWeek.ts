export interface IsoWeek {
  weekNumber: number
  year: number
}

export function getIsoWeek(dateValue: string): IsoWeek | null {
  const [year, month, day] = dateValue.split('-').map(Number)
  const date = new Date(Date.UTC(year, month - 1, day))

  if (
    !Number.isInteger(year) ||
    !Number.isInteger(month) ||
    !Number.isInteger(day) ||
    date.getUTCFullYear() !== year ||
    date.getUTCMonth() !== month - 1 ||
    date.getUTCDate() !== day
  ) {
    return null
  }

  const dayOfWeek = date.getUTCDay() || 7
  date.setUTCDate(date.getUTCDate() + 4 - dayOfWeek)

  const weekYear = date.getUTCFullYear()
  const firstDayOfWeekYear = new Date(Date.UTC(weekYear, 0, 1))
  const weekNumber = Math.ceil(
    ((date.getTime() - firstDayOfWeekYear.getTime()) / 86400000 + 1) / 7,
  )

  return { weekNumber, year: weekYear }
}
