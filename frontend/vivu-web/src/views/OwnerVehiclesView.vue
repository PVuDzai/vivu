<script setup>
import { ref, onMounted } from 'vue'
import { vehicleApi, userApi } from '../api'
import { formatVnd, formatDateOnly } from '../utils/format'

const vehicles = ref([])
const loading = ref(true)
const feedback = ref({ type: '', text: '' })

const vehicleDialog = ref(false)
const editingId = ref(null)
const form = ref(emptyForm())
const saving = ref(false)

const blockDialog = ref(false)
const blockVehicle = ref(null)
const blockForm = ref({ startTime: '', endTime: '', reason: '' })

function emptyForm() {
  return {
    licensePlate: '',
    brand: '',
    model: '',
    year: 2024,
    bodyType: 'Sedan',
    seats: 5,
    transmission: 'Auto',
    pricePerDay: 800000,
    weekendPrice: 950000,
    locationCity: 'Hà Nội',
    pickupAddress: '',
    description: '',
    currentOdoKm: 10000,
    lastMaintenanceOdoKm: 10000,
    maintenanceIntervalKm: 5000,
    nextInspectionDate: '',
    primaryImageUrl: '',
    status: 'Active',
  }
}

const headers = [
  { title: 'Xe', key: 'model' },
  { title: 'Biển số', key: 'licensePlate' },
  { title: 'Dòng / Chỗ', key: 'bodyType' },
  { title: 'Giá ngày', key: 'pricePerDay' },
  { title: 'ODO / Bảo dưỡng', key: 'currentOdoKm' },
  { title: 'Duyệt sàn', key: 'approvalStatus' },
  { title: 'Thao tác', key: 'actions', sortable: false },
]

async function loadVehicles() {
  loading.value = true
  try {
    const { data } = await vehicleApi.getOwnerVehicles()
    vehicles.value = data || []
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Không thể tải danh sách xe.' }
  } finally {
    loading.value = false
  }
}

function openCreate() {
  editingId.value = null
  form.value = emptyForm()
  vehicleDialog.value = true
}

function openEdit(item) {
  editingId.value = item.id
  form.value = {
    licensePlate: item.licensePlate,
    brand: item.brand,
    model: item.model,
    year: item.year,
    bodyType: item.bodyType,
    seats: item.seats,
    transmission: item.transmission,
    pricePerDay: item.pricePerDay,
    weekendPrice: item.weekendPrice,
    locationCity: item.locationCity,
    pickupAddress: item.pickupAddress || '',
    description: item.description || '',
    currentOdoKm: item.currentOdoKm,
    lastMaintenanceOdoKm: item.lastMaintenanceOdoKm,
    maintenanceIntervalKm: item.maintenanceIntervalKm,
    nextInspectionDate: item.nextInspectionDate || '',
    primaryImageUrl: item.primaryImage || '',
    status: item.status,
  }
  vehicleDialog.value = true
}

async function uploadCarImage(event) {
  const file = event.target.files?.[0]
  if (!file) return
  try {
    const { data } = await userApi.uploadImage(file, 'vehicles')
    form.value.primaryImageUrl = data.url
  } catch {
    feedback.value = { type: 'error', text: 'Tải ảnh xe thất bại.' }
  }
}

async function saveVehicle() {
  saving.value = true
  feedback.value = { type: '', text: '' }
  try {
    const payload = {
      ...form.value,
      nextInspectionDate: form.value.nextInspectionDate || null,
    }
    if (editingId.value) {
      await vehicleApi.updateVehicle(editingId.value, payload)
      feedback.value = { type: 'success', text: 'Cập nhật xe thành công.' }
    } else {
      await vehicleApi.createVehicle(payload)
      feedback.value = { type: 'success', text: 'Đăng xe mới thành công. Xe sẽ hiển thị sau khi Admin duyệt.' }
    }
    vehicleDialog.value = false
    await loadVehicles()
  } catch (err) {
    const msg = err.response?.data?.message || 'Lưu thông tin xe thất bại.'
    dialogError.value = msg
    feedback.value = { type: 'error', text: msg }
  } finally {
    saving.value = false
  }
}

const dialogError = ref('')

function openBlock(item) {
  dialogError.value = ''
  blockVehicle.value = item
  blockForm.value = { startTime: '', endTime: '', reason: 'Lịch bận cá nhân' }
  blockDialog.value = true
}

async function saveBlock() {
  saving.value = true
  dialogError.value = ''
  try {
    await vehicleApi.addBlock(blockVehicle.value.id, {
      startTime: new Date(blockForm.value.startTime).toISOString(),
      endTime: new Date(blockForm.value.endTime).toISOString(),
      reason: blockForm.value.reason,
    })
    blockDialog.value = false
    feedback.value = { type: 'success', text: 'Đã khóa lịch bận cho xe.' }
    await loadVehicles()
  } catch (err) {
    const msg = err.response?.data?.message || 'Không thể khóa lịch.'
    dialogError.value = msg
    feedback.value = { type: 'error', text: msg }
  } finally {
    saving.value = false
  }
}

onMounted(() => loadVehicles())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Đội xe của tôi</h1>
          <p style="color: var(--color-muted);">
            Đăng xe mới, cập nhật giá thuê, theo dõi mốc ODO và khóa lịch bận cá nhân.
          </p>
        </div>
        <button type="button" class="vv-btn vv-btn--primary" @click="openCreate">
          Đăng xe mới
        </button>
      </div>

      <v-alert v-if="feedback.text" :type="feedback.type" rounded="xl" class="mb-6">
        {{ feedback.text }}
      </v-alert>

      <div class="vv-card-surface">
        <v-data-table
          :headers="headers"
          :items="vehicles"
          :loading="loading"
          no-data-text="Bạn chưa đăng chiếc xe nào."
        >
          <template #item.model="{ item }">
            <strong>{{ item.brand }} {{ item.model }} ({{ item.year }})</strong>
            <div style="font-size: var(--text-xs); color: var(--color-card-muted);">{{ item.locationCity }}</div>
          </template>

          <template #item.bodyType="{ item }">
            {{ item.bodyType }} / {{ item.seats }} chỗ
          </template>

          <template #item.pricePerDay="{ item }">
            <strong>{{ formatVnd(item.pricePerDay) }}</strong>
          </template>

          <template #item.currentOdoKm="{ item }">
            <div>{{ item.currentOdoKm.toLocaleString('vi-VN') }} km</div>
            <v-chip v-if="item.needsOdoMaintenance" color="warning" size="x-small" class="mt-1">
              Đến hạn bảo dưỡng
            </v-chip>
            <div v-if="item.nextInspectionDate" style="font-size: var(--text-xs); color: var(--color-card-muted);">
              Đăng kiểm: {{ formatDateOnly(item.nextInspectionDate) }}
            </div>
          </template>

          <template #item.approvalStatus="{ item }">
            <v-chip :color="item.approvalStatus === 'Approved' ? 'success' : item.approvalStatus === 'Pending' ? 'warning' : 'error'" size="small">
              {{ item.approvalStatus }}
            </v-chip>
          </template>

          <template #item.actions="{ item }">
            <div class="d-flex ga-2">
              <v-btn size="small" color="secondary" variant="tonal" @click="openEdit(item)">Sửa</v-btn>
              <v-btn size="small" color="warning" variant="tonal" @click="openBlock(item)">Khóa lịch</v-btn>
            </div>
          </template>
        </v-data-table>
      </div>

      <!-- Create / Edit Vehicle Dialog -->
      <v-dialog v-model="vehicleDialog" max-width="760" @update:model-value="v => { if (!v) dialogError = '' }">
        <v-card color="surface" rounded="xl" class="pa-6">
          <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">
            {{ editingId ? 'Chỉnh sửa thông tin xe' : 'Đăng xe tự lái mới' }}
          </h2>
          <v-alert v-if="dialogError" type="error" variant="tonal" rounded="lg" class="mb-4">
            {{ dialogError }}
          </v-alert>
          <v-row dense>
            <v-col cols="12" sm="4"><v-text-field v-model="form.brand" label="Hãng xe" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model="form.model" label="Mẫu xe" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model="form.licensePlate" label="Biển số" :disabled="Boolean(editingId)" hide-details="auto" /></v-col>
            <v-col cols="12" sm="3"><v-text-field v-model.number="form.year" label="Năm SX" type="number" hide-details="auto" /></v-col>
            <v-col cols="12" sm="3"><v-select v-model="form.bodyType" :items="['Sedan', 'SUV', 'MPV', 'Hatchback', 'EV']" label="Dòng xe" hide-details="auto" /></v-col>
            <v-col cols="12" sm="3"><v-select v-model.number="form.seats" :items="[4, 5, 7, 9]" label="Số chỗ" hide-details="auto" /></v-col>
            <v-col cols="12" sm="3"><v-select v-model="form.transmission" :items="['Auto', 'Manual']" label="Hộp số" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model.number="form.pricePerDay" label="Giá ngày thường" type="number" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model.number="form.weekendPrice" label="Giá cuối tuần" type="number" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-select v-model="form.locationCity" :items="['Hà Nội', 'TP.HCM', 'Đà Nẵng', 'Hải Phòng', 'Đà Lạt']" label="Thành phố" hide-details="auto" /></v-col>
            <v-col cols="12" sm="6"><v-text-field v-model="form.pickupAddress" label="Địa chỉ giao xe" hide-details="auto" /></v-col>
            <v-col cols="12" sm="6"><v-text-field v-model="form.nextInspectionDate" label="Hạn đăng kiểm" type="date" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model.number="form.currentOdoKm" label="ODO hiện tại (km)" type="number" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model.number="form.lastMaintenanceOdoKm" label="ODO bảo dưỡng gần nhất" type="number" hide-details="auto" /></v-col>
            <v-col cols="12" sm="4"><v-text-field v-model.number="form.maintenanceIntervalKm" label="Chu kỳ bảo dưỡng (km)" type="number" hide-details="auto" /></v-col>
            <v-col cols="12"><v-text-field v-model="form.primaryImageUrl" label="Link ảnh xe (hoặc tải file bên dưới)" hide-details="auto" /></v-col>
            <v-col cols="12">
              <input type="file" accept="image/*" @change="uploadCarImage" />
            </v-col>
            <v-col cols="12"><v-textarea v-model="form.description" label="Mô tả xe" rows="2" hide-details="auto" /></v-col>
          </v-row>
          <div class="d-flex justify-end ga-2 mt-5">
            <button type="button" class="vv-btn vv-btn--on-card" @click="vehicleDialog = false">Hủy</button>
            <button type="button" class="vv-btn vv-btn--primary" :disabled="saving" @click="saveVehicle">Lưu thông tin xe</button>
          </div>
        </v-card>
      </v-dialog>

      <!-- Block Personal Dates Dialog -->
      <v-dialog v-model="blockDialog" max-width="480" @update:model-value="v => { if (!v) dialogError = '' }">
        <v-card color="surface" rounded="xl" class="pa-6">
          <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">
            Khóa lịch bận: {{ blockVehicle?.brand }} {{ blockVehicle?.model }}
          </h2>
          <v-alert v-if="dialogError" type="error" variant="tonal" rounded="lg" class="mb-4">
            {{ dialogError }}
          </v-alert>
          <v-text-field v-model="blockForm.startTime" label="Bắt đầu bận" type="datetime-local" class="mb-3" hide-details="auto" />
          <v-text-field v-model="blockForm.endTime" label="Kết thúc bận" type="datetime-local" class="mb-3" hide-details="auto" />
          <v-text-field v-model="blockForm.reason" label="Lý do khóa lịch" class="mb-4" hide-details="auto" />
          <div class="d-flex justify-end ga-2">
            <button type="button" class="vv-btn vv-btn--on-card" @click="blockDialog = false">Hủy</button>
            <button type="button" class="vv-btn vv-btn--primary" :disabled="saving" @click="saveBlock">Lưu lịch khóa</button>
          </div>
        </v-card>
      </v-dialog>
    </div>
  </section>
</template>
