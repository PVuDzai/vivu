<script setup>
import { resolveMediaUrl } from '../api/axios'
import { formatVnd } from '../utils/format'

defineProps({
  vehicle: {
    type: Object,
    required: true,
  },
})

const fallbackImage = 'https://images.unsplash.com/photo-1549317661-bd32c8ce0db2?w=1200&auto=format&fit=crop'
</script>

<template>
  <router-link :to="`/vehicles/${vehicle.id}`" class="vv-vehicle-tile">
    <div class="vv-vehicle-tile__media">
      <img
        :src="resolveMediaUrl(vehicle.primaryImage) || fallbackImage"
        :alt="`${vehicle.brand} ${vehicle.model} ${vehicle.year}`"
        loading="lazy"
      />
    </div>
    <div class="vv-vehicle-tile__body">
      <div class="d-flex align-start justify-space-between ga-2">
        <h3 class="vv-vehicle-tile__title">{{ vehicle.brand }} {{ vehicle.model }}</h3>
        <span class="vv-chip">{{ vehicle.year }}</span>
      </div>

      <div class="vv-spec-list">
        <span class="vv-chip">{{ vehicle.bodyType }}</span>
        <span class="vv-chip">{{ vehicle.seats }} chỗ</span>
        <span class="vv-chip">{{ vehicle.transmission === 'Auto' ? 'Số tự động' : 'Số sàn' }}</span>
        <span class="vv-chip">{{ vehicle.locationCity }}</span>
      </div>

      <div class="d-flex align-end justify-space-between mt-auto pt-2" style="border-top: var(--rule-hair) solid var(--color-rule);">
        <div>
          <span class="vv-vehicle-tile__price">{{ formatVnd(vehicle.pricePerDay) }}</span>
          <span style="font-size: var(--text-xs); color: var(--color-muted); margin-left: 4px;">/ ngày</span>
        </div>
        <div v-if="vehicle.averageRating" class="d-flex align-center ga-1" style="font-weight: 700; font-size: var(--text-sm);">
          <v-icon icon="mdi-star" size="18" color="primary" aria-hidden="true" />
          <span>{{ vehicle.averageRating }}</span>
        </div>
      </div>
    </div>
  </router-link>
</template>
