<script setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const route = useRoute()
const auth = useAuthStore()

const username = ref('')
const password = ref('')
const loading = ref(false)
const errorMessage = ref('')

const demoAccounts = [
  { label: 'Admin', user: 'admin', pass: 'Admin@123' },
  { label: 'Chủ xe phổ thông (chuxe1)', user: 'chuxe1', pass: '123456' },
  { label: 'Chủ xe sang (chuxe6)', user: 'chuxe6', pass: '123456' },
  { label: 'Chủ xe điện (chuxe3)', user: 'chuxe3', pass: '123456' },
  { label: 'Người thuê (đã KYC)', user: 'khach1', pass: '123456' },
  { label: 'Người thuê (chờ KYC)', user: 'khach2', pass: '123456' },
]

function fillDemo(acc) {
  username.value = acc.user
  password.value = acc.pass
}

async function handleLogin() {
  loading.value = true
  errorMessage.value = ''
  try {
    const user = await auth.login(username.value, password.value)
    const redirect = route.query.redirect
    if (redirect) {
      router.push(String(redirect))
    } else if (user.role === 'Admin') {
      router.push('/admin')
    } else if (user.role === 'Owner') {
      router.push('/owner/schedule')
    } else {
      router.push('/vehicles')
    }
  } catch (err) {
    errorMessage.value = err.response?.data?.message || 'Đăng nhập thất bại. Vui lòng kiểm tra lại.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <section class="vv-page">
    <div class="vv-container" style="max-width: 520px;">
      <div class="vv-card-surface">
        <h1 style="font-size: 2rem; margin-bottom: var(--space-xs);">Đăng nhập Vi Vu</h1>
        <p style="color: var(--color-card-muted); margin-bottom: var(--space-lg);">
          Đăng nhập để đặt xe tự lái, ký hợp đồng hoặc quản lý đội xe của bạn.
        </p>

        <v-alert v-if="errorMessage" type="error" variant="tonal" rounded="lg" class="mb-4">
          {{ errorMessage }}
        </v-alert>

        <form @submit.prevent="handleLogin">
          <v-text-field
            v-model="username"
            label="Tên đăng nhập hoặc Email"
            required
            class="mb-3"
            hide-details="auto"
          />
          <v-text-field
            v-model="password"
            label="Mật khẩu"
            type="password"
            required
            class="mb-5"
            hide-details="auto"
          />

          <button type="submit" class="vv-btn vv-btn--primary" style="width: 100%;" :disabled="loading" :aria-busy="loading">
            {{ loading ? 'Đang xác thực...' : 'Đăng nhập' }}
          </button>
        </form>

        <v-divider class="my-5" />

        <p style="font-size: var(--text-sm); font-weight: 700; color: var(--color-card-muted); margin-bottom: var(--space-xs);">
          Điền nhanh tài khoản mẫu để kiểm thử
        </p>
        <div class="d-flex flex-wrap ga-2 mb-4">
          <v-chip
            v-for="acc in demoAccounts"
            :key="acc.user"
            color="secondary"
            variant="tonal"
            @click="fillDemo(acc)"
          >
            {{ acc.label }} ({{ acc.user }})
          </v-chip>
        </div>

        <p style="font-size: var(--text-sm); color: var(--color-card-muted);">
          Chưa có tài khoản?
          <router-link to="/register" style="font-weight: 700; text-decoration: underline;">Tạo tài khoản mới</router-link>
        </p>
      </div>
    </div>
  </section>
</template>
