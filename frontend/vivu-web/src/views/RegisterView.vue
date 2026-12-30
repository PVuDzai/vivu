<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const auth = useAuthStore()

const form = ref({
  username: '',
  email: '',
  fullName: '',
  phone: '',
  password: '',
})
const loading = ref(false)
const errorMessage = ref('')

async function handleRegister() {
  loading.value = true
  errorMessage.value = ''
  try {
    await auth.register(form.value)
    router.push('/profile')
  } catch (err) {
    errorMessage.value = err.response?.data?.message || 'Đăng ký thất bại. Vui lòng kiểm tra thông tin.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <section class="vv-page">
    <div class="vv-container" style="max-width: 540px;">
      <div class="vv-card-surface">
        <h1 style="font-size: 2rem; margin-bottom: var(--space-xs);">Tạo tài khoản Vi Vu</h1>
        <p style="color: var(--color-card-muted); margin-bottom: var(--space-lg);">
          Bắt đầu hành trình thuê xe tự lái hoặc chia sẻ xe của bạn ngay hôm nay.
        </p>

        <v-alert v-if="errorMessage" type="error" variant="tonal" rounded="lg" class="mb-4">
          {{ errorMessage }}
        </v-alert>

        <form @submit.prevent="handleRegister">
          <v-text-field v-model="form.fullName" label="Họ và tên" required class="mb-3" hide-details="auto" />
          <v-text-field v-model="form.username" label="Tên đăng nhập" required class="mb-3" hide-details="auto" />
          <v-text-field v-model="form.email" label="Email" type="email" required class="mb-3" hide-details="auto" />
          <v-text-field v-model="form.phone" label="Số điện thoại" class="mb-3" hide-details="auto" />
          <v-text-field v-model="form.password" label="Mật khẩu (tối thiểu 6 ký tự)" type="password" required class="mb-5" hide-details="auto" />

          <button type="submit" class="vv-btn vv-btn--primary" style="width: 100%;" :disabled="loading" :aria-busy="loading">
            {{ loading ? 'Đang tạo tài khoản...' : 'Đăng ký tài khoản' }}
          </button>
        </form>

        <p style="font-size: var(--text-sm); color: var(--color-card-muted); margin-top: var(--space-md);">
          Đã có tài khoản?
          <router-link to="/login" style="font-weight: 700; text-decoration: underline;">Đăng nhập ngay</router-link>
        </p>
      </div>
    </div>
  </section>
</template>
