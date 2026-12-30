<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { vehicleApi } from '../api'
import { useVehicleFilterStore } from '../stores/vehicleFilter'
import VehicleCard from '../components/VehicleCard.vue'

const router = useRouter()
const filterStore = useVehicleFilterStore()

const featuredVehicles = ref([])
const loading = ref(true)
const selectedCity = ref('Hà Nội')
const selectedSeats = ref(5)
const startDate = ref(defaultLocalDateTime(1, 9))
const endDate = ref(defaultLocalDateTime(3, 9))

const cities = ['Hà Nội', 'TP.HCM', 'Đà Nẵng', 'Hải Phòng', 'Đà Lạt']
const seatOptions = [
  { label: '4 chỗ', value: 4 },
  { label: '5 chỗ', value: 5 },
  { label: '7 chỗ', value: 7 },
]

function defaultLocalDateTime(daysAhead, hour) {
  const d = new Date()
  d.setDate(d.getDate() + daysAhead)
  d.setHours(hour, 0, 0, 0)
  const pad = (n) => String(n).padStart(2, '0')
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:00`
}

function searchFromHero() {
  filterStore.reset()
  filterStore.city = selectedCity.value
  filterStore.seats = selectedSeats.value
  filterStore.startTime = startDate.value
  filterStore.endTime = endDate.value
  router.push('/vehicles')
}

onMounted(async () => {
  try {
    const { data } = await vehicleApi.search({ page: 1, pageSize: 6, sort: 'newest' })
    featuredVehicles.value = data.items || []
  } catch {
    featuredVehicles.value = []
  } finally {
    loading.value = false
  }
})
</script>

<template>
  <div>
    <!-- Stage Hero: headline, one sentence, warm-white booking picker card + vivid daylight photograph -->
    <section class="vv-hero">
      <div class="vv-container vv-hero__grid">
        <div>
          <h1 class="vv-hero__title">Chốt lịch gọn, vi vu trọn hành trình.</h1>
          <p class="vv-hero__lede">
            Chọn xe tự lái từ cộng đồng chủ xe, kiểm tra lịch trống tức thì và ký hợp đồng ngay trên web.
          </p>

          <div class="vv-card-surface" aria-label="Bộ chọn lịch đặt xe nhanh">
            <div class="mb-4">
              <p style="font-size: var(--text-sm); font-weight: 700; color: var(--color-card-muted); margin-bottom: var(--space-xs);">
                Thành phố nhận xe
              </p>
              <div class="d-flex flex-wrap ga-2">
                <button
                  v-for="c in cities"
                  :key="c"
                  type="button"
                  class="vv-btn vv-btn--on-card"
                  :style="selectedCity === c ? 'background: var(--color-accent); border-color: var(--color-accent); color: var(--color-accent-ink); min-height: 44px; padding: 0 18px;' : 'min-height: 44px; padding: 0 18px;'"
                  @click="selectedCity = c"
                >
                  {{ c }}
                </button>
              </div>
            </div>

            <div class="mb-4">
              <p style="font-size: var(--text-sm); font-weight: 700; color: var(--color-card-muted); margin-bottom: var(--space-xs);">
                Số chỗ mong muốn
              </p>
              <div class="d-flex flex-wrap ga-2">
                <button
                  v-for="opt in seatOptions"
                  :key="opt.value"
                  type="button"
                  class="vv-btn vv-btn--on-card"
                  :style="selectedSeats === opt.value ? 'background: var(--color-accent); border-color: var(--color-accent); color: var(--color-accent-ink); min-height: 44px; padding: 0 18px;' : 'min-height: 44px; padding: 0 18px;'"
                  @click="selectedSeats = opt.value"
                >
                  {{ opt.label }}
                </button>
              </div>
            </div>

            <v-row dense class="mb-2">
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model="startDate"
                  label="Nhận xe"
                  type="datetime-local"
                  hide-details="auto"
                />
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model="endDate"
                  label="Trả xe"
                  type="datetime-local"
                  hide-details="auto"
                />
              </v-col>
            </v-row>

            <div class="d-flex flex-wrap align-center justify-space-between ga-3 mt-4">
              <p style="font-size: var(--text-sm); color: var(--color-card-muted);">
                Tự động loại xe trùng lịch thuê và lịch bảo dưỡng.
              </p>
              <button type="button" class="vv-btn vv-btn--primary" @click="searchFromHero">
                Tìm xe trống
              </button>
            </div>
          </div>
        </div>

        <figure class="vv-photo-slot" data-slot="hero" data-alt="Xe tự lái sẵn sàng lăn bánh trên cung đường sáng nắng">
          <img
            src="https://images.unsplash.com/photo-1503376780353-7e6692767b70?w=1400&auto=format&fit=crop"
            alt="Xe tự lái sẵn sàng cho chuyến đi cuối tuần"
            fetchpriority="high"
          />
        </figure>
      </div>
    </section>

    <!-- Squeeze Range: Statement Price Band on deeper green -->
    <section class="vv-band-deep">
      <div class="vv-container">
        <v-row align="center">
          <v-col cols="12" md="6">
            <p style="font-size: var(--text-sm); font-weight: 700; color: var(--color-muted); margin-bottom: var(--space-xs);">
              Giá thuê tự lái từ
            </p>
            <div class="vv-figure">550k</div>
          </v-col>
          <v-col cols="12" md="6">
            <h2 class="vv-section-head">Một mức giá rõ ràng theo ngày thường và cuối tuần.</h2>
            <p style="color: var(--color-muted); max-width: 48ch; margin-bottom: var(--space-lg);">
              Hệ thống tự tính tiền thuê, phí nền tảng và tiền cọc trước khi bạn gửi yêu cầu đặt xe.
            </p>
            <router-link to="/vehicles" class="vv-btn vv-btn--primary">
              Xem danh sách xe
            </router-link>
          </v-col>
        </v-row>
      </div>
    </section>

    <!-- Featured Fleet Catalogue -->
    <section class="vv-section">
      <div class="vv-container">
        <div class="vv-page-header">
          <div>
            <h2 class="vv-section-head">Xe sẵn sàng đón lịch.</h2>
            <p style="color: var(--color-muted);">Các dòng xe đã được kiểm duyệt hồ sơ và mở lịch trực tuyến.</p>
          </div>
          <router-link to="/vehicles" class="vv-btn">
            Lọc toàn bộ đội xe
          </router-link>
        </div>

        <div v-if="loading" class="vv-fleet-grid">
          <v-skeleton-loader v-for="i in 3" :key="i" type="image, article" color="secondary" rounded="xl" />
        </div>

        <div v-else-if="featuredVehicles.length" class="vv-fleet-grid">
          <VehicleCard v-for="v in featuredVehicles" :key="v.id" :vehicle="v" />
        </div>

        <div v-else class="vv-tile">
          <p style="font-weight: 700;">Chưa kết nối được API hoặc chưa có xe nào được duyệt.</p>
          <p style="color: var(--color-muted); margin-top: var(--space-xs);">
            Hãy khởi động Back-end ViVu.API tại cổng 5150 để nạp tự động 10 xe mẫu từ SQL Server.
          </p>
        </div>
      </div>
    </section>

    <!-- Squeeze Range: Plain rows with 1px hair rules -->
    <section class="vv-band-mid">
      <div class="vv-container">
        <h2 class="vv-section-head" style="margin-bottom: var(--space-xl);">Vận hành gọn cho cả người thuê và chủ xe.</h2>
        <div class="vv-rows">
          <div class="vv-row">
            <h3 class="vv-row__title">Kiểm tra lịch trống ba lớp</h3>
            <p class="vv-row__text">
              Mọi lượt tìm xe và đặt xe đều đối chiếu đồng thời lịch thuê đang hiệu lực, lịch khóa cá nhân của chủ xe và lịch bảo dưỡng gara để loại bỏ hoàn toàn trùng lịch.
            </p>
          </div>
          <div class="vv-row">
            <h3 class="vv-row__title">Hợp đồng điện tử và biên bản ODO</h3>
            <p class="vv-row__text">
              Ký tay trực tiếp trên màn hình, tải bản PDF lưu trữ ngay lập tức và ghi nhận số km cùng mức nhiên liệu lúc giao và trả xe.
            </p>
          </div>
          <div class="vv-row">
            <h3 class="vv-row__title">Nhắc bảo dưỡng tự động sau mỗi chuyến đi</h3>
            <p class="vv-row__text">
              Ngay khi hoàn tất trả xe và cập nhật ODO mới, hệ thống tự cảnh báo nếu xe chạm định mức bảo dưỡng hoặc sắp đến hạn đăng kiểm.
            </p>
          </div>
        </div>
      </div>
    </section>

    <!-- Closing Band for Car Owners -->
    <section class="vv-section">
      <div class="vv-container">
        <div class="vv-tile" style="padding: var(--space-2xl);">
          <h2 class="vv-section-head">Bạn có xe nhàn rỗi muốn chia sẻ?</h2>
          <p style="color: var(--color-muted); max-width: 54ch; margin-bottom: var(--space-lg);">
            Đăng xe lên Vi Vu, chủ động khóa ngày gia đình sử dụng, duyệt người thuê đã xác minh GPLX và quản lý lịch bảo dưỡng trên một màn hình lịch duy nhất.
          </p>
          <div class="d-flex flex-wrap ga-3">
            <router-link to="/profile" class="vv-btn vv-btn--primary">
              Đăng ký trở thành chủ xe
            </router-link>
            <router-link to="/vehicles" class="vv-btn">
              Khám phá đội xe hiện có
            </router-link>
          </div>
        </div>
      </div>
    </section>
  </div>
</template>
