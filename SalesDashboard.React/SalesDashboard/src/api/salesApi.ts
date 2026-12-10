import axios from 'axios'
import { API_BASE_URL } from '../config'

export interface DailySalesRequest {
  date: string
}

export interface WeeklySalesRequest {
  weekNumber: number
  year: number
}

export interface SalesResponse {
  amount: number
}

type SalesRequest = DailySalesRequest | WeeklySalesRequest

function getApiBaseUrl() {
  if (!API_BASE_URL) {
    throw new Error(
      'VITE_API_BASE_URL is not configured. Set it to the API base URL ending in /api.',
    )
  }

  return API_BASE_URL
}

function isSalesResponse(value: unknown): value is SalesResponse {
  return (
    typeof value === 'object' &&
    value !== null &&
    'amount' in value &&
    typeof value.amount === 'number' &&
    Number.isFinite(value.amount)
  )
}

async function requestSales(
  endpoint: string,
  request: SalesRequest,
  signal?: AbortSignal,
): Promise<SalesResponse> {
  const response = await axios.get<unknown>(endpoint, {
    baseURL: getApiBaseUrl(),
    params: request,
    signal,
  })

  if (!isSalesResponse(response.data)) {
    throw new Error(
      'The sales API returned an invalid response. Expected an object with a numeric amount.',
    )
  }

  return response.data
}

export function getDailySales(
  request: DailySalesRequest,
  signal?: AbortSignal,
): Promise<SalesResponse> {
  return requestSales('/sales/daily', request, signal)
}

export function getWeeklySales(
  request: WeeklySalesRequest,
  signal?: AbortSignal,
): Promise<SalesResponse> {
  return requestSales('/sales/weekly', request, signal)
}
