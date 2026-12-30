import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'

import HomeView from '../views/HomeView.vue'
import VehiclesView from '../views/VehiclesView.vue'
import VehicleDetailView from '../views/VehicleDetailView.vue'
import LoginView from '../views/LoginView.vue'
import RegisterView from '../views/RegisterView.vue'
import ProfileKycView from '../views/ProfileKycView.vue'
import MyTripsView from '../views/MyTripsView.vue'
import ContractDetailView from '../views/ContractDetailView.vue'
import OwnerVehiclesView from '../views/OwnerVehiclesView.vue'
import OwnerScheduleView from '../views/OwnerScheduleView.vue'
import OwnerBookingsView from '../views/OwnerBookingsView.vue'
import OwnerMaintenanceView from '../views/OwnerMaintenanceView.vue'
import AdminDashboardView from '../views/AdminDashboardView.vue'

const routes = [
  { path: '/', name: 'home', component: HomeView },
  { path: '/vehicles', name: 'vehicles', component: VehiclesView },
  { path: '/vehicles/:id', name: 'vehicle-detail', component: VehicleDetailView },
  { path: '/login', name: 'login', component: LoginView, meta: { guestOnly: true } },
  { path: '/register', name: 'register', component: RegisterView, meta: { guestOnly: true } },
  { path: '/profile', name: 'profile', component: ProfileKycView, meta: { requiresAuth: true } },
  { path: '/my-trips', name: 'my-trips', component: MyTripsView, meta: { requiresAuth: true } },
  { path: '/contracts/:bookingId', name: 'contract-detail', component: ContractDetailView, meta: { requiresAuth: true } },
  { path: '/owner/vehicles', name: 'owner-vehicles', component: OwnerVehiclesView, meta: { requiresAuth: true, roles: ['Owner', 'Admin'] } },
  { path: '/owner/schedule', name: 'owner-schedule', component: OwnerScheduleView, meta: { requiresAuth: true, roles: ['Owner', 'Admin'] } },
  { path: '/owner/bookings', name: 'owner-bookings', component: OwnerBookingsView, meta: { requiresAuth: true, roles: ['Owner', 'Admin'] } },
  { path: '/owner/maintenance', name: 'owner-maintenance', component: OwnerMaintenanceView, meta: { requiresAuth: true, roles: ['Owner', 'Admin'] } },
  { path: '/admin', name: 'admin', component: AdminDashboardView, meta: { requiresAuth: true, roles: ['Admin'] } },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior() {
    return { top: 0 }
  },
})

router.beforeEach((to) => {
  const auth = useAuthStore()
  if (to.meta.guestOnly && auth.isAuthenticated) {
    return { name: 'home' }
  }
  if (to.meta.requiresAuth && !auth.isAuthenticated) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }
  if (to.meta.roles && !to.meta.roles.includes(auth.user?.role)) {
    return { name: 'home' }
  }
  return true
})

export default router
