<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const auth = useAuthStore()
const mobileDrawer = ref(false)

function handleLogout() {
  auth.logout()
  mobileDrawer.value = false
  router.push('/')
}
</script>

<template>
  <header class="vv-nav">
    <a class="vv-skip" href="#main">Đi tới nội dung chính</a>
    <div class="vv-container vv-nav__inner">
      <router-link to="/" class="vv-wordmark" aria-label="Vi Vu Trang chủ">
        <v-icon icon="mdi-car-convertible" size="28" aria-hidden="true" />
        <span>Vi Vu</span>
      </router-link>

      <nav class="vv-nav__links" aria-label="Điều hướng chính">
        <router-link to="/vehicles" class="vv-pill-link">Tìm xe</router-link>
        <router-link v-if="auth.isAuthenticated" to="/my-trips" class="vv-pill-link">Chuyến đi</router-link>
        <router-link v-if="auth.isOwner" to="/owner/vehicles" class="vv-pill-link">Đội xe</router-link>
        <router-link v-if="auth.isOwner" to="/owner/schedule" class="vv-pill-link">Lịch trình</router-link>
        <router-link v-if="auth.isOwner" to="/owner/bookings" class="vv-pill-link">Đơn thuê</router-link>
        <router-link v-if="auth.isOwner" to="/owner/maintenance" class="vv-pill-link">Bảo dưỡng</router-link>
        <router-link v-if="auth.isAdmin" to="/admin" class="vv-pill-link">Quản trị</router-link>
      </nav>

      <div class="d-flex align-center ga-2">
        <template v-if="auth.isAuthenticated">
          <v-menu>
            <template #activator="{ props }">
              <button type="button" class="vv-pill-link" v-bind="props">
                <v-icon icon="mdi-account-circle-outline" size="20" aria-hidden="true" />
                <span class="vv-user-name">{{ auth.user?.fullName || auth.user?.username }}</span>
              </button>
            </template>
            <v-list bg-color="surface" density="comfortable" rounded="lg">
              <v-list-item to="/profile" prepend-icon="mdi-card-account-details-outline" title="Hồ sơ và xác minh KYC" />
              <v-list-item to="/my-trips" prepend-icon="mdi-map-marker-path" title="Chuyến đi của tôi" />
              <v-divider class="my-1" />
              <v-list-item prepend-icon="mdi-logout" title="Đăng xuất" @click="handleLogout" />
            </v-list>
          </v-menu>
        </template>
        <template v-else>
          <router-link to="/login" class="vv-pill-link">Đăng nhập</router-link>
          <router-link to="/register" class="vv-btn vv-btn--primary" style="min-height: 44px; padding: 0 18px;">
            Đăng ký
          </router-link>
        </template>

        <button
          type="button"
          class="vv-pill-link vv-mobile-menu-btn"
          aria-label="Mở menu"
          @click="mobileDrawer = !mobileDrawer"
        >
          <v-icon icon="mdi-menu" size="22" aria-hidden="true" />
        </button>
      </div>
    </div>

    <v-navigation-drawer v-model="mobileDrawer" temporary location="right" color="surface">
      <v-list nav>
        <v-list-item to="/" title="Trang chủ" prepend-icon="mdi-home-outline" @click="mobileDrawer = false" />
        <v-list-item to="/vehicles" title="Tìm xe tự lái" prepend-icon="mdi-car-search" @click="mobileDrawer = false" />
        <template v-if="auth.isAuthenticated">
          <v-list-item to="/my-trips" title="Chuyến đi của tôi" prepend-icon="mdi-map-marker-path" @click="mobileDrawer = false" />
          <v-list-item to="/profile" title="Hồ sơ và KYC" prepend-icon="mdi-card-account-details-outline" @click="mobileDrawer = false" />
        </template>
        <template v-if="auth.isOwner">
          <v-divider class="my-2" />
          <v-list-item to="/owner/vehicles" title="Đội xe của tôi" prepend-icon="mdi-garage" @click="mobileDrawer = false" />
          <v-list-item to="/owner/schedule" title="Lịch trình đội xe" prepend-icon="mdi-calendar-month" @click="mobileDrawer = false" />
          <v-list-item to="/owner/bookings" title="Đơn đặt xe" prepend-icon="mdi-clipboard-text-clock" @click="mobileDrawer = false" />
          <v-list-item to="/owner/maintenance" title="Quản lý bảo dưỡng" prepend-icon="mdi-wrench" @click="mobileDrawer = false" />
        </template>
        <template v-if="auth.isAdmin">
          <v-divider class="my-2" />
          <v-list-item to="/admin" title="Bảng quản trị Admin" prepend-icon="mdi-shield-crown-outline" @click="mobileDrawer = false" />
        </template>
      </v-list>
    </v-navigation-drawer>
  </header>
</template>
