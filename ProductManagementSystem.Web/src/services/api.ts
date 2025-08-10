import axios from 'axios'

const API_BASE_URL = 'http://localhost:5000/api'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

// Products API
export const productsApi = {
  getAll: () => api.get('/products'),
  getById: (id: number) => api.get(`/products/${id}`),
  create: (data: any) => api.post('/products', data),
  update: (id: number, data: any) => api.put(`/products/${id}`, data),
  delete: (id: number) => api.delete(`/products/${id}`),
  search: (query: string) => api.get(`/products/search?q=${query}`),
  getNeedingReorder: () => api.get('/products/reorder'),
  getWithMinimumOrders: () => api.get('/products/minimum-orders')
}

// Suppliers API
export const suppliersApi = {
  getAll: () => api.get('/suppliers'),
  getById: (id: number) => api.get(`/suppliers/${id}`),
  create: (data: any) => api.post('/suppliers', data),
  update: (id: number, data: any) => api.put(`/suppliers/${id}`, data),
  delete: (id: number) => api.delete(`/suppliers/${id}`),
  getLargest: () => api.get('/suppliers/largest')
}

// Statistics API
export const statisticsApi = {
  getAll: () => api.get('/statistics')
}

// Lookup API
export const lookupApi = {
  getQuantityPerUnit: () => api.get('/lookup/quantity-per-unit')
}

export default api 