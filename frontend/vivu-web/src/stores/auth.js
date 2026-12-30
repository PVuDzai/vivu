import { defineStore } from 'pinia'
import { authApi, userApi } from '../api'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('vivu_token') || '',
    user: JSON.parse(localStorage.getItem('vivu_user') || 'null'),
  }),
  getters: {
    isAuthenticated: (state) => Boolean(state.token && state.user),
    isOwner: (state) => state.user?.role === 'Owner' || state.user?.role === 'Admin',
    isAdmin: (state) => state.user?.role === 'Admin',
    isKycVerified: (state) => state.user?.kycStatus === 'Verified',
  },
  actions: {
    setSession(token, user) {
      this.token = token
      this.user = user
      localStorage.setItem('vivu_token', token)
      localStorage.setItem('vivu_user', JSON.stringify(user))
    },
    async login(username, password) {
      const { data } = await authApi.login({ username, password })
      this.setSession(data.token, data.user)
      return data.user
    },
    async register(payload) {
      const { data } = await authApi.register(payload)
      this.setSession(data.token, data.user)
      return data.user
    },
    async refreshProfile() {
      if (!this.token) return null
      const { data } = await userApi.getMe()
      this.user = data
      localStorage.setItem('vivu_user', JSON.stringify(data))
      return data
    },
    async becomeOwner() {
      const { data } = await userApi.becomeOwner()
      this.setSession(data.token, data.user)
      return data.user
    },
    logout() {
      this.token = ''
      this.user = null
      localStorage.removeItem('vivu_token')
      localStorage.removeItem('vivu_user')
    },
  },
})
