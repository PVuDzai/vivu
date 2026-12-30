import { defineStore } from 'pinia'

export const useVehicleFilterStore = defineStore('vehicleFilter', {
  state: () => ({
    search: '',
    city: '',
    bodyType: '',
    seats: null,
    transmission: '',
    minPrice: null,
    maxPrice: null,
    startTime: '',
    endTime: '',
    sort: 'newest',
  }),
  actions: {
    reset() {
      this.search = ''
      this.city = ''
      this.bodyType = ''
      this.seats = null
      this.transmission = ''
      this.minPrice = null
      this.maxPrice = null
      this.startTime = ''
      this.endTime = ''
      this.sort = 'newest'
    },
  },
})
