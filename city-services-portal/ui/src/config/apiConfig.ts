// The single place that knows where the API runs. Override with VITE_API_URL (e.g. in ui/.env.local).
export const API_BASE_URL: string = import.meta.env.VITE_API_URL ?? 'http://localhost:3101/api/v1';

// The API origin without the /api/v1 suffix.
export const API_ORIGIN: string = API_BASE_URL.replace(/\/api\/v1\/?$/, '');
