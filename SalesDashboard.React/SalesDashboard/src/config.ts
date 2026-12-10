const DEVELOPMENT_API_BASE_URL = 'https://localhost:7135/api'

export const API_BASE_URL = import.meta.env.DEV
  ? DEVELOPMENT_API_BASE_URL
  : import.meta.env.VITE_API_BASE_URL?.trim().replace(/\/+$/, '')
