type DatePickerProps = {
  value: string
  onChange: (value: string) => void
}

function DatePicker({ value, onChange }: DatePickerProps) {
  return (
    <input
      aria-label="Select date"
      type="date"
      value={value}
      onChange={(event) => onChange(event.currentTarget.value)}
    />
  )
}

export default DatePicker
