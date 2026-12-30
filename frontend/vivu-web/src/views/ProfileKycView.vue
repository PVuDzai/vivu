<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { userApi } from '../api'
import { resolveMediaUrl } from '../api/axios'
import { useAuthStore } from '../stores/auth'
import { KYC_STATUS_MAP } from '../utils/format'

const router = useRouter()
const auth = useAuthStore()

const profile = ref({ fullName: '', phone: '' })
const kyc = ref({ idCardNo: '', driverLicenseNo: '', kycFrontImageUrl: '', kycLicenseImageUrl: '' })
const feedback = ref({ type: '', text: '' })
const saving = ref(false)
const upgrading = ref(false)

onMounted(async () => {
  const user = await auth.refreshProfile()
  if (user) {
    profile.value = { fullName: user.fullName || '', phone: user.phone || '' }
    kyc.value = {
      idCardNo: user.idCardNo || '',
      driverLicenseNo: user.driverLicenseNo || '',
      kycFrontImageUrl: user.kycFrontImageUrl || '',
      kycLicenseImageUrl: user.kycLicenseImageUrl || '',
    }
  }
})

async function uploadDoc(event, field) {
  const file = event.target.files?.[0]
  if (!file) return
  try {
    const { data } = await userApi.uploadImage(file, 'kyc')
    kyc.value[field] = data.url
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Tải ảnh thất bại.' }
  }
}

async function saveProfile() {
  saving.value = true
  feedback.value = { type: '', text: '' }
  try {
    await userApi.updateProfile(profile.value)
    await auth.refreshProfile()
    feedback.value = { type: 'success', text: 'Đã cập nhật thông tin cá nhân.' }
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Cập nhật thất bại.' }
  } finally {
    saving.value = false
  }
}

async function submitKyc() {
  saving.value = true
  feedback.value = { type: '', text: '' }
  try {
    await userApi.submitKyc(kyc.value)
    await auth.refreshProfile()
    feedback.value = { type: 'success', text: 'Đã gửi hồ sơ CCCD và GPLX. Vui lòng chờ Quản trị viên duyệt.' }
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Gửi hồ sơ KYC thất bại.' }
  } finally {
    saving.value = false
  }
}

async function upgradeToOwner() {
  upgrading.value = true
  try {
    await auth.becomeOwner()
    feedback.value = { type: 'success', text: 'Tài khoản đã được nâng cấp thành Chủ xe. Bạn có thể đăng xe ngay.' }
    setTimeout(() => router.push('/owner/vehicles'), 1000)
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Không thể nâng cấp tài khoản.' }
  } finally {
    upgrading.value = false
  }
}
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Hồ sơ cá nhân và xác minh KYC</h1>
          <p style="color: var(--color-muted);">
            Xác minh CCCD và bằng lái xe để đủ điều kiện đặt xe trực tuyến trên Vi Vu.
          </p>
        </div>
        <v-chip
          v-if="auth.user"
          :color="KYC_STATUS_MAP[auth.user.kycStatus]?.color || 'grey'"
          size="large"
          variant="flat"
        >
          {{ KYC_STATUS_MAP[auth.user.kycStatus]?.label || auth.user.kycStatus }}
        </v-chip>
      </div>

      <v-alert v-if="feedback.text" :type="feedback.type" rounded="xl" class="mb-6">
        {{ feedback.text }}
      </v-alert>

      <v-row>
        <v-col cols="12" md="6">
          <div class="vv-card-surface mb-6">
            <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">Thông tin cơ bản</h2>
            <v-text-field v-model="profile.fullName" label="Họ và tên" class="mb-3" hide-details="auto" />
            <v-text-field v-model="profile.phone" label="Số điện thoại" class="mb-4" hide-details="auto" />
            <button type="button" class="vv-btn vv-btn--primary" :disabled="saving" @click="saveProfile">
              Lưu thông tin
            </button>
          </div>

          <div v-if="auth.user?.role === 'Renter'" class="vv-tile">
            <h2 style="font-size: var(--text-title); margin-bottom: var(--space-xs);">Trở thành Chủ xe trên Vi Vu</h2>
            <p style="color: var(--color-muted); margin-bottom: var(--space-md);">
              Mở quyền đăng xe cho thuê, quản lý lịch trình FullCalendar và theo dõi bảo dưỡng định kỳ.
            </p>
            <button type="button" class="vv-btn vv-btn--primary" :disabled="upgrading" @click="upgradeToOwner">
              {{ upgrading ? 'Đang kích hoạt...' : 'Kích hoạt vai trò Chủ xe' }}
            </button>
          </div>
        </v-col>

        <v-col cols="12" md="6">
          <div class="vv-card-surface">
            <h2 style="font-size: var(--text-title); margin-bottom: var(--space-md);">Giấy tờ xác minh (CCCD và GPLX)</h2>
            <v-text-field v-model="kyc.idCardNo" label="Số Căn cước công dân (CCCD)" class="mb-3" hide-details="auto" />
            <v-text-field v-model="kyc.driverLicenseNo" label="Số Giấy phép lái xe (Hạng B1/B2)" class="mb-4" hide-details="auto" />

            <div class="mb-4">
              <label style="display: block; font-weight: 700; margin-bottom: 6px;">Ảnh mặt trước CCCD</label>
              <input type="file" accept="image/*" @change="uploadDoc($event, 'kycFrontImageUrl')" />
              <img
                v-if="kyc.kycFrontImageUrl"
                :src="resolveMediaUrl(kyc.kycFrontImageUrl)"
                alt="Ảnh CCCD đã tải lên"
                class="mt-2"
                style="max-height: 140px; border-radius: 12px;"
              />
            </div>

            <div class="mb-5">
              <label style="display: block; font-weight: 700; margin-bottom: 6px;">Ảnh Giấy phép lái xe</label>
              <input type="file" accept="image/*" @change="uploadDoc($event, 'kycLicenseImageUrl')" />
              <img
                v-if="kyc.kycLicenseImageUrl"
                :src="resolveMediaUrl(kyc.kycLicenseImageUrl)"
                alt="Ảnh GPLX đã tải lên"
                class="mt-2"
                style="max-height: 140px; border-radius: 12px;"
              />
            </div>

            <button type="button" class="vv-btn vv-btn--primary" :disabled="saving" @click="submitKyc">
              Gửi hồ sơ chờ duyệt
            </button>
          </div>
        </v-col>
      </v-row>
    </div>
  </section>
</template>
