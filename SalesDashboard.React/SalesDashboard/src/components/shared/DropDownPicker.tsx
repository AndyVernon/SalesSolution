import axios from 'axios'
import { useEffect, useId, useRef, useState } from 'react'
import { API_BASE_URL } from '../../config'

export type PickerValue = string | number

export interface PickerOption<TValue extends PickerValue> {
  value: TValue
  label: string
}

export interface DropDownPickerProps<TValue extends PickerValue> {
  label: string
  value: TValue | null
  onChange: (value: TValue | null) => void
  endpoint: string
  params?: Record<string, string | number | boolean | null | undefined>
  baseUrl?: string
  placeholder?: string
  disabled?: boolean
  required?: boolean
  name?: string
}

function DropDownPicker<TValue extends PickerValue>({
  label,
  value,
  onChange,
  endpoint,
  params,
  baseUrl,
  placeholder = 'Select an option',
  disabled = false,
  required = false,
  name,
}: DropDownPickerProps<TValue>) {
  const selectId = useId()
  const [options, setOptions] = useState<readonly PickerOption<TValue>[]>(
    [],
  )
  const [loadState, setLoadState] = useState<
    'loading' | 'success' | 'error'
  >('loading')
  const [errorMessage, setErrorMessage] = useState('')
  const paramsRef = useRef(params)
  const paramsKey = JSON.stringify(params ?? {})

  useEffect(() => {
    paramsRef.current = params
  }, [params])

  useEffect(() => {
    const controller = new AbortController()
    const resolvedBaseUrl = baseUrl ?? API_BASE_URL

    const load = async () => {
      setLoadState('loading')
      setErrorMessage('')

      try {
        if (!resolvedBaseUrl) {
          throw new Error(
            'VITE_API_BASE_URL is not configured. Set it to the API base URL ending in /api.',
          )
        }

        const response = await axios.get<unknown>(endpoint, {
          baseURL: resolvedBaseUrl,
          params: paramsRef.current,
          signal: controller.signal,
        })

        if (!Array.isArray(response.data)) {
          throw new Error(
            'The API returned an invalid response. Expected a collection of key/value pairs.',
          )
        }

        const loadedOptions = response.data.map((pair: unknown) => {
          if (typeof pair !== 'object' || pair === null) {
            throw new Error(
              'The API returned an invalid key/value pair.',
            )
          }

          const record = pair as Record<string, unknown>
          const key = record.key ?? record.Key
          const text = record.value ?? record.Value

          if (
            (typeof key !== 'string' && typeof key !== 'number') ||
            typeof text !== 'string'
          ) {
            throw new Error(
              'The API returned an invalid key/value pair. Key must be a string or number and value must be text.',
            )
          }

          return {
            value: key as TValue,
            label: text,
          }
        })

        if (!controller.signal.aborted) {
          setOptions(loadedOptions)
          setLoadState('success')
        }
      } catch (error) {
        if (!controller.signal.aborted) {
          setOptions([])
          setLoadState('error')
          setErrorMessage(
            error instanceof Error
              ? error.message
              : 'An unknown error occurred while loading options.',
          )
        }
      }
    }

    void load()

    return () => controller.abort()
  }, [baseUrl, endpoint, paramsKey])

  const handleChange = (nextValue: string) => {
    if (!nextValue) {
      onChange(null)
      return
    }

    const selectedOption = options.find(
      (option) => String(option.value) === nextValue,
    )
    onChange(selectedOption?.value ?? null)
  }

  const selectedValue = value === null ? '' : String(value)

  return (
    <div>
      <label htmlFor={selectId}>{label}</label>
      <select
        id={selectId}
        name={name}
        value={selectedValue}
        onChange={(event) => handleChange(event.currentTarget.value)}
        disabled={disabled || loadState === 'loading'}
        required={required}
      >
        <option value="">
          {loadState === 'loading' ? 'Loading...' : placeholder}
        </option>
        {options.map((option) => (
          <option key={String(option.value)} value={String(option.value)}>
            {option.label}
          </option>
        ))}
      </select>
      {loadState === 'error' && (
        <p role="alert">
          Unable to load {label.toLowerCase()}: {errorMessage}
        </p>
      )}
    </div>
  )
}

export default DropDownPicker
