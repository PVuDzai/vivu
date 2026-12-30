<script setup>
import { ref, computed, onMounted, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import FullCalendar from '@fullcalendar/vue3'
import breezyThemePlugin from '@fullcalendar/vue3/themes/breezy'
import dayGridPlugin from '@fullcalendar/vue3/daygrid'
import listPlugin from '@fullcalendar/vue3/list'
import viLocale from '@fullcalendar/vue3/locales/vi'
import '@fullcalendar/vue3/skeleton.css'
import '@fullcalendar/vue3/themes/breezy/theme.css'
import '@fullcalendar/vue3/themes/breezy/palettes/emerald.css'
import { vehicleApi, bookingApi } from '../api'
import { resolveMediaUrl } from '../api/axios'
import { useAuthStore } from '../stores/auth'
import { useVehicleFilterStore } from '../stores/vehicleFilter'
import { formatVnd, formatDateOnly } from '../utils/format'

const route = useRoute()
const router = useRouter()
const auth = useAuthStore()
const filterStore = useVehicleFilterStore()

const vehicle = ref(null)
const busyRanges = ref([])
const loading = ref(true)
const errorMessage = ref('')

const startTime = ref(filterStore.startTime || defaultLocal(1, 9))
const endTime = ref(filterStore.endTime || defaultLocal(3, 9))
const quote = ref(null)
const quoteLoading = ref(false)
const bookingLoading = ref(false)
const bookingFeedback = ref({ type: '', text: '' })

function defaultLocal(daysAhead, hour) {
  const d = new Date()
  d.setDate(d.getDate() + daysAhead)
  d.setHours(hour, 0, 0, 0)
  const pad = (n) => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:00`
}

function getBusyMeta(type) {
  if (type === 'Booking') return { cls: 'booking', icon: 'mdi-car-key', label: 'Đã có khách thuê' }
  if (type === 'Maintenance') return { cls: 'maint', icon: 'mdi-wrench', label: 'Đang bảo dưỡng' }
  return { cls: 'block', icon: 'mdi-calendar-lock', label: 'Chủ xe khóa bận' }
}

function formatShortTime(iso) {
  if (!iso) return ''
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return ''
  return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', hour12: false })
}

const detailCalendarRef = ref(null)
const currentCalView = ref('dayGridMonth')

function switchCalView(viewName) {
  currentCalView.value = viewName
  detailCalendarRef.value?.getApi()?.changeView(viewName)
}

const calendarOptions = computed(() => ({
  plugins: [breezyThemePlugin, dayGridPlugin, listPlugin],
  initialView: currentCalView.value,
  locale: viLocale,
  firstDay: 1,
  height: 'auto',
  eventDisplay: 'block',
  dayMaxEvents: 3,
  moreLinkText: (n) => `+${n} lịch nữa`,
  noEventsText: 'Xe đang trống lịch trong tháng này.',
  buttonText: { today: 'Hôm nay' },
  headerToolbar: { left: 'prev,next today', center: 'title', right: '' },
  datesSet: (info) => {
    currentCalView.value = info.view.type
  },
  events: busyRanges.value.map((r, idx) => {
    const meta = getBusyMeta(r.type)
    return {
      id: String(idx),
      title: r.title || meta.label,
      start: r.startTime,
      end: r.endTime,
      classNames: ['vv-fc-event', `vv-fc-event--${meta.cls}`],
      extendedProps: { type: r.type },
    }
  }),
}))

async function loadData() {
  loading.value = true
  errorMessage.value = ''
  try {
    const id = Number(route.params.id)
    const [detailRes, availRes] = await Promise.all([
      vehicleApi.getDetail(id),
      vehicleApi.getAvailability(id),
    ])
    vehicle.value = detailRes.data
    busyRanges.value = availRes.data || []
    await fetchQuote()
  } catch (err) {
    errorMessage.value = err.response?.data?.message || 'Không tìm thấy thông tin xe.'
  } finally {
    loading.value = false
  }
}

async function fetchQuote() {
  if (!vehicle.value || !startTime.value || !endTime.value) return
  if (new Date(endTime.value) <= new Date(startTime.value)) {
    quote.value = null
    return
  }
  quoteLoading.value = true
  try {
    const { data } = await bookingApi.pricePreview({
      vehicleId: vehicle.value.id,
      startTime: new Date(startTime.value).toISOString(),
      endTime: new Date(endTime.value).toISOString(),
    })
    quote.value = data
  } catch {
    quote.value = null
  } finally {
    quoteLoading.value = false
  }
}

async function submitBooking() {
  if (!auth.isAuthenticated) {
    router.push({ name: 'login', query: { redirect: route.fullPath } })
    return
  }
  bookingLoading.value = true
  bookingFeedback.value = { type: '', text: '' }
  try {
    const { data } = await bookingApi.create({
      vehicleId: vehicle.value.id,
      startTime: new Date(startTime.value).toISOString(),
      endTime: new Date(endTime.value).toISOString(),
    })
    bookingFeedback.value = {
      type: 'success',
      text: `Đặt xe thành công (Mã đơn ${data.bookingCode}). Đang chuyển sang trang Chuyến đi của tôi...`,
    }
    setTimeout(() => router.push('/my-trips'), 1200)
  } catch (err) {
    bookingFeedback.value = {
      type: 'error',
      text: err.response?.data?.message || 'Không thể đặt xe. Vui lòng kiểm tra lại.',
    }
  } finally {
    bookingLoading.value = false
  }
}

watch([startTime, endTime], () => fetchQuote())
onMounted(() => loadData())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div v-if="loading">
        <v-skeleton-loader type="image, article" color="secondary" rounded="xl" />
      </div>

      <v-alert v-else-if="errorMessage" type="error" rounded="xl">
        {{ errorMessage }}
      </v-alert>

      <v-row v-else-if="vehicle" align="start">
        <v-col cols="12" lg="7">
          <figure class="vv-photo-slot mb-6">
            <img
              :src="resolveMediaUrl(vehicle.images?.[0]?.imageUrl) || 'https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=1200'"
              :alt="`${vehicle.brand} ${vehicle.model}`"
            />
          </figure>

          <div class="d-flex flex-wrap align-center justify-space-between ga-3 mb-3">
            <h1 class="vv-section-head" style="margin-bottom: 0;">
              {{ vehicle.brand }} {{ vehicle.model }} {{ vehicle.year }}
            </h1>
            <span class="vv-chip" style="font-size: var(--text-sm);">{{ vehicle.licensePlate }}</span>
          </div>

          <div class="vv-spec-list mb-6">
            <span class="vv-chip">{{ vehicle.bodyType }}</span>
            <span class="vv-chip">{{ vehicle.seats }} chỗ</span>
            <span class="vv-chip">{{ vehicle.transmission === 'Auto' ? 'Số tự động' : 'Số sàn' }}</span>
            <span class="vv-chip">{{ vehicle.pickupAddress || vehicle.locationCity }}</span>
            <span class="vv-chip">ODO {{ vehicle.currentOdoKm.toLocaleString('vi-VN') }} km</span>
          </div>

          <div class="vv-tile mb-6">
            <h2 style="font-size: var(--text-title); margin-bottom: var(--space-sm);">Thông tin xe và chủ xe</h2>
            <p style="color: var(--color-muted); margin-bottom: var(--space-md);">
              {{ vehicle.description || 'Xe gia đình sạch sẽ, bảo dưỡng định kỳ đầy đủ.' }}
            </p>
            <div class="vv-rows">
              <div class="vv-row" style="padding-block: var(--space-sm);">
                <strong>Chủ xe</strong>
                <span>{{ vehicle.ownerName }} ({{ vehicle.ownerPhone || 'Liên hệ sau khi đặt' }})</span>
              </div>
              <div class="vv-row" style="padding-block: var(--space-sm);">
                <strong>Chu kỳ bảo dưỡng</strong>
                <span>Mỗi {{ vehicle.maintenanceIntervalKm.toLocaleString('vi-VN') }} km (lần gần nhất: {{ vehicle.lastMaintenanceOdoKm.toLocaleString('vi-VN') }} km)</span>
              </div>
              <div class="vv-row" style="padding-block: var(--space-sm);">
                <strong>Hạn đăng kiểm</strong>
                <span>{{ formatDateOnly(vehicle.nextInspectionDate) }}</span>
              </div>
            </div>
          </div>

          <!-- Availability Calendar -->
          <div class="vv-card-surface mb-6">
            <div class="d-flex flex-wrap align-center justify-space-between ga-3 mb-3">
              <h2 style="font-size: var(--text-title); color: var(--color-card-ink);">Lịch bận và bảo dưỡng của xe</h2>
              <div class="vv-view-switch" role="group" aria-label="Chế độ xem lịch xe">
                <button
                  type="button"
                  class="vv-view-switch__btn"
                  :aria-pressed="currentCalView === 'dayGridMonth'"
                  @click="switchCalView('dayGridMonth')"
                >
                  <v-icon icon="mdi-calendar-month" size="16" aria-hidden="true" />
                  Lịch tháng
                </button>
                <button
                  type="button"
                  class="vv-view-switch__btn"
                  :aria-pressed="currentCalView === 'listMonth'"
                  @click="switchCalView('listMonth')"
                >
                  <v-icon icon="mdi-format-list-bulleted" size="16" aria-hidden="true" />
                  Danh sách
                </button>
              </div>
            </div>
            <div class="d-flex flex-wrap ga-2 mb-3">
              <span class="vv-cat-badge vv-cat-badge--booking">
                <v-icon icon="mdi-car-key" size="14" aria-hidden="true" />
                Đơn thuê xe
              </span>
              <span class="vv-cat-badge vv-cat-badge--maint">
                <v-icon icon="mdi-wrench" size="14" aria-hidden="true" />
                Bảo dưỡng
              </span>
              <span class="vv-cat-badge vv-cat-badge--block">
                <v-icon icon="mdi-calendar-lock" size="14" aria-hidden="true" />
                Khóa cá nhân
              </span>
            </div>
            <div class="vv-calendar-host">
              <FullCalendar ref="detailCalendarRef" :options="calendarOptions">
                <template #eventContent="arg">
                  <div v-if="arg.view.type.startsWith('list')" class="vv-fc-list-row">
                    <span class="vv-cat-badge" :class="`vv-cat-badge--${getBusyMeta(arg.event.extendedProps.type).cls}`">
                      <v-icon :icon="getBusyMeta(arg.event.extendedProps.type).icon" size="14" aria-hidden="true" />
                      {{ getBusyMeta(arg.event.extendedProps.type).label }}
                    </span>
                    <span class="vv-fc-list-title">{{ arg.event.title }}</span>
                  </div>
                  <div
                    v-else
                    class="vv-fc-pill"
                    :class="`vv-fc-pill--${getBusyMeta(arg.event.extendedProps.type).cls}`"
                    :title="arg.event.title"
                  >
                    <v-icon :icon="getBusyMeta(arg.event.extendedProps.type).icon" size="13" aria-hidden="true" />
                    <span v-if="!arg.view.type.startsWith('dayGrid')" class="vv-fc-pill__time">
                      {{ formatShortTime(arg.event.start) }}
                    </span>
                    <span class="vv-fc-pill__title">{{ arg.event.title }}</span>
                  </div>
                </template>
              </FullCalendar>
            </div>
          </div>

          <!-- Reviews -->
          <div class="vv-tile">
            <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">
              Đánh giá chuyến đi ({{ vehicle.reviewCount }})
            </h2>
            <p v-if="!vehicle.reviews?.length" style="color: var(--color-muted);">
              Chưa có đánh giá nào cho xe này.
            </p>
            <div v-else class="vv-rows">
              <div v-for="r in vehicle.reviews" :key="r.id" class="vv-row" style="padding-block: var(--space-sm);">
                <div>
                  <strong>{{ r.renterName }}</strong>
                  <div class="d-flex align-center ga-1 mt-1">
                    <v-icon v-for="s in r.rating" :key="s" icon="mdi-star" size="16" color="primary" aria-hidden="true" />
                  </div>
                </div>
                <p style="color: var(--color-muted);">{{ r.comment || 'Chuyến đi hài lòng.' }}</p>
              </div>
            </div>
          </div>
        </v-col>

        <!-- Sticky Booking & Price Preview Card -->
        <v-col cols="12" lg="5">
          <div class="vv-card-surface" style="position: sticky; top: 92px;">
            <div class="d-flex align-baseline justify-space-between mb-4">
              <div>
                <span style="font-family: var(--font-display); font-weight: 800; font-size: 2rem;">
                  {{ formatVnd(vehicle.pricePerDay) }}
                </span>
                <span style="color: var(--color-card-muted);"> / ngày thường</span>
              </div>
              <span v-if="vehicle.weekendPrice" style="font-size: var(--text-sm); font-weight: 700; color: var(--color-card-muted);">
                Cuối tuần: {{ formatVnd(vehicle.weekendPrice) }}
              </span>
            </div>

            <v-text-field v-model="startTime" label="Thời gian nhận xe" type="datetime-local" class="mb-3" hide-details="auto" />
            <v-text-field v-model="endTime" label="Thời gian trả xe" type="datetime-local" class="mb-4" hide-details="auto" />

            <v-progress-linear v-if="quoteLoading" indeterminate color="secondary" class="mb-3" />

            <div v-if="quote" class="mb-4">
              <v-alert v-if="!quote.isAvailable" type="error" variant="tonal" rounded="lg" class="mb-3">
                {{ quote.conflictReason }}
              </v-alert>
              <v-alert v-else type="success" variant="tonal" rounded="lg" class="mb-3">
                Xe đang trống lịch trong khung giờ bạn chọn ({{ quote.totalDays }} ngày).
              </v-alert>

              <div class="d-flex justify-space-between py-1">
                <span>Tiền thuê ({{ quote.weekdayDays }} ngày thường, {{ quote.weekendDays }} cuối tuần)</span>
                <strong>{{ formatVnd(quote.baseAmount) }}</strong>
              </div>
              <div class="d-flex justify-space-between py-1">
                <span>Phí dịch vụ nền tảng Vi Vu (10%)</span>
                <strong>{{ formatVnd(quote.platformFee) }}</strong>
              </div>
              <v-divider class="my-2" />
              <div class="d-flex justify-space-between py-1" style="font-size: 1.125rem;">
                <strong>Tổng cộng</strong>
                <strong>{{ formatVnd(quote.totalAmount) }}</strong>
              </div>
              <div class="d-flex justify-space-between py-1" style="color: var(--color-card-muted); font-size: var(--text-sm);">
                <span>Tiền cọc giữ chỗ sau khi chủ xe duyệt (30%)</span>
                <strong>{{ formatVnd(quote.depositAmount) }}</strong>
              </div>
            </div>

            <v-alert v-if="bookingFeedback.text" :type="bookingFeedback.type" variant="tonal" rounded="lg" class="mb-4">
              {{ bookingFeedback.text }}
            </v-alert>

            <button
              type="button"
              class="vv-btn vv-btn--primary"
              style="width: 100%;"
              :disabled="bookingLoading || !quote || !quote.isAvailable"
              :aria-busy="bookingLoading"
              @click="submitBooking"
            >
              {{ bookingLoading ? 'Đang gửi yêu cầu...' : (auth.isAuthenticated ? 'Gửi yêu cầu đặt xe' : 'Đăng nhập để đặt xe') }}
            </button>

            <p v-if="auth.isAuthenticated && !auth.isKycVerified" style="font-size: var(--text-xs); color: var(--color-error); margin-top: var(--space-sm);">
              Lưu ý: Tài khoản cần được duyệt CCCD và GPLX tại mục Hồ sơ trước khi đặt xe.
            </p>
          </div>
        </v-col>
      </v-row>
    </div>
  </section>
</template>
