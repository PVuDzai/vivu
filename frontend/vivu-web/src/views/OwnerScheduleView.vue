<script setup>
import { ref, computed, onMounted } from 'vue'
import FullCalendar from '@fullcalendar/vue3'
import breezyThemePlugin from '@fullcalendar/vue3/themes/breezy'
import dayGridPlugin from '@fullcalendar/vue3/daygrid'
import timeGridPlugin from '@fullcalendar/vue3/timegrid'
import viLocale from '@fullcalendar/vue3/locales/vi'
import '@fullcalendar/vue3/skeleton.css'
import '@fullcalendar/vue3/themes/breezy/theme.css'
import '@fullcalendar/vue3/themes/breezy/palettes/emerald.css'
import { bookingApi, vehicleApi } from '../api'

const events = ref([])
const vehicles = ref([])
const selectedVehicleId = ref(null)
const loading = ref(true)

const calendarOptions = computed(() => ({
  plugins: [breezyThemePlugin, dayGridPlugin, timeGridPlugin],
  initialView: 'dayGridMonth',
  locale: viLocale,
  height: 'auto',
  headerToolbar: {
    left: 'prev,next today',
    center: 'title',
    right: 'dayGridMonth,timeGridWeek',
  },
  events: events.value.map((e) => ({
    id: e.id,
    title: e.title,
    start: e.start,
    end: e.end,
    backgroundColor:
      e.category === 'Booking' ? '#16794E' : e.category === 'Maintenance' ? '#D97706' : '#475569',
    borderColor: 'transparent',
  })),
}))

async function loadSchedule() {
  loading.value = true
  try {
    const [vehRes, schedRes] = await Promise.all([
      vehicleApi.getOwnerVehicles(),
      bookingApi.getOwnerSchedule(selectedVehicleId.value ? { vehicleId: selectedVehicleId.value } : {}),
    ])
    vehicles.value = vehRes.data || []
    events.value = schedRes.data || []
  } finally {
    loading.value = false
  }
}

onMounted(() => loadSchedule())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Lịch trình tổng thể đội xe</h1>
          <p style="color: var(--color-muted);">
            Quản lý đồng thời đơn thuê, lịch khóa bận cá nhân và lịch bảo dưỡng trên một bảng lịch duy nhất.
          </p>
        </div>
        <div class="d-flex flex-wrap ga-3 align-center">
          <router-link to="/owner/maintenance" class="vv-btn">Lập lịch bảo dưỡng</router-link>
          <router-link to="/owner/bookings" class="vv-btn vv-btn--primary">Duyệt đơn đặt xe</router-link>
        </div>
      </div>

      <div class="vv-card-surface">
        <div class="d-flex flex-wrap align-center justify-space-between ga-4 mb-4">
          <div style="min-width: 260px;">
            <v-select
              v-model="selectedVehicleId"
              :items="[{ title: 'Tất cả xe của tôi', value: null }, ...vehicles.map(v => ({ title: `${v.brand} ${v.model} (${v.licensePlate})`, value: v.id }))]"
              label="Lọc theo xe"
              hide-details
              @update:model-value="loadSchedule"
            />
          </div>
          <div class="d-flex flex-wrap ga-2">
            <v-chip color="success" variant="flat">Đơn thuê xe</v-chip>
            <v-chip color="warning" variant="flat">Lịch bảo dưỡng</v-chip>
            <v-chip color="grey-darken-1" variant="flat">Lịch khóa cá nhân</v-chip>
          </div>
        </div>

        <v-progress-linear v-if="loading" indeterminate color="secondary" class="mb-4" />
        <FullCalendar :options="calendarOptions" />
      </div>
    </div>
  </section>
</template>
