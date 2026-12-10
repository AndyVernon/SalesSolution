type DailySalesProps = {
  salesValue: number
}

function DailySales({ salesValue }: DailySalesProps) {
  return <p>{salesValue.toFixed(2)}</p>
}

export default DailySales