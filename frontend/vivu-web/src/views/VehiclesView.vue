<script setup>
import { ref, onMounted } from 'vue'
import { vehicleApi } from '../api'
import { useVehicleFilterStore } from '../stores/vehicleFilter'
import VehicleCard from '../components/VehicleCard.vue'

const filter = useVehicleFilterStore()
const vehicles = ref([])
const total = ref(0)
const page = ref(1)
const loading = ref(false)
const errorMessage = ref('')

const cities = ['', 'Hà Nội', 'TP.HCM', 'Đà Nẵng']
const bodyTypes = ['', 'Sedan', 'SUV', 'MPV', 'Hatchback', 'EV']
const seatOptions = [
  { title: 'Tất cả số chỗ', value: null },
  { title: '4 chỗ', value: 4 },
  { title: '5 chỗ', value: 5 },
  { title: '7 chỗ', value: 7 },
]
const transmissions = [
  { title: 'Tất cả hộp số', value: '' },
  { title: 'Số tự động', value: 'Auto' },
  { title: 'Số sàn', value: 'Manual' },
]
const sortOptions = [
  { title: 'Mới nhất', value: 'newest' },
  { title: 'Giá thấp đến cao', value: 'price_asc' },
  { title: 'Giá cao đến thấp', value: 'price_desc' },
  { title: 'Đánh giá cao nhất', value: 'rating' },
]

async function fetchVehicles(resetPage = false) {
  if (resetPage) page.value = 1
  loading.value = true
  errorMessage.value = ''
  try {
    const params = {
      page: page.value,
      pageSize: 9,
      sort: filter.sort,
    }
    if (filter.search) params.search = filter.search
    if (filter.city) params.city = filter.city
    if (filter.bodyType) params.bodyType = filter.bodyType
    if (filter.seats) params.seats = filter.seats
    if (filter.transmission) params.transmission = filter.transmission
    if (filter.minPrice) params.minPrice = filter.minPrice
    if (filter.maxPrice) params.maxPrice = filter.maxPrice
    if (filter.startTime && filter.endTime) {
      params.startTime = new Date(filter.startTime).toISOString()
      params.endTime = new Date(filter.endTime).toISOString()
    }

    const { data } = await vehicleApi.search(params)
    vehicles.value = data.items || []
    total.value = data.total || 0
  } catch (err) {
    errorMessage.value = err.response?.data?.message || 'Không thể tải danh sách xe. Vui lòng kiểm tra kết nối API.'
  } finally {
    loading.value = false
  }
}

function resetFilters() {
  filter.reset()
  fetchVehicles(true)
}

onMounted(() => {
  fetchVehicles()
})
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Tìm và lọc xe tự lái</h1>
          <p style="color: var(--color-muted);">
            Lọc theo dòng xe, mức giá, số chỗ và kiểm tra lịch trống thực tế.
          </p>
        </div>
        <p style="font-weight: 700; font-variant-numeric: tabular-nums;">
          Tìm thấy {{ total }} xe phù hợp
        </p>
      </div>

      <!-- Filter Workbench Card -->
      <div class="vv-card-surface mb-8">
        <v-row dense>
          <v-col cols="12" sm="6" md="3">
            <v-text-field
              v-model="filter.search"
              label="Tìm tên xe, hãng xe"
              prepend-inner-icon="mdi-magnify"
              clearable
              hide-details="auto"
              @keyup.enter="fetchVehicles(true)"
            />
          </v-col>
          <v-col cols="12" sm="6" md="3">
            <v-select
              v-model="filter.city"
              :items="cities.map(c => ({ title: c || 'Tất cả thành phố', value: c }))"
              label="Khu vực"
              hide-details="auto"
            />
          </v-col>
          <v-col cols="12" sm="6" md="2">
            <v-select
              v-model="filter.bodyType"
              :items="bodyTypes.map(b => ({ title: b || 'Tất cả dòng xe', value: b }))"
              label="Dòng xe"
              hide-details="auto"
            />
          </v-col>
          <v-col cols="12" sm="6" md="2">
            <v-select
              v-model="filter.seats"
              :items="seatOptions"
              label="Số chỗ"
              hide-details="auto"
            />
          </v-col>
          <v-col cols="12" sm="6" md="2">
            <v-select
              v-model="filter.transmission"
              :items="transmissions"
              label="Hộp số"
              hide-details="auto"
            />
          </v-col>

          <v-col cols="12" sm="6" md="2">
            <v-text-field
              v-model.number="filter.minPrice"
              label="Giá từ (VNĐ)"
              type="number"
              step="50000"
              hide-details="auto"
            />
          </v-col>
          <v-col cols="12" sm="6" md="2">
            <v-text-field
              v-model.number="filter.maxPrice"
              label="Giá đến (VNĐ)"
              type="number"
              step="50000"
              hide-details="auto"
            />
          </v-col>
          <v-col cols="12" sm="6" md="3">
            <v-text-field
              v-model="filter.startTime"
              label="Nhận xe (lọc trống lịch)"
              type="datetime-local"
              hide-details="auto"
            />
          </v-col>
          <v-col cols="12" sm="6" md="3">
            <v-text-field
              v-model="filter.endTime"
              label="Trả xe (lọc trống lịch)"
              type="datetime-local"
              hide-details="auto"
            />
          </v-col>
          <v-col cols="12" sm="6" md="2">
            <v-select
              v-model="filter.sort"
              :items="sortOptions"
              label="Sắp xếp"
              hide-details="auto"
            />
          </v-col>
        </v-row>

        <div class="d-flex flex-wrap ga-3 mt-4">
          <button type="button" class="vv-btn vv-btn--primary" :disabled="loading" @click="fetchVehicles(true)">
            Áp dụng bộ lọc
          </button>
          <button type="button" class="vv-btn vv-btn--on-card" @click="resetFilters">
            Đặt lại bộ lọc
          </button>
        </div>
      </div>

      <!-- Error state -->
      <v-alert v-if="errorMessage" type="error" variant="tonal" rounded="xl" class="mb-6">
        {{ errorMessage }}
      </v-alert>

      <!-- Loading state -->
      <div v-if="loading" class="vv-fleet-grid">
        <v-skeleton-loader v-for="i in 6" :key="i" type="image, article" color="secondary" rounded="xl" />
      </div>

      <!-- Empty state -->
      <div v-else-if="!vehicles.length" class="vv-tile text-center" style="padding: var(--space-2xl);">
        <h2 style="font-size: var(--text-title); margin-bottom: var(--space-xs);">Không có xe trống khớp bộ lọc này</h2>
        <p style="color: var(--color-muted); margin-bottom: var(--space-md);">
          Hãy thử nới rộng khoảng giá, đổi ngày nhận trả xe hoặc đặt lại bộ lọc.
        </p>
        <button type="button" class="vv-btn vv-btn--primary" @click="resetFilters">
          Xem tất cả xe đang mở
        </button>
      </div>

      <!-- Full state -->
      <template v-else>
        <div class="vv-fleet-grid">
          <VehicleCard v-for="v in vehicles" :key="v.id" :vehicle="v" />
        </div>

        <div v-if="total > 9" class="d-flex justify-center mt-8">
          <v-pagination
            v-model="page"
            :length="Math.ceil(total / 9)"
            color="primary"
            @update:model-value="fetchVehicles(false)"
          />
        </div>
      </template>
    </div>
  </section>
</template>
