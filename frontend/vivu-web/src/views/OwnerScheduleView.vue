<script setup>
import { ref, computed, onMounted } from 'vue'
import FullCalendar from '@fullcalendar/vue3'
import breezyThemePlugin from '@fullcalendar/vue3/themes/breezy'
import dayGridPlugin from '@fullcalendar/vue3/daygrid'
import timeGridPlugin from '@fullcalendar/vue3/timegrid'
import listPlugin from '@fullcalendar/vue3/list'
import viLocale from '@fullcalendar/vue3/locales/vi'
import '@fullcalendar/vue3/skeleton.css'
import '@fullcalendar/vue3/themes/breezy/theme.css'
import '@fullcalendar/vue3/themes/breezy/palettes/emerald.css'
import { bookingApi, vehicleApi } from '../api'
import { formatDateTime, formatVnd, BOOKING_STATUS_MAP, MAINT_STATUS_MAP } from '../utils/format'

const calendarRef = ref(null)
const events = ref([])
const vehicles = ref([])
const selectedVehicleId = ref(null)
const activeCategory = ref('All')
const currentView = ref('dayGridMonth')
const agendaScope = ref('upcoming')
const selectedEventId = ref(null)
const loading = ref(true)
const errorMessage = ref('')
const feedback = ref({ type: '', text: '' })
const deletingBlock = ref(false)

const blockDialog = ref(false)
const blockSaving = ref(false)
const blockError = ref('')
const blockForm = ref({
  vehicleId: null,
  startTime: defaultLocal(1, 8),
  endTime: defaultLocal(2, 18),
  reason: '',
})

function defaultLocal(daysAhead, hour) {
  const d = new Date()
  d.setDate(d.getDate() + daysAhead)
  d.setHours(hour, 0, 0, 0)
  const pad = (n) => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:00`
}

const categoryMeta = {
  Booking: {
    label: 'Đơn thuê xe',
    shortLabel: 'Đơn thuê',
    icon: 'mdi-car-key',
    cls: 'booking',
  },
  Maintenance: {
    label: 'Bảo dưỡng',
    shortLabel: 'Bảo dưỡng',
    icon: 'mdi-wrench',
    cls: 'maint',
  },
  Block: {
    label: 'Khóa cá nhân',
    shortLabel: 'Khóa bận',
    icon: 'mdi-calendar-lock',
    cls: 'block',
  },
}

function getCatMeta(category) {
  return categoryMeta[category] || categoryMeta.Block
}

const categoryCounts = computed(() => {
  const counts = { All: events.value.length, Booking: 0, Maintenance: 0, Block: 0 }
  for (const e of events.value) {
    if (e.category === 'Booking') counts.Booking += 1
    else if (e.category === 'Maintenance') counts.Maintenance += 1
    else counts.Block += 1
  }
  return counts
})

const filteredEvents = computed(() => {
  if (activeCategory.value === 'All') return events.value
  return events.value.filter((e) => e.category === activeCategory.value)
})

const selectedEvent = computed(() => {
  if (!filteredEvents.value.length) return null
  return (
    filteredEvents.value.find((e) => e.id === selectedEventId.value) ||
    filteredEvents.value[0]
  )
})

const upcomingEvents = computed(() => {
  const now = new Date()
  return filteredEvents.value.filter((e) => new Date(e.end) >= now)
})

const agendaEvents = computed(() => {
  if (agendaScope.value === 'upcoming') return upcomingEvents.value
  return [...filteredEvents.value].sort((a, b) => new Date(b.start) - new Date(a.start))
})

function formatShortTime(iso) {
  if (!iso) return ''
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return ''
  return d.toLocaleTimeString('vi-VN', { hour: '2-digit', minute: '2-digit', hour12: false })
}

function formatDayNumber(iso) {
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return '--'
  return String(d.getDate()).padStart(2, '0')
}

function formatShortMonth(iso) {
  const d = new Date(iso)
  if (Number.isNaN(d.getTime())) return ''
  return `Th${d.getMonth() + 1}`
}

function formatRangeCompact(start, end) {
  const s = new Date(start)
  const e = new Date(end)
  if (Number.isNaN(s.getTime()) || Number.isNaN(e.getTime())) return ''
  const fmt = (d) =>
    `${String(d.getHours()).padStart(2, '0')}:${String(d.getMinutes()).padStart(2, '0')} ${String(d.getDate()).padStart(2, '0')}/${String(d.getMonth() + 1).padStart(2, '0')}`
  return `${fmt(s)} - ${fmt(e)}`
}

function getStatusDisplay(ev) {
  if (!ev) return { label: '', color: 'grey' }
  if (ev.category === 'Booking') {
    return BOOKING_STATUS_MAP[ev.status] || { label: ev.status, color: 'secondary' }
  }
  if (ev.category === 'Maintenance') {
    return MAINT_STATUS_MAP[ev.status] || { label: ev.status, color: 'warning' }
  }
  return { label: 'Đang khóa lịch', color: 'grey-darken-1' }
}

const calendarOptions = computed(() => ({
  plugins: [breezyThemePlugin, dayGridPlugin, timeGridPlugin, listPlugin],
  initialView: currentView.value,
  locale: viLocale,
  firstDay: 1,
  height: 'auto',
  eventDisplay: 'block',
  dayMaxEvents: 3,
  moreLinkText: (n) => `+${n} lịch nữa`,
  noEventsText: 'Không có lịch trình nào trong khoảng thời gian này.',
  buttonText: {
    today: 'Hôm nay',
    month: 'Tháng',
    week: 'Tuần',
    list: 'Danh sách',
  },
  headerToolbar: {
    left: 'prev,next today',
    center: 'title',
    right: '',
  },
  datesSet: (info) => {
    currentView.value = info.view.type
  },
  eventClick: (info) => {
    selectedEventId.value = info.event.id
  },
  events: filteredEvents.value.map((e) => {
    const meta = getCatMeta(e.category)
    const classes = ['vv-fc-event', `vv-fc-event--${meta.cls}`]
    if (selectedEvent.value?.id === e.id) {
      classes.push('vv-fc-event--selected')
    }
    return {
      id: e.id,
      title: e.shortTitle || e.title,
      start: e.start,
      end: e.end,
      classNames: classes,
      extendedProps: { raw: e },
    }
  }),
}))

function switchView(viewName) {
  currentView.value = viewName
  calendarRef.value?.getApi()?.changeView(viewName)
}

function selectAndFocusEvent(ev) {
  selectedEventId.value = ev.id
  if (ev.start) {
    calendarRef.value?.getApi()?.gotoDate(ev.start)
  }
}

function selectCategory(cat) {
  activeCategory.value = cat
  if (selectedEventId.value && !filteredEvents.value.some((e) => e.id === selectedEventId.value)) {
    pickDefaultEvent()
  }
}

function pickDefaultEvent(shouldJumpCalendar = false) {
  const now = new Date()
  const nextUpcoming = filteredEvents.value.find((e) => new Date(e.end) >= now)
  if (nextUpcoming) {
    selectedEventId.value = nextUpcoming.id
    agendaScope.value = 'upcoming'
    if (shouldJumpCalendar && nextUpcoming.start) {
      calendarRef.value?.getApi()?.gotoDate(nextUpcoming.start)
    }
  } else if (filteredEvents.value.length) {
    const latest = filteredEvents.value[filteredEvents.value.length - 1]
    selectedEventId.value = latest.id
    agendaScope.value = 'all'
    if (shouldJumpCalendar && latest.start) {
      calendarRef.value?.getApi()?.gotoDate(latest.start)
    }
  } else {
    selectedEventId.value = null
  }
}

async function loadSchedule(preserveSelectionId = null) {
  loading.value = true
  errorMessage.value = ''
  try {
    const [vehRes, schedRes] = await Promise.all([
      vehicleApi.getOwnerVehicles(),
      bookingApi.getOwnerSchedule(selectedVehicleId.value ? { vehicleId: selectedVehicleId.value } : {}),
    ])
    vehicles.value = vehRes.data || []
    events.value = schedRes.data || []
    if (preserveSelectionId && events.value.some((e) => e.id === preserveSelectionId)) {
      selectedEventId.value = preserveSelectionId
    } else if (!selectedEventId.value || !events.value.some((e) => e.id === selectedEventId.value)) {
      pickDefaultEvent(true)
    }
  } catch (err) {
    errorMessage.value = err.response?.data?.message || 'Không thể tải dữ liệu lịch trình. Vui lòng thử lại.'
  } finally {
    loading.value = false
  }
}

function openQuickBlock() {
  blockError.value = ''
  blockForm.value = {
    vehicleId: selectedVehicleId.value || vehicles.value[0]?.id || null,
    startTime: defaultLocal(1, 8),
    endTime: defaultLocal(2, 18),
    reason: '',
  }
  blockDialog.value = true
}

async function saveQuickBlock() {
  blockError.value = ''
  if (!blockForm.value.vehicleId) {
    blockError.value = 'Vui lòng chọn xe cần khóa lịch.'
    return
  }
  if (!blockForm.value.startTime || !blockForm.value.endTime) {
    blockError.value = 'Vui lòng chọn đầy đủ thời gian bắt đầu và kết thúc.'
    return
  }
  if (new Date(blockForm.value.endTime) <= new Date(blockForm.value.startTime)) {
    blockError.value = 'Thời gian kết thúc phải sau thời gian bắt đầu.'
    return
  }
  blockSaving.value = true
  try {
    const { data } = await vehicleApi.addBlock(blockForm.value.vehicleId, {
      startTime: new Date(blockForm.value.startTime).toISOString(),
      endTime: new Date(blockForm.value.endTime).toISOString(),
      reason: blockForm.value.reason.trim() || 'Lịch bận cá nhân',
    })
    blockDialog.value = false
    feedback.value = { type: 'success', text: 'Đã khóa lịch bận cá nhân thành công.' }
    const createdId = data?.id ? `block-${data.id}` : null
    await loadSchedule(createdId)
    if (blockForm.value.startTime) {
      calendarRef.value?.getApi()?.gotoDate(blockForm.value.startTime)
    }
  } catch (err) {
    blockError.value = err.response?.data?.message || 'Không thể khóa lịch trong khung giờ này.'
  } finally {
    blockSaving.value = false
  }
}

async function removeSelectedBlock() {
  if (!selectedEvent.value || selectedEvent.value.category !== 'Block') return
  deletingBlock.value = true
  feedback.value = { type: '', text: '' }
  try {
    await vehicleApi.deleteBlock(selectedEvent.value.entityId)
    feedback.value = { type: 'success', text: 'Đã gỡ lịch khóa cá nhân khỏi bảng lịch.' }
    selectedEventId.value = null
    await loadSchedule()
  } catch (err) {
    feedback.value = {
      type: 'error',
      text: err.response?.data?.message || 'Không thể gỡ lịch khóa này.',
    }
  } finally {
    deletingBlock.value = false
  }
}

onMounted(() => loadSchedule())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Lịch trình đội xe</h1>
          <p style="color: var(--color-muted); max-width: 60ch;">
            Theo dõi rõ từng đơn thuê, lịch bảo dưỡng và lịch khóa cá nhân. Bấm vào bất kỳ mục nào trên lịch để xem chi tiết và thao tác nhanh.
          </p>
        </div>
        <div class="d-flex flex-wrap ga-3 align-center">
          <button type="button" class="vv-btn" :disabled="!vehicles.length" @click="openQuickBlock">
            <v-icon icon="mdi-calendar-lock" size="18" aria-hidden="true" />
            Khóa lịch bận
          </button>
          <router-link to="/owner/maintenance" class="vv-btn">Lập lịch bảo dưỡng</router-link>
          <router-link to="/owner/bookings" class="vv-btn vv-btn--primary">Duyệt đơn đặt xe</router-link>
        </div>
      </div>

      <!-- 4 Live Summary Stat Tiles -->
      <div class="vv-stat-row">
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ categoryCounts.Booking }}</div>
          <div class="vv-stat-item__label">Đơn thuê xe</div>
        </div>
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ categoryCounts.Maintenance }}</div>
          <div class="vv-stat-item__label">Lịch bảo dưỡng</div>
        </div>
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ categoryCounts.Block }}</div>
          <div class="vv-stat-item__label">Lịch khóa cá nhân</div>
        </div>
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ vehicles.length }}</div>
          <div class="vv-stat-item__label">Xe đang quản lý</div>
        </div>
      </div>

      <v-alert
        v-if="feedback.text"
        :type="feedback.type"
        variant="flat"
        rounded="xl"
        closable
        class="mb-4"
        @click:close="feedback.text = ''"
      >
        {{ feedback.text }}
      </v-alert>

      <v-alert v-if="errorMessage" type="error" variant="flat" rounded="xl" class="mb-4">
        {{ errorMessage }}
      </v-alert>

      <!-- Main Raised Squeeze Workbench Card -->
      <div class="vv-card-surface">
        <!-- Toolbar: Vehicle filter + Category filter pills + View mode switcher -->
        <div class="vv-schedule-toolbar">
          <div class="d-flex flex-wrap align-center ga-3" style="flex: 1; min-width: 240px;">
            <div style="min-width: 250px; flex: 0 1 300px;">
              <v-select
                v-model="selectedVehicleId"
                :items="[
                  { title: 'Tất cả xe của tôi', value: null },
                  ...vehicles.map((v) => ({
                    title: `${v.brand} ${v.model} (${v.licensePlate})`,
                    value: v.id,
                  })),
                ]"
                label="Lọc theo xe"
                density="compact"
                hide-details
                @update:model-value="() => loadSchedule()"
              />
            </div>

            <div class="vv-schedule-filters" role="group" aria-label="Lọc theo loại lịch">
              <button
                type="button"
                class="vv-cat-pill vv-cat-pill--all"
                :aria-pressed="activeCategory === 'All'"
                @click="selectCategory('All')"
              >
                Tất cả
                <span class="vv-cat-pill__count">({{ categoryCounts.All }})</span>
              </button>
              <button
                type="button"
                class="vv-cat-pill vv-cat-pill--booking"
                :aria-pressed="activeCategory === 'Booking'"
                @click="selectCategory('Booking')"
              >
                <v-icon icon="mdi-car-key" size="16" aria-hidden="true" />
                Đơn thuê
                <span class="vv-cat-pill__count">({{ categoryCounts.Booking }})</span>
              </button>
              <button
                type="button"
                class="vv-cat-pill vv-cat-pill--maint"
                :aria-pressed="activeCategory === 'Maintenance'"
                @click="selectCategory('Maintenance')"
              >
                <v-icon icon="mdi-wrench" size="16" aria-hidden="true" />
                Bảo dưỡng
                <span class="vv-cat-pill__count">({{ categoryCounts.Maintenance }})</span>
              </button>
              <button
                type="button"
                class="vv-cat-pill vv-cat-pill--block"
                :aria-pressed="activeCategory === 'Block'"
                @click="selectCategory('Block')"
              >
                <v-icon icon="mdi-calendar-lock" size="16" aria-hidden="true" />
                Khóa cá nhân
                <span class="vv-cat-pill__count">({{ categoryCounts.Block }})</span>
              </button>
            </div>
          </div>

          <div class="vv-view-switch" role="group" aria-label="Chế độ xem lịch">
            <button
              type="button"
              class="vv-view-switch__btn"
              :aria-pressed="currentView === 'dayGridMonth'"
              @click="switchView('dayGridMonth')"
            >
              <v-icon icon="mdi-calendar-month" size="16" aria-hidden="true" />
              Lịch tháng
            </button>
            <button
              type="button"
              class="vv-view-switch__btn"
              :aria-pressed="currentView === 'timeGridWeek'"
              @click="switchView('timeGridWeek')"
            >
              <v-icon icon="mdi-calendar-week" size="16" aria-hidden="true" />
              Lịch tuần
            </button>
            <button
              type="button"
              class="vv-view-switch__btn"
              :aria-pressed="currentView === 'listMonth'"
              @click="switchView('listMonth')"
            >
              <v-icon icon="mdi-format-list-bulleted" size="16" aria-hidden="true" />
              Danh sách
            </button>
          </div>
        </div>

        <v-progress-linear v-if="loading" indeterminate color="secondary" class="mb-4" />

        <!-- 2-Column Split Workbench -->
        <div class="vv-schedule-layout">
          <!-- Left: High-Contrast Calendar -->
          <div class="vv-schedule-calendar-pane vv-calendar-host">
            <FullCalendar ref="calendarRef" :options="calendarOptions">
              <template #eventContent="arg">
                <div v-if="arg.view.type.startsWith('list')" class="vv-fc-list-row">
                  <span
                    class="vv-cat-badge"
                    :class="`vv-cat-badge--${getCatMeta(arg.event.extendedProps.raw?.category).cls}`"
                  >
                    <v-icon
                      :icon="getCatMeta(arg.event.extendedProps.raw?.category).icon"
                      size="14"
                      aria-hidden="true"
                    />
                    {{ getCatMeta(arg.event.extendedProps.raw?.category).shortLabel }}
                  </span>
                  <span class="vv-fc-list-title">
                    {{ arg.event.extendedProps.raw?.vehicleName || arg.event.title }}
                    <template v-if="arg.event.extendedProps.raw?.licensePlate">
                      ({{ arg.event.extendedProps.raw.licensePlate }})
                    </template>
                  </span>
                  <span v-if="arg.event.extendedProps.raw?.subtitle" class="vv-fc-list-sub">
                    {{ arg.event.extendedProps.raw.subtitle }}
                  </span>
                </div>
                <div
                  v-else
                  class="vv-fc-pill"
                  :class="`vv-fc-pill--${getCatMeta(arg.event.extendedProps.raw?.category).cls}`"
                  :title="arg.event.extendedProps.raw?.title || arg.event.title"
                >
                  <v-icon
                    :icon="getCatMeta(arg.event.extendedProps.raw?.category).icon"
                    size="13"
                    aria-hidden="true"
                  />
                  <span v-if="!arg.view.type.startsWith('dayGrid')" class="vv-fc-pill__time">
                    {{ formatShortTime(arg.event.start) }}
                  </span>
                  <span class="vv-fc-pill__title">{{ arg.event.title }}</span>
                </div>
              </template>
            </FullCalendar>
          </div>

          <!-- Right: Detail Inspector + Chronological Agenda List -->
          <aside class="vv-schedule-inspector" aria-label="Chi tiết và danh sách lịch trình">
            <!-- Selected Event Detail Panel -->
            <div class="vv-detail-panel">
              <template v-if="selectedEvent">
                <div class="d-flex flex-wrap align-center justify-space-between ga-2 mb-2">
                  <span
                    class="vv-cat-badge"
                    :class="`vv-cat-badge--${getCatMeta(selectedEvent.category).cls}`"
                  >
                    <v-icon :icon="getCatMeta(selectedEvent.category).icon" size="15" aria-hidden="true" />
                    {{ getCatMeta(selectedEvent.category).label }}
                  </span>
                  <v-chip
                    size="small"
                    :color="getStatusDisplay(selectedEvent).color"
                    variant="flat"
                  >
                    {{ getStatusDisplay(selectedEvent).label }}
                  </v-chip>
                </div>

                <h2 style="font-size: 1.25rem; color: var(--color-card-ink); margin-bottom: 2px;">
                  {{ selectedEvent.vehicleName || selectedEvent.title }}
                </h2>
                <p
                  v-if="selectedEvent.licensePlate"
                  style="font-size: var(--text-xs); font-weight: 700; color: var(--color-card-muted);"
                >
                  Biển số: {{ selectedEvent.licensePlate }}
                </p>

                <div class="vv-detail-rows">
                  <div class="vv-detail-row">
                    <span class="vv-detail-row__label">Chi tiết</span>
                    <span class="vv-detail-row__val">{{ selectedEvent.subtitle || selectedEvent.title }}</span>
                  </div>
                  <div class="vv-detail-row">
                    <span class="vv-detail-row__label">Bắt đầu</span>
                    <span class="vv-detail-row__val">{{ formatDateTime(selectedEvent.start) }}</span>
                  </div>
                  <div class="vv-detail-row">
                    <span class="vv-detail-row__label">Kết thúc</span>
                    <span class="vv-detail-row__val">{{ formatDateTime(selectedEvent.end) }}</span>
                  </div>
                  <div v-if="selectedEvent.amount !== null && selectedEvent.amount !== undefined" class="vv-detail-row">
                    <span class="vv-detail-row__label">
                      {{ selectedEvent.category === 'Booking' ? 'Tổng giá trị đơn' : 'Chi phí dự kiến' }}
                    </span>
                    <span class="vv-detail-row__val">{{ formatVnd(selectedEvent.amount) }}</span>
                  </div>
                </div>

                <div class="d-flex flex-wrap ga-2 mt-4">
                  <template v-if="selectedEvent.category === 'Booking'">
                    <router-link
                      v-if="selectedEvent.contractId"
                      :to="`/contracts/${selectedEvent.entityId}`"
                      class="vv-btn vv-btn--on-card"
                      style="min-height: 40px; padding-inline: var(--space-md); font-size: var(--text-sm);"
                    >
                      Mở hợp đồng
                    </router-link>
                    <router-link
                      to="/owner/bookings"
                      class="vv-btn vv-btn--on-card"
                      style="min-height: 40px; padding-inline: var(--space-md); font-size: var(--text-sm);"
                    >
                      Quản lý đơn thuê
                    </router-link>
                  </template>
                  <template v-else-if="selectedEvent.category === 'Maintenance'">
                    <router-link
                      to="/owner/maintenance"
                      class="vv-btn vv-btn--on-card"
                      style="min-height: 40px; padding-inline: var(--space-md); font-size: var(--text-sm);"
                    >
                      Cập nhật bảo dưỡng
                    </router-link>
                  </template>
                  <template v-else-if="selectedEvent.category === 'Block'">
                    <button
                      type="button"
                      class="vv-btn vv-btn--on-card"
                      style="min-height: 40px; padding-inline: var(--space-md); font-size: var(--text-sm);"
                      :disabled="deletingBlock"
                      :aria-busy="deletingBlock"
                      @click="removeSelectedBlock"
                    >
                      {{ deletingBlock ? 'Đang gỡ lịch...' : 'Gỡ lịch khóa này' }}
                    </button>
                  </template>
                </div>
              </template>

              <template v-else>
                <h2 style="font-size: 1.15rem; color: var(--color-card-ink); margin-bottom: var(--space-xs);">
                  Chưa có lịch trình phù hợp
                </h2>
                <p style="font-size: var(--text-sm); color: var(--color-card-muted); margin-bottom: var(--space-sm);">
                  Không tìm thấy lịch nào khớp bộ lọc hiện tại. Bạn có thể chuyển về Tất cả hoặc khóa lịch bận cá nhân ngay.
                </p>
                <button
                  v-if="activeCategory !== 'All'"
                  type="button"
                  class="vv-btn vv-btn--on-card"
                  style="min-height: 40px; padding-inline: var(--space-md); font-size: var(--text-sm);"
                  @click="selectCategory('All')"
                >
                  Hiển thị tất cả lịch
                </button>
              </template>
            </div>

            <!-- Chronological Agenda List -->
            <div>
              <div class="d-flex flex-wrap align-center justify-space-between ga-2 mb-2">
                <h2 style="font-size: 1.125rem; color: var(--color-card-ink);">
                  Danh sách lịch trình ({{ agendaEvents.length }})
                </h2>
                <div class="vv-view-switch" role="group" aria-label="Phạm vi danh sách lịch">
                  <button
                    type="button"
                    class="vv-view-switch__btn"
                    style="min-height: 30px; padding-inline: 10px;"
                    :aria-pressed="agendaScope === 'upcoming'"
                    @click="agendaScope = 'upcoming'"
                  >
                    Sắp tới ({{ upcomingEvents.length }})
                  </button>
                  <button
                    type="button"
                    class="vv-view-switch__btn"
                    style="min-height: 30px; padding-inline: 10px;"
                    :aria-pressed="agendaScope === 'all'"
                    @click="agendaScope = 'all'"
                  >
                    Tất cả ({{ filteredEvents.length }})
                  </button>
                </div>
              </div>

              <div v-if="agendaEvents.length" class="vv-agenda-list">
                <button
                  v-for="ev in agendaEvents"
                  :key="ev.id"
                  type="button"
                  class="vv-agenda-item"
                  :class="{ 'vv-agenda-item--active': selectedEvent?.id === ev.id }"
                  @click="selectAndFocusEvent(ev)"
                >
                  <div class="vv-agenda-date">
                    <span class="vv-agenda-date__day">{{ formatDayNumber(ev.start) }}</span>
                    <span class="vv-agenda-date__mon">{{ formatShortMonth(ev.start) }}</span>
                  </div>
                  <div class="vv-agenda-meta">
                    <div class="vv-agenda-meta__top">
                      <span class="vv-agenda-meta__title">{{ ev.vehicleName || ev.title }}</span>
                      <span
                        class="vv-agenda-tag"
                        :class="`vv-agenda-tag--${getCatMeta(ev.category).cls}`"
                      >
                        {{ getCatMeta(ev.category).shortLabel }}
                      </span>
                    </div>
                    <div class="vv-agenda-meta__sub">{{ ev.subtitle || ev.title }}</div>
                    <div class="vv-agenda-meta__sub" style="font-variant-numeric: lining-nums tabular-nums;">
                      {{ formatRangeCompact(ev.start, ev.end) }}
                    </div>
                  </div>
                </button>
              </div>

              <p
                v-else
                style="font-size: var(--text-sm); color: var(--color-card-muted); padding-block: var(--space-md); border-top: var(--rule-hair) solid var(--color-card-rule);"
              >
                {{ agendaScope === 'upcoming' ? 'Không có lịch sắp tới. Chọn mục Tất cả để xem các chuyến trước đó.' : 'Chưa có dữ liệu lịch trình.' }}
              </p>
            </div>
          </aside>
        </div>
      </div>

      <!-- Quick Personal Block Modal -->
      <v-dialog v-model="blockDialog" max-width="520">
        <v-card rounded="xl" class="pa-6">
          <h2 style="font-size: var(--text-title); color: var(--color-card-ink); margin-bottom: var(--space-xs);">
            Khóa lịch bận cá nhân
          </h2>
          <p style="font-size: var(--text-sm); color: var(--color-card-muted); margin-bottom: var(--space-md);">
            Khung giờ bị khóa sẽ không cho phép khách đặt trùng trên hệ thống Vi Vu.
          </p>

          <v-alert v-if="blockError" type="error" variant="tonal" rounded="lg" class="mb-4">
            {{ blockError }}
          </v-alert>

          <v-select
            v-model="blockForm.vehicleId"
            :items="vehicles.map((v) => ({ title: `${v.brand} ${v.model} (${v.licensePlate})`, value: v.id }))"
            label="Chọn xe"
            class="mb-3"
          />
          <v-text-field
            v-model="blockForm.startTime"
            label="Thời gian bắt đầu"
            type="datetime-local"
            class="mb-3"
          />
          <v-text-field
            v-model="blockForm.endTime"
            label="Thời gian kết thúc"
            type="datetime-local"
            class="mb-3"
          />
          <v-text-field
            v-model="blockForm.reason"
            label="Lý do khóa lịch"
            placeholder="Ví dụ: Gia đình sử dụng cuối tuần"
            class="mb-2"
          />

          <div class="d-flex justify-end ga-3 mt-4">
            <v-btn variant="text" @click="blockDialog = false">Hủy</v-btn>
            <button
              type="button"
              class="vv-btn vv-btn--primary"
              :disabled="blockSaving"
              :aria-busy="blockSaving"
              @click="saveQuickBlock"
            >
              {{ blockSaving ? 'Đang lưu...' : 'Xác nhận khóa lịch' }}
            </button>
          </div>
        </v-card>
      </v-dialog>
    </div>
  </section>
</template>
