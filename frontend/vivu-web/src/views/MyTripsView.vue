<script setup>
import { ref, onMounted } from 'vue'
import { bookingApi, reviewApi } from '../api'
import { BOOKING_STATUS_MAP, formatVnd, formatDateTime } from '../utils/format'

const bookings = ref([])
const loading = ref(true)
const feedback = ref({ type: '', text: '' })

const reviewDialog = ref(false)
const reviewForm = ref({ bookingId: null, vehicleName: '', rating: 5, comment: '' })
const submitting = ref(false)

async function loadBookings() {
  loading.value = true
  try {
    const { data } = await bookingApi.getMyBookings()
    bookings.value = data || []
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Không thể tải danh sách chuyến đi.' }
  } finally {
    loading.value = false
  }
}

async function payDeposit(booking) {
  feedback.value = { type: '', text: '' }
  try {
    const { data } = await bookingApi.payDeposit(booking.id, 'Mock')
    feedback.value = { type: 'success', text: data.message }
    await loadBookings()
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Thanh toán cọc thất bại.' }
  }
}

async function cancelBooking(booking) {
  if (!window.confirm(`Bạn chắc chắn muốn hủy đơn ${booking.bookingCode}?`)) return
  try {
    await bookingApi.cancel(booking.id, 'Người thuê chủ động hủy đơn')
    feedback.value = { type: 'success', text: `Đã hủy đơn ${booking.bookingCode}.` }
    await loadBookings()
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Không thể hủy đơn.' }
  }
}

function openReview(booking) {
  reviewForm.value = { bookingId: booking.id, vehicleName: booking.vehicleName, rating: 5, comment: '' }
  reviewDialog.value = true
}

async function submitReview() {
  submitting.value = true
  try {
    await reviewApi.create({
      bookingId: reviewForm.value.bookingId,
      rating: reviewForm.value.rating,
      comment: reviewForm.value.comment,
    })
    reviewDialog.value = false
    feedback.value = { type: 'success', text: 'Cảm ơn bạn đã gửi đánh giá chuyến đi.' }
    await loadBookings()
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Gửi đánh giá thất bại.' }
  } finally {
    submitting.value = false
  }
}

onMounted(() => loadBookings())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Chuyến đi của tôi</h1>
          <p style="color: var(--color-muted);">
            Theo dõi trạng thái đơn đặt xe, thanh toán cọc giữ chỗ và quản lý hợp đồng thuê.
          </p>
        </div>
        <router-link to="/vehicles" class="vv-btn vv-btn--primary">Đặt thêm xe</router-link>
      </div>

      <v-alert v-if="feedback.text" :type="feedback.type" rounded="xl" class="mb-6">
        {{ feedback.text }}
      </v-alert>

      <div v-if="loading" class="d-flex flex-column ga-4">
        <v-skeleton-loader v-for="i in 3" :key="i" type="list-item-three-line" color="secondary" rounded="xl" />
      </div>

      <div v-else-if="!bookings.length" class="vv-tile text-center" style="padding: var(--space-2xl);">
        <h2 style="font-size: var(--text-title); margin-bottom: var(--space-xs);">Bạn chưa có chuyến đi nào</h2>
        <p style="color: var(--color-muted); margin-bottom: var(--space-md);">
          Hãy chọn một chiếc xe phù hợp lịch trình và gửi yêu cầu đặt xe đầu tiên.
        </p>
        <router-link to="/vehicles" class="vv-btn vv-btn--primary">Tìm xe trống ngay</router-link>
      </div>

      <div v-else class="d-flex flex-column ga-4">
        <div v-for="b in bookings" :key="b.id" class="vv-card-surface">
          <div class="d-flex flex-wrap align-center justify-space-between ga-3 mb-3">
            <div>
              <strong style="font-family: var(--font-display); font-size: 1.35rem;">{{ b.vehicleName }}</strong>
              <p style="font-size: var(--text-sm); color: var(--color-card-muted);">
                Mã đơn {{ b.bookingCode }} | Biển số {{ b.licensePlate }} | Chủ xe {{ b.ownerName }}
              </p>
            </div>
            <v-chip :color="BOOKING_STATUS_MAP[b.status]?.color || 'grey'" variant="flat">
              {{ BOOKING_STATUS_MAP[b.status]?.label || b.status }}
            </v-chip>
          </div>

          <v-row dense class="mb-3">
            <v-col cols="12" sm="4">
              <div style="font-size: var(--text-xs); color: var(--color-card-muted);">Nhận xe</div>
              <strong>{{ formatDateTime(b.startTime) }}</strong>
            </v-col>
            <v-col cols="12" sm="4">
              <div style="font-size: var(--text-xs); color: var(--color-card-muted);">Trả xe</div>
              <strong>{{ formatDateTime(b.endTime) }}</strong>
            </v-col>
            <v-col cols="12" sm="4">
              <div style="font-size: var(--text-xs); color: var(--color-card-muted);">Tổng tiền / Tiền cọc</div>
              <strong>{{ formatVnd(b.totalAmount) }} / Cọc {{ formatVnd(b.depositAmount) }}</strong>
            </v-col>
          </v-row>

          <p v-if="b.status === 'Approved' && b.holdExpiresAt" style="font-size: var(--text-sm); color: var(--color-warning); font-weight: 700; margin-bottom: var(--space-sm);">
            Hạn giữ chỗ thanh toán cọc đến: {{ formatDateTime(b.holdExpiresAt) }}
          </p>
          <p v-if="b.cancelReason" style="font-size: var(--text-sm); color: var(--color-error); margin-bottom: var(--space-sm);">
            Lý do hủy: {{ b.cancelReason }}
          </p>

          <div class="d-flex flex-wrap ga-3 mt-2">
            <button
              v-if="b.status === 'Approved'"
              type="button"
              class="vv-btn vv-btn--primary"
              @click="payDeposit(b)"
            >
              Thanh toán cọc giả lập ({{ formatVnd(b.depositAmount) }})
            </button>

            <router-link
              v-if="b.contractId"
              :to="`/contracts/${b.id}`"
              class="vv-btn vv-btn--on-card"
            >
              Xem và ký hợp đồng
            </router-link>

            <button
              v-if="b.status === 'Completed' && !b.hasReview"
              type="button"
              class="vv-btn vv-btn--primary"
              @click="openReview(b)"
            >
              Đánh giá chuyến đi
            </button>

            <button
              v-if="['Pending', 'Approved', 'Confirmed'].includes(b.status)"
              type="button"
              class="vv-btn vv-btn--on-card"
              @click="cancelBooking(b)"
            >
              Hủy đơn
            </button>
          </div>
        </div>
      </div>

      <v-dialog v-model="reviewDialog" max-width="480">
        <v-card color="surface" rounded="xl" class="pa-6">
          <h2 style="font-size: var(--text-title); margin-bottom: var(--space-xs);">Đánh giá {{ reviewForm.vehicleName }}</h2>
          <v-rating v-model="reviewForm.rating" color="warning" active-color="warning" class="mb-3" />
          <v-textarea v-model="reviewForm.comment" label="Nhận xét về chất lượng xe và chủ xe" rows="3" hide-details="auto" class="mb-4" />
          <div class="d-flex justify-end ga-2">
            <button type="button" class="vv-btn vv-btn--on-card" @click="reviewDialog = false">Đóng</button>
            <button type="button" class="vv-btn vv-btn--primary" :disabled="submitting" @click="submitReview">
              Gửi đánh giá
            </button>
          </div>
        </v-card>
      </v-dialog>
    </div>
  </section>
</template>
