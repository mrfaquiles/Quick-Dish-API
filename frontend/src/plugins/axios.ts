import axios from 'axios';

const api = axios.create({
  baseURL: process.env.VUE_APP_BACKEND_API || 'https://localhost:7173/api',
  timeout: 10000,
  withCredentials: true,
  headers: {
    'Content-Type': 'application/json',
    Accept: 'application/json'
  }
});

api.interceptors.response.use((response) => {
  const payload = response.data;
  if (payload && typeof payload === 'object' && 'data' in payload) return response;

  return {
    ...response,
    data: {
      data: payload,
      message: typeof payload === 'string' ? payload : undefined
    }
  };
});

export default api;
