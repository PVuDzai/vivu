import api from './axios'

export const authApi = {
  register: (payload) => api.post('/api/auth/register', payload),
  login: (payload) => api.post('/api/auth/login', payload),
}

export const userApi = {
  getMe: () => api.get('/api/users/me'),
  updateProfile: (payload) => api.put('/api/users/me', payload),
  submitKyc: (payload) => api.put('/api/users/me/kyc', payload),
  becomeOwner: () => api.post('/api/users/become-owner'),
  uploadImage: (file, folder = 'general') => {
    const formData = new FormData()
    formData.append('file', file)
    return api.post(`/api/users/upload?folder=${folder}`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' },
    })
  },
}

export const vehicleApi = {
  search: (params) => api.get('/api/vehicles', { params }),
  getDetail: (id) => api.get(`/api/vehicles/${id}`),
  getAvailability: (id, params) => api.get(`/api/vehicles/${id}/availability`, { params }),
  getOwnerVehicles: () => api.get('/api/owner/vehicles'),
  createVehicle: (payload) => api.post('/api/owner/vehicles', payload),
  updateVehicle: (id, payload) => api.put(`/api/owner/vehicles/${id}`, payload),
  hideVehicle: (id) => api.delete(`/api/owner/vehicles/${id}`),
  addBlock: (vehicleId, payload) => api.post(`/api/owner/vehicles/${vehicleId}/blocks`, payload),
  deleteBlock: (blockId) => api.delete(`/api/owner/blocks/${blockId}`),
}

export const bookingApi = {
  pricePreview: (payload) => api.post('/api/bookings/price-preview', payload),
  create: (payload) => api.post('/api/bookings', payload),
  getMyBookings: () => api.get('/api/bookings/my'),
  getOwnerBookings: () => api.get('/api/owner/bookings'),
  getOwnerSchedule: (params) => api.get('/api/owner/schedule', { params }),
  approve: (id) => api.patch(`/api/owner/bookings/${id}/approve`),
  reject: (id, reason) => api.patch(`/api/owner/bookings/${id}/reject`, { reason }),
  payDeposit: (id, method = 'Mock') => api.post(`/api/bookings/${id}/pay-deposit`, { method }),
  cancel: (id, reason) => api.patch(`/api/bookings/${id}/cancel`, { reason }),
}

export const contractApi = {
  getByBooking: (bookingId) => api.get(`/api/contracts/by-booking/${bookingId}`),
  sign: (id, signatureDataUrl) => api.post(`/api/contracts/${id}/sign`, { signatureDataUrl }),
  checkin: (id, payload) => api.post(`/api/contracts/${id}/checkin`, payload),
  checkout: (id, payload) => api.post(`/api/contracts/${id}/checkout`, payload),
  downloadPdf: (id) => api.get(`/api/contracts/${id}/pdf`, { responseType: 'blob' }),
}

export const maintenanceApi = {
  getAll: (params) => api.get('/api/owner/maintenance', { params }),
  getAlerts: () => api.get('/api/owner/maintenance/alerts'),
  create: (vehicleId, payload) => api.post(`/api/owner/vehicles/${vehicleId}/maintenance`, payload),
  update: (id, payload) => api.put(`/api/owner/maintenance/${id}`, payload),
  remove: (id) => api.delete(`/api/owner/maintenance/${id}`),
}

export const reviewApi = {
  create: (payload) => api.post('/api/reviews', payload),
}

export const adminApi = {
  getOverview: () => api.get('/api/admin/analytics/overview'),
  getPendingKyc: () => api.get('/api/admin/kyc/pending'),
  decideKyc: (userId, decision) => api.patch(`/api/admin/kyc/${userId}`, { decision }),
  getPendingVehicles: () => api.get('/api/admin/vehicles/pending'),
  decideVehicle: (id, decision) => api.patch(`/api/admin/vehicles/${id}/approval`, { decision }),
  getUsers: () => api.get('/api/admin/users'),
  toggleUserActive: (id) => api.patch(`/api/admin/users/${id}/toggle-active`),
}
