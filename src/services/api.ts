import axios, { AxiosError } from 'axios';
import { message } from 'antd';

const api = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

// Response interceptor for error handling
api.interceptors.response.use(
  (response) => response,
  (error: AxiosError<{ errors: string[]; message: string }>) => {
    if (error.response) {
      const data = error.response.data;
      if (data?.errors && data.errors.length > 0) {
        data.errors.forEach((err) => message.error(err));
      } else if (data?.message) {
        message.error(data.message);
      } else {
        message.error(`Ошибка ${error.response.status}: ${error.response.statusText}`);
      }
    } else if (error.request) {
      message.error('Нет соединения с сервером. Проверьте подключение.');
    }
    return Promise.reject(error);
  }
);

export default api;
