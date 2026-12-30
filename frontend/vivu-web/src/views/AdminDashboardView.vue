<script setup>
import { ref, onMounted } from 'vue'
import { adminApi } from '../api'
import { formatVnd, KYC_STATUS_MAP } from '../utils/format'

const tab = ref('kyc')
const overview = ref(null)
const pendingKyc = ref([])
const pendingVehicles = ref([])
const users = ref([])
const loading = ref(true)
const feedback = ref({ type: '', text: '' })

async function loadAll() {
  loading.value = true
  try {
    const [ov, kyc, veh, usr] = await Promise.all([
      adminApi.getOverview(),
      adminApi.getPendingKyc(),
      adminApi.getPendingVehicles(),
      adminApi.getUsers(),
    ])
    overview.value = ov.data
    pendingKyc.value = kyc.data || []
    pendingVehicles.value = veh.data || []
    users.value = usr.data || []
  } catch (err) {
    feedback.value = { type: 'error', text: err.response?.data?.message || 'Không thể tải dữ liệu quản trị.' }
  } finally {
    loading.value = false
  }
}

async function decideKyc(userId, decision) {
  await adminApi.decideKyc(userId, decision)
  feedback.value = { type: 'success', text: `Đã ${decision === 'Approve' ? 'duyệt' : 'từ chối'} hồ sơ KYC.` }
  await loadAll()
}

async function decideVehicle(vehicleId, decision) {
  await adminApi.decideVehicle(vehicleId, decision)
  feedback.value = { type: 'success', text: `Đã ${decision === 'Approve' ? 'duyệt xe lên sàn' : 'từ chối xe'}.` }
  await loadAll()
}

async function toggleUser(userId) {
  await adminApi.toggleUserActive(userId)
  await loadAll()
}

onMounted(() => loadAll())
</script>

<template>
  <section class="vv-page">
    <div class="vv-container">
      <div class="vv-page-header">
        <div>
          <h1 class="vv-section-head">Bảng quản trị hệ thống Vi Vu</h1>
          <p style="color: var(--color-muted);">
            Kiểm duyệt hồ sơ KYC người thuê, duyệt xe mới đăng lên sàn và theo dõi doanh thu nền tảng.
          </p>
        </div>
      </div>

      <v-alert v-if="feedback.text" :type="feedback.type" rounded="xl" class="mb-6">
        {{ feedback.text }}
      </v-alert>

      <div v-if="overview" class="vv-stat-row">
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ overview.totalUsers }}</div>
          <div class="vv-stat-item__label">Tổng người dùng ({{ overview.pendingKyc }} chờ KYC)</div>
        </div>
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ overview.totalVehicles }}</div>
          <div class="vv-stat-item__label">Xe đã duyệt ({{ overview.pendingVehicles }} chờ duyệt)</div>
        </div>
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ overview.totalBookings }}</div>
          <div class="vv-stat-item__label">Tổng đơn thuê ({{ overview.completedBookings }} hoàn thành)</div>
        </div>
        <div class="vv-stat-item">
          <div class="vv-stat-item__num">{{ formatVnd(overview.platformRevenue) }}</div>
          <div class="vv-stat-item__label">Doanh thu phí nền tảng</div>
        </div>
      </div>

      <div class="vv-card-surface">
        <v-tabs v-model="tab" color="secondary" class="mb-4">
          <v-tab value="kyc">Duyệt hồ sơ KYC ({{ pendingKyc.length }})</v-tab>
          <v-tab value="vehicles">Duyệt xe mới ({{ pendingVehicles.length }})</v-tab>
          <v-tab value="users">Danh sách người dùng ({{ users.length }})</v-tab>
        </v-tabs>

        <v-window v-model="tab">
          <v-window-item value="kyc">
            <v-data-table
              :headers="[
                { title: 'Họ tên', key: 'fullName' },
                { title: 'Tài khoản', key: 'username' },
                { title: 'CCCD', key: 'idCardNo' },
                { title: 'GPLX', key: 'driverLicenseNo' },
                { title: 'Thao tác', key: 'actions', sortable: false },
              ]"
              :items="pendingKyc"
              :loading="loading"
              no-data-text="Không có hồ sơ KYC nào đang chờ duyệt."
            >
              <template #item.actions="{ item }">
                <div class="d-flex ga-2">
                  <v-btn size="small" color="success" @click="decideKyc(item.id, 'Approve')">Duyệt</v-btn>
                  <v-btn size="small" color="error" variant="tonal" @click="decideKyc(item.id, 'Reject')">Từ chối</v-btn>
                </div>
              </template>
            </v-data-table>
          </v-window-item>

          <v-window-item value="vehicles">
            <v-data-table
              :headers="[
                { title: 'Xe', key: 'model' },
                { title: 'Biển số', key: 'licensePlate' },
                { title: 'Chủ xe', key: 'ownerName' },
                { title: 'Giá ngày', key: 'pricePerDay' },
                { title: 'Thao tác', key: 'actions', sortable: false },
              ]"
              :items="pendingVehicles"
              :loading="loading"
              no-data-text="Không có xe mới nào đang chờ duyệt."
            >
              <template #item.model="{ item }">
                <strong>{{ item.brand }} {{ item.model }} ({{ item.year }})</strong>
                <div style="font-size: var(--text-xs); color: var(--color-card-muted);">{{ item.bodyType }} / {{ item.seats }} chỗ / {{ item.locationCity }}</div>
              </template>
              <template #item.pricePerDay="{ item }">
                <strong>{{ formatVnd(item.pricePerDay) }}</strong>
              </template>
              <template #item.actions="{ item }">
                <div class="d-flex ga-2">
                  <v-btn size="small" color="success" @click="decideVehicle(item.id, 'Approve')">Duyệt lên sàn</v-btn>
                  <v-btn size="small" color="error" variant="tonal" @click="decideVehicle(item.id, 'Reject')">Từ chối</v-btn>
                </div>
              </template>
            </v-data-table>
          </v-window-item>

          <v-window-item value="users">
            <v-data-table
              :headers="[
                { title: 'Họ tên', key: 'fullName' },
                { title: 'Tài khoản', key: 'username' },
                { title: 'Vai trò', key: 'role' },
                { title: 'KYC', key: 'kycStatus' },
                { title: 'Trạng thái', key: 'isActive' },
                { title: 'Thao tác', key: 'actions', sortable: false },
              ]"
              :items="users"
              :loading="loading"
            >
              <template #item.kycStatus="{ item }">
                <v-chip :color="KYC_STATUS_MAP[item.kycStatus]?.color || 'grey'" size="small">
                  {{ KYC_STATUS_MAP[item.kycStatus]?.label || item.kycStatus }}
                </v-chip>
              </template>
              <template #item.isActive="{ item }">
                <v-chip :color="item.isActive ? 'success' : 'error'" size="small">
                  {{ item.isActive ? 'Hoạt động' : 'Đang khóa' }}
                </v-chip>
              </template>
              <template #item.actions="{ item }">
                <v-btn
                  v-if="item.role !== 'Admin'"
                  size="small"
                  :color="item.isActive ? 'error' : 'success'"
                  variant="tonal"
                  @click="toggleUser(item.id)"
                >
                  {{ item.isActive ? 'Khóa' : 'Mở khóa' }}
                </v-btn>
              </template>
            </v-data-table>
          </v-window-item>
        </v-window>
      </div>
    </div>
  </section>
</template>
