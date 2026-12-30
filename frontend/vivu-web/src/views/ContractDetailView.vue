<script setup>
import { ref, computed, onMounted } from 'vue'
import { useRoute } from 'vue-router'
import { contractApi } from '../api'
import { resolveMediaUrl } from '../api/axios'
import { CONTRACT_STATUS_MAP, formatVnd, formatDateTime } from '../utils/format'
import SignaturePad from '../components/SignaturePad.vue'

const route = useRoute()
const contract = ref(null)
const loading = ref(true)
const saving = ref(false)
const feedback = ref({ type: '', text: '' })
const handoverError = ref('')

const checkinForm = ref({ checkinOdoKm: 0, checkinFuelPct: 80 })
const checkoutForm = ref({ checkoutOdoKm: 0, checkoutFuelPct: 80, extraFeeAmount: 0, extraFeeNote: '' })

const needsMySignature = computed(() => {
  if (!contract.value) return false
  const role = contract.value.currentUserRoleInContract
  if (role === 'Owner') return !contract.value.ownerSignatureUrl
  if (role === 'Renter') return !contract.value.renterSignatureUrl
  return false
})

async function loadContract() {
  loading.value = true
  try {
    const { data } = await contractApi.getByBooking(Number(route.params.bookingId))
    contract.value = data
    const currentOdo = data.booking?.vehicle?.currentOdoKm || 0
    checkinForm.value.checkinOdoKm = data.checkinOdoKm || currentOdo
    checkoutForm.value.checkoutOdoKm = data.checkoutOdoKm || data.checkinOdoKm || currentOdo
  } catch (err) {
    contract.value = null
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Không thể tải hợp đồng.' }
  } finally {
    loading.value = false
  }
}

async function handleSign(dataUrl) {
  saving.value = true
  feedback.value = { type: '', text: '' }
  try {
    await contractApi.sign(contract.value.id, dataUrl)
    feedback.value = { type: 'success', text: 'Đã lưu chữ ký điện tử vào hợp đồng.' }
    await loadContract()
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Ký hợp đồng thất bại.' }
  } finally {
    saving.value = false
  }
}

async function submitCheckin() {
  saving.value = true
  feedback.value = { type: '', text: '' }
  handoverError.value = ''
  try {
    const { data } = await contractApi.checkin(contract.value.id, checkinForm.value)
    feedback.value = { type: 'success', text: data.message }
    await loadContract()
  } catch (err) {
    const msg = err.response?.data?.message || 'Không thể Check-in giao xe.'
    handoverError.value = msg
    feedback.value = { type: 'error', text: msg }
  } finally {
    saving.value = false
  }
}

async function submitCheckout() {
  saving.value = true
  feedback.value = { type: '', text: '' }
  handoverError.value = ''
  try {
    const { data } = await contractApi.checkout(contract.value.id, checkoutForm.value)
    let msg = data.message
    if (data.maintenanceAlertTriggered) {
      msg += ' Cảnh báo: Xe vừa chạm ngưỡng bảo dưỡng ODO định kỳ!'
    }
    feedback.value = { type: data.maintenanceAlertTriggered ? 'warning' : 'success', text: msg }
    await loadContract()
  } catch (err) {
    const msg = err.response?.data?.message || 'Không thể Check-out trả xe.'
    handoverError.value = msg
    feedback.value = { type: 'error', text: msg }
  } finally {
    saving.value = false
  }
}

async function downloadPdf() {
  try {
    const { data } = await contractApi.downloadPdf(contract.value.id)
    const blobUrl = URL.createObjectURL(new Blob([data], { type: 'application/pdf' }))
    const a = document.createElement('a')
    a.href = blobUrl
    a.download = `${contract.value.contractNumber}.pdf`
    a.click()
    URL.revokeObjectURL(blobUrl)
  } catch {
    feedback.value = { type: 'error', text: 'Không thể xuất file PDF hợp đồng.' }
  }
}

onMounted(() => loadContract())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container" style="max-width: 980px;">
      <div v-if="loading">
        <v-skeleton-loader type="article, actions" color="secondary" rounded="xl" />
      </div>

      <template v-else-if="contract">
        <div class="vv-page-header">
          <div>
            <h1 class="vv-section-head">Hợp đồng {{ contract.contractNumber }}</h1>
            <p style="color: var(--color-muted);">
              Mã đơn {{ contract.booking.bookingCode }} | Xe {{ contract.booking.vehicle.brand }} {{ contract.booking.vehicle.model }} ({{ contract.booking.vehicle.licensePlate }})
            </p>
          </div>
          <div class="d-flex align-center ga-3">
            <v-chip :color="CONTRACT_STATUS_MAP[contract.status]?.color || 'grey'" size="large" variant="flat">
              {{ CONTRACT_STATUS_MAP[contract.status]?.label || contract.status }}
            </v-chip>
            <button type="button" class="vv-btn vv-btn--primary" @click="downloadPdf">
              <v-icon icon="mdi-file-pdf-box" size="20" aria-hidden="true" />
              <span>Tải PDF hợp đồng</span>
            </button>
          </div>
        </div>

        <v-alert v-if="feedback.text" :type="feedback.type" rounded="xl" class="mb-6">
          {{ feedback.text }}
        </v-alert>

        <div class="vv-card-surface mb-6">
          <v-row>
            <v-col cols="12" md="6">
              <h2 style="font-size: var(--text-title); margin-bottom: var(--space-xs);">Bên cho thuê (Chủ xe)</h2>
              <p><strong>{{ contract.booking.owner.fullName }}</strong></p>
              <p style="color: var(--color-card-muted);">Điện thoại: {{ contract.booking.owner.phone || 'Chưa cập nhật' }}</p>
              <p style="color: var(--color-card-muted);">CCCD: {{ contract.booking.owner.idCardNo || 'Đã xác minh' }}</p>
            </v-col>
            <v-col cols="12" md="6">
              <h2 style="font-size: var(--text-title); margin-bottom: var(--space-xs);">Bên thuê xe</h2>
              <p><strong>{{ contract.booking.renter.fullName }}</strong></p>
              <p style="color: var(--color-card-muted);">Điện thoại: {{ contract.booking.renter.phone || 'Chưa cập nhật' }}</p>
              <p style="color: var(--color-card-muted);">CCCD: {{ contract.booking.renter.idCardNo }} | GPLX: {{ contract.booking.renter.driverLicenseNo }}</p>
            </v-col>
          </v-row>

          <v-divider class="my-5" />

          <v-row>
            <v-col cols="12" md="6">
              <h3 style="font-size: 1.15rem; margin-bottom: var(--space-xs);">Lịch trình và chi phí</h3>
              <p>Nhận xe: <strong>{{ formatDateTime(contract.booking.startTime) }}</strong></p>
              <p>Trả xe: <strong>{{ formatDateTime(contract.booking.endTime) }}</strong></p>
              <p>Tiền thuê cơ bản: <strong>{{ formatVnd(contract.booking.baseAmount) }}</strong></p>
              <p>Phí nền tảng Vi Vu: <strong>{{ formatVnd(contract.booking.platformFee) }}</strong></p>
              <p>Đã đặt cọc: <strong>{{ formatVnd(contract.booking.depositAmount) }}</strong></p>
              <p>Phụ phí trả xe: <strong>{{ formatVnd(contract.extraFeeAmount) }}</strong></p>
            </v-col>
            <v-col cols="12" md="6">
              <h3 style="font-size: 1.15rem; margin-bottom: var(--space-xs);">Điều khoản hợp đồng</h3>
              <p style="color: var(--color-card-muted);">{{ contract.termsSnapshot }}</p>
              <div v-if="contract.checkinOdoKm !== null" class="mt-3">
                <p><strong>Biên bản giao xe:</strong> ODO {{ contract.checkinOdoKm.toLocaleString('vi-VN') }} km, nhiên liệu {{ contract.checkinFuelPct }}%</p>
              </div>
              <div v-if="contract.checkoutOdoKm !== null" class="mt-1">
                <p><strong>Biên bản trả xe:</strong> ODO {{ contract.checkoutOdoKm.toLocaleString('vi-VN') }} km, nhiên liệu {{ contract.checkoutFuelPct }}%</p>
                <p v-if="contract.extraFeeNote" style="color: var(--color-card-muted);">Ghi chú phụ phí: {{ contract.extraFeeNote }}</p>
              </div>
            </v-col>
          </v-row>

          <v-divider class="my-5" />

          <!-- Signatures Display -->
          <v-row>
            <v-col cols="12" md="6">
              <p style="font-weight: 700; margin-bottom: var(--space-xs);">Chữ ký Chủ xe</p>
              <img
                v-if="contract.ownerSignatureUrl"
                :src="resolveMediaUrl(contract.ownerSignatureUrl)"
                alt="Chữ ký Chủ xe"
                style="max-height: 110px; border: 1px solid var(--color-card-rule); border-radius: 12px; padding: 6px; background: var(--color-card);"
              />
              <p v-else style="color: var(--color-card-muted);">Chưa ký</p>
            </v-col>
            <v-col cols="12" md="6">
              <p style="font-weight: 700; margin-bottom: var(--space-xs);">Chữ ký Người thuê</p>
              <img
                v-if="contract.renterSignatureUrl"
                :src="resolveMediaUrl(contract.renterSignatureUrl)"
                alt="Chữ ký Người thuê"
                style="max-height: 110px; border: 1px solid var(--color-card-rule); border-radius: 12px; padding: 6px; background: var(--color-card);"
              />
              <p v-else style="color: var(--color-card-muted);">Chưa ký</p>
            </v-col>
          </v-row>

          <div v-if="needsMySignature" class="mt-6">
            <v-divider class="mb-5" />
            <SignaturePad
              :label="`Ký điện tử với tư cách ${contract.currentUserRoleInContract === 'Owner' ? 'Chủ xe' : 'Người thuê'}`"
              :loading="saving"
              @signed="handleSign"
            />
          </div>
        </div>

        <!-- Owner Handover Check-in / Check-out -->
        <div
          v-if="contract.currentUserRoleInContract === 'Owner' && contract.status === 'Signed'"
          class="vv-card-surface mb-6"
        >
          <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">Lập biên bản giao xe (Check-in)</h2>
          <v-alert v-if="handoverError" type="error" variant="tonal" rounded="lg" class="mb-4">
            {{ handoverError }}
          </v-alert>
          <v-row dense>
            <v-col cols="12" sm="6">
              <v-text-field v-model.number="checkinForm.checkinOdoKm" label="Số km ODO lúc giao xe" type="number" hide-details="auto" />
            </v-col>
            <v-col cols="12" sm="6">
              <v-text-field v-model.number="checkinForm.checkinFuelPct" label="Mức nhiên liệu / pin (%)" type="number" min="0" max="100" hide-details="auto" />
            </v-col>
          </v-row>
          <button type="button" class="vv-btn vv-btn--primary mt-4" :disabled="saving" @click="submitCheckin">
            Xác nhận bàn giao xe (Bắt đầu chuyến đi)
          </button>
        </div>

        <div
          v-if="contract.currentUserRoleInContract === 'Owner' && contract.status === 'Active'"
          class="vv-card-surface"
        >
          <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">Lập biên bản nhận lại xe (Check-out)</h2>
          <v-alert v-if="handoverError" type="error" variant="tonal" rounded="lg" class="mb-4">
            {{ handoverError }}
          </v-alert>
          <v-row dense>
            <v-col cols="12" sm="4">
              <v-text-field v-model.number="checkoutForm.checkoutOdoKm" label="Số km ODO lúc trả xe" type="number" hide-details="auto" />
            </v-col>
            <v-col cols="12" sm="4">
              <v-text-field v-model.number="checkoutForm.checkoutFuelPct" label="Mức nhiên liệu / pin (%)" type="number" min="0" max="100" hide-details="auto" />
            </v-col>
            <v-col cols="12" sm="4">
              <v-text-field v-model.number="checkoutForm.extraFeeAmount" label="Phụ phí phát sinh (VNĐ)" type="number" step="50000" hide-details="auto" />
            </v-col>
            <v-col cols="12" class="mt-2">
              <v-text-field v-model="checkoutForm.extraFeeNote" label="Ghi chú phụ phí (quá giờ, vượt km, vệ sinh...)" hide-details="auto" />
            </v-col>
          </v-row>
          <button type="button" class="vv-btn vv-btn--primary mt-4" :disabled="saving" @click="submitCheckout">
            Hoàn tất trả xe và đóng hợp đồng
          </button>
        </div>
      </template>

      <div v-else class="vv-tile text-center" style="padding: var(--space-2xl);">
        <h1 style="font-size: var(--text-title); margin-bottom: var(--space-xs);">Không tìm thấy hợp đồng</h1>
        <p style="color: var(--color-muted); margin-bottom: var(--space-lg);">
          {{ feedback.text || 'Đơn đặt xe này chưa có hợp đồng hoặc bạn không có quyền truy cập.' }}
        </p>
        <router-link to="/my-trips" class="vv-btn vv-btn--primary">
          Quay lại Chuyến đi của tôi
        </router-link>
      </div>
    </div>
  </section>
</template>
