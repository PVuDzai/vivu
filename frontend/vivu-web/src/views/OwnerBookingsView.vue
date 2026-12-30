<script setup>
import { ref, onMounted } from 'vue'
import { bookingApi } from '../api'
import { BOOKING_STATUS_MAP, formatVnd, formatDateTime } from '../utils/format'

const bookings = ref([])
const loading = ref(true)
const feedback = ref({ type: '', text: '' })

const headers = [
  { title: 'Mã đơn', key: 'bookingCode' },
  { title: 'Xe', key: 'vehicleName' },
  { title: 'Người thuê', key: 'renterName' },
  { title: 'Lịch trình', key: 'startTime' },
  { title: 'Tổng tiền', key: 'totalAmount' },
  { title: 'Trạng thái', key: 'status' },
  { title: 'Thao tác', key: 'actions', sortable: false },
]

async function loadBookings() {
  loading.value = true
  try {
    const { data } = await bookingApi.getOwnerBookings()
    bookings.value = data || []
  } finally {
    loading.value = false
  }
}

async function approve(item) {
  try {
    await bookingApi.approve(item.id)
    feedback.value = { type: 'success', text: `Đã duyệt đơn ${item.bookingCode}. Khách có 15 phút để thanh toán cọc.` }
    await loadBookings()
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Duyệt đơn thất bại.' }
  }
}

async function reject(item) {
  const reason = window.prompt('Nhập lý do từ chối đơn:', 'Xe không phù hợp lịch giao nhận')
  if (reason === null) return
  try {
    await bookingApi.reject(item.id, reason)
    feedback.value = { type: 'success', text: `Đã từ chối đơn ${item.bookingCode}.` }
    await loadBookings()
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Từ chối đơn thất bại.' }
  }
}

onMounted(() => loadBookings())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Quản lý đơn thuê xe</h1>
          <p style="color: var(--color-muted);">
            Duyệt yêu cầu đặt xe, mở hợp đồng điện tử và thực hiện biên bản giao nhận xe.
          </p>
        </div>
        <router-link to="/owner/schedule" class="vv-btn">Xem lịch tổng thể</router-link>
      </div>

      <v-alert v-if="feedback.text" :type="feedback.type" rounded="xl" class="mb-6">
        {{ feedback.text }}
      </v-alert>

      <div class="vv-card-surface">
        <v-data-table
          :headers="headers"
          :items="bookings"
          :loading="loading"
          no-data-text="Chưa có yêu cầu đặt xe nào."
        >
          <template #item.vehicleName="{ item }">
            <strong>{{ item.vehicleName }}</strong>
            <div style="font-size: var(--text-xs); color: var(--color-card-muted);">{{ item.licensePlate }}</div>
          </template>

          <template #item.renterName="{ item }">
            <div>{{ item.renterName }}</div>
            <div style="font-size: var(--text-xs); color: var(--color-card-muted);">GPLX: {{ item.renterLicenseNo || 'Đã xác minh' }}</div>
          </template>

          <template #item.startTime="{ item }">
            <div>{{ formatDateTime(item.startTime) }}</div>
            <div style="font-size: var(--text-xs); color: var(--color-card-muted);">đến {{ formatDateTime(item.endTime) }}</div>
          </template>

          <template #item.totalAmount="{ item }">
            <strong>{{ formatVnd(item.totalAmount) }}</strong>
          </template>

          <template #item.status="{ item }">
            <v-chip :color="BOOKING_STATUS_MAP[item.status]?.color || 'grey'" size="small">
              {{ BOOKING_STATUS_MAP[item.status]?.label || item.status }}
            </v-chip>
          </template>

          <template #item.actions="{ item }">
            <div class="d-flex flex-wrap ga-2">
              <v-btn v-if="item.status === 'Pending'" size="small" color="success" @click="approve(item)">Duyệt</v-btn>
              <v-btn v-if="item.status === 'Pending'" size="small" color="error" variant="tonal" @click="reject(item)">Từ chối</v-btn>
              <v-btn v-if="item.contractId" size="small" color="secondary" :to="`/contracts/${item.id}`">Hợp đồng</v-btn>
            </div>
          </template>
        </v-data-table>
      </div>
    </div>
  </section>
</template>
