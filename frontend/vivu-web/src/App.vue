<script setup>
import { onMounted } from 'vue'
import Navbar from './components/Navbar.vue'
import Footer from './components/Footer.vue'
import { useAuthStore } from './stores/auth'

const auth = useAuthStore()

onMounted(() => {
  if (auth.token) {
    auth.refreshProfile().catch(() => {})
  }
})
</script>

<template>
  <v-app>
    <Navbar />
    <main id="main" style="min-height: calc(100dvh - 200px);">
      <router-view />
    </main>
    <Footer />
  </v-app>
</template>
