<script setup>
import { ref, onMounted } from 'vue'
import { maintenanceApi, vehicleApi } from '../api'
import { MAINT_STATUS_MAP, MAINT_TYPE_LABELS, formatVnd, formatDateTime, formatDateOnly } from '../utils/format'

const records = ref([])
const alerts = ref([])
const vehicles = ref([])
const loading = ref(true)
const feedback = ref({ type: '', text: '' })

const dialog = ref(false)
const editingId = ref(null)
const saving = ref(false)
const form = ref(emptyForm())

function emptyForm() {
  return {
    vehicleId: null,
    type: 'Routine',
    title: '',
    description: '',
    startTime: '',
    endTime: '',
    odoAtMaintenance: 0,
    cost: 0,
    garageName: '',
    status: 'Scheduled',
    newNextInspectionDate: '',
  }
}

const headers = [
  { title: 'Xe', key: 'vehicleName' },
  { title: 'Hạng mục', key: 'title' },
  { title: 'Thời gian khóa lịch', key: 'startTime' },
  { title: 'Mốc ODO', key: 'odoAtMaintenance' },
  { title: 'Chi phí', key: 'cost' },
  { title: 'Trạng thái', key: 'status' },
  { title: 'Thao tác', key: 'actions', sortable: false },
]

async function loadData() {
  loading.value = true
  try {
    const [recRes, alertRes, vehRes] = await Promise.all([
      maintenanceApi.getAll(),
      maintenanceApi.getAlerts(),
      vehicleApi.getOwnerVehicles(),
    ])
    records.value = recRes.data || []
    alerts.value = alertRes.data || []
    vehicles.value = vehRes.data || []
  } finally {
    loading.value = false
  }
}

function openCreate(prefillVehicleId = null) {
  editingId.value = null
  form.value = emptyForm()
  if (prefillVehicleId) {
    form.value.vehicleId = prefillVehicleId
    const v = vehicles.value.find((x) => x.id === prefillVehicleId)
    if (v) {
      form.value.odoAtMaintenance = v.currentOdoKm
      form.value.title = `Bảo dưỡng định kỳ mốc ${v.currentOdoKm.toLocaleString('vi-VN')} km`
    }
  }
  dialog.value = true
}

function openEdit(item) {
  editingId.value = item.id
  form.value = {
    vehicleId: item.vehicleId,
    type: item.type,
    title: item.title,
    description: item.description || '',
    startTime: toLocalInput(item.startTime),
    endTime: toLocalInput(item.endTime),
    odoAtMaintenance: item.odoAtMaintenance || 0,
    cost: item.cost || 0,
    garageName: item.garageName || '',
    status: item.status,
    newNextInspectionDate: '',
  }
  dialog.value = true
}

const dialogError = ref('')

function toLocalInput(iso) {
  if (!iso) return ''
  const d = new Date(iso)
  const pad = (n) => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}`
}

async function saveMaintenance() {
  saving.value = true
  feedback.value = { type: '', text: '' }
  dialogError.value = ''
  try {
    const payload = {
      type: form.value.type,
      title: form.value.title,
      description: form.value.description,
      startTime: new Date(form.value.startTime).toISOString(),
      endTime: new Date(form.value.endTime).toISOString(),
      odoAtMaintenance: form.value.odoAtMaintenance || null,
      cost: form.value.cost || 0,
      garageName: form.value.garageName,
      status: form.value.status,
      newNextInspectionDate: form.value.newNextInspectionDate || null,
    }
    if (editingId.value) {
      await maintenanceApi.update(editingId.value, payload)
      feedback.value = { type: 'success', text: 'Đã cập nhật phiếu bảo dưỡng.' }
    } else {
      await maintenanceApi.create(form.value.vehicleId, payload)
      feedback.value = { type: 'success', text: 'Đã tạo lịch bảo dưỡng và tự động khóa lịch thuê trong khung giờ này.' }
    }
    dialog.value = false
    await loadData()
  } catch (err) {
    const msg = err.response?.data?.message || 'Lưu phiếu bảo dưỡng thất bại.'
    dialogError.value = msg
    feedback.value = { type: 'error', text: msg }
  } finally {
    saving.value = false
  }
}

onMounted(() => loadData())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Quản lý bảo dưỡng xe</h1>
          <p style="color: var(--color-muted);">
            Theo dõi cảnh báo ODO, hạn đăng kiểm và lập lịch bảo dưỡng tự động khóa trùng lịch thuê.
          </p>
        </div>
        <button type="button" class="vv-btn vv-btn--primary" @click="openCreate()">
          Tạo lịch bảo dưỡng
        </button>
      </div>

      <v-alert v-if="feedback.text" :type="feedback.type" rounded="xl" class="mb-6">
        {{ feedback.text }}
      </v-alert>

      <!-- Maintenance Alerts -->
      <div v-if="alerts.length" class="mb-6">
        <div v-for="a in alerts" :key="a.vehicleId" class="vv-tile vv-tile--selected mb-3">
          <div class="d-flex flex-wrap align-center justify-space-between ga-3">
            <div>
              <strong style="font-size: 1.15rem;">Cảnh báo: {{ a.vehicleName }} ({{ a.licensePlate }})</strong>
              <p style="color: var(--color-muted); margin-top: 4px;">
                <span v-if="a.odoDue">
                  Đã chạy {{ a.kmSinceLastMaintenance.toLocaleString('vi-VN') }} km kể từ lần bảo dưỡng trước (định mức {{ a.maintenanceIntervalKm.toLocaleString('vi-VN') }} km).
                </span>
                <span v-if="a.inspectionDue">
                  Sắp đến hạn đăng kiểm: {{ formatDateOnly(a.nextInspectionDate) }}.
                </span>
              </p>
            </div>
            <button type="button" class="vv-btn vv-btn--primary" @click="openCreate(a.vehicleId)">
              Lên lịch bảo dưỡng ngay
            </button>
          </div>
        </div>
      </div>

      <div class="vv-card-surface">
        <v-data-table
          :headers="headers"
          :items="records"
          :loading="loading"
          no-data-text="Chưa có phiếu bảo dưỡng nào."
        >
          <template #item.vehicleName="{ item }">
            <strong>{{ item.vehicleName }}</strong>
            <div style="font-size: var(--text-xs); color: var(--color-card-muted);">{{ item.licensePlate }}</div>
          </template>
          <template #item.title="{ item }">
            <div>{{ item.title }}</div>
            <div style="font-size: var(--text-xs); color: var(--color-card-muted);">{{ MAINT_TYPE_LABELS[item.type] || item.type }} | {{ item.garageName || 'Chưa ghi gara' }}</div>
          </template>
          <template #item.startTime="{ item }">
            <div>{{ formatDateTime(item.startTime) }}</div>
            <div style="font-size: var(--text-xs); color: var(--color-card-muted);">đến {{ formatDateTime(item.endTime) }}</div>
          </template>
          <template #item.odoAtMaintenance="{ item }">
            {{ item.odoAtMaintenance ? `${item.odoAtMaintenance.toLocaleString('vi-VN')} km` : '—' }}
          </template>
          <template #item.cost="{ item }">
            <strong>{{ formatVnd(item.cost) }}</strong>
          </template>
          <template #item.status="{ item }">
            <v-chip :color="MAINT_STATUS_MAP[item.status]?.color || 'grey'" size="small">
              {{ MAINT_STATUS_MAP[item.status]?.label || item.status }}
            </v-chip>
          </template>
          <template #item.actions="{ item }">
            <v-btn size="small" color="secondary" variant="tonal" @click="openEdit(item)">Cập nhật</v-btn>
          </template>
        </v-data-table>
      </div>

      <v-dialog v-model="dialog" max-width="640" @update:model-value="v => { if (!v) dialogError = '' }">
        <v-card color="surface" rounded="xl" class="pa-6">
          <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">
            {{ editingId ? 'Cập nhật phiếu bảo dưỡng' : 'Tạo lịch bảo dưỡng mới' }}
          </h2>
          <v-alert v-if="dialogError" type="error" variant="tonal" rounded="lg" class="mb-4">
            {{ dialogError }}
          </v-alert>
          <v-row dense>
            <v-col cols="12" sm="6">
              <v-select
                v-model="form.vehicleId"
                :items="vehicles.map(v => ({ title: `${v.brand} ${v.model} (${v.licensePlate})`, value: v.id }))"
                label="Chọn xe"
                :disabled="Boolean(editingId)"
                hide-details="auto"
              />
            </v-col>
            <v-col cols="12" sm="6">
              <v-select
                v-model="form.type"
                :items="Object.entries(MAINT_TYPE_LABELS).map(([value, title]) => ({ title, value }))"
                label="Loại bảo dưỡng"
                hide-details="auto"
              />
            </v-col>
            <v-col cols="12"><v-text-field v-model="form.title" label="Tiêu đề phiếu" hide-details="auto" /></v-col>
            <v-col cols="12" sm="6"><v-text-field v-model="form.startTime" label="Bắt đầu" type="datetime-local" hide-details="auto" /></v-col>
            <v-col cols="12" sm="6"><v-text-field v-model="form.endTime" label="Dự kiến xong" type="datetime-local" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model.number="form.odoAtMaintenance" label="Mốc ODO (km)" type="number" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model.number="form.cost" label="Chi phí (VNĐ)" type="number" step="50000" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4">
              <v-select
                v-model="form.status"
                :items="[
                  { title: 'Đã lên lịch', value: 'Scheduled' },
                  { title: 'Đang bảo dưỡng', value: 'InProgress' },
                  { title: 'Đã hoàn thành', value: 'Completed' },
                  { title: 'Đã hủy', value: 'Cancelled' },
                ]"
                label="Trạng thái"
                hide-details="auto"
              />
            </v-col>
            <v-col cols="12" sm="6"><v-text-field v-model="form.garageName" label="Tên gara / hãng" hide-details="auto" /></v-col>
            <v-col cols="12" sm="6"><v-text-field v-model="form.newNextInspectionDate" label="Hạn đăng kiểm mới (nếu có)" type="date" hide-details="auto" /></v-col>
            <v-col cols="12"><v-textarea v-model="form.description" label="Ghi chú hạng mục" rows="2" hide-details="auto" /></v-col>
          </v-row>
          <div class="d-flex justify-end ga-2 mt-5">
            <button type="button" class="vv-btn vv-btn--on-card" @click="dialog = false">Đóng</button>
            <button type="button" class="vv-btn vv-btn--primary" :disabled="saving" @click="saveMaintenance">Lưu phiếu</button>
          </div>
        </v-card>
      </v-dialog>
    </div>
  </section>
</template>
