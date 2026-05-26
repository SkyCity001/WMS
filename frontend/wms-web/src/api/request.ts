import axios from 'axios'

const request = axios.create({
  baseURL: 'http://localhost:5002/api',
  timeout: 10000
})

request.interceptors.request.use(config => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  return config
})

request.interceptors.response.use(
  response => response.data,
  error => {
    if (error.response?.status === 400 && error.response?.data) {
      return error.response.data
    }
    console.error('API Error:', error)
    return Promise.reject(error)
  }
)

export default request