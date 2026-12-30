<script setup>
import { ref, onMounted } from 'vue'

const emit = defineEmits(['signed'])
const props = defineProps({
  label: { type: String, default: 'Ký tên trực tiếp tại khung bên dưới' },
  loading: { type: Boolean, default: false },
})

const canvasRef = ref(null)
const isDrawing = ref(false)
const hasStroke = ref(false)

onMounted(() => {
  clear()
})

function getPoint(e) {
  const rect = canvasRef.value.getBoundingClientRect()
  const clientX = e.touches ? e.touches[0].clientX : e.clientX
  const clientY = e.touches ? e.touches[0].clientY : e.clientY
  return {
    x: (clientX - rect.left) * (canvasRef.value.width / rect.width),
    y: (clientY - rect.top) * (canvasRef.value.height / rect.height),
  }
}

function startDraw(e) {
  e.preventDefault()
  isDrawing.value = true
  const ctx = canvasRef.value.getContext('2d')
  const { x, y } = getPoint(e)
  ctx.beginPath()
  ctx.moveTo(x, y)
}

function draw(e) {
  if (!isDrawing.value) return
  e.preventDefault()
  const ctx = canvasRef.value.getContext('2d')
  const { x, y } = getPoint(e)
  ctx.lineWidth = 2.6
  ctx.lineCap = 'round'
  ctx.strokeStyle = '#132B21'
  ctx.lineTo(x, y)
  ctx.stroke()
  hasStroke.value = true
}

function stopDraw() {
  isDrawing.value = false
}

function clear() {
  const canvas = canvasRef.value
  if (!canvas) return
  const ctx = canvas.getContext('2d')
  ctx.fillStyle = '#FFFFFF'
  ctx.fillRect(0, 0, canvas.width, canvas.height)
  hasStroke.value = false
}

function confirmSign() {
  if (!hasStroke.value) return
  const dataUrl = canvasRef.value.toDataURL('image/png')
  emit('signed', dataUrl)
}
</script>

<template>
  <div>
    <p style="font-weight: 700; margin-bottom: var(--space-xs);">{{ props.label }}</p>
    <canvas
      ref="canvasRef"
      width="560"
      height="180"
      aria-label="Khung vẽ chữ ký điện tử"
      style="width: 100%; height: 180px; border: 2px dashed var(--color-card-rule); border-radius: var(--radius-control); background: var(--color-card); touch-action: none; cursor: crosshair;"
      @mousedown="startDraw"
      @mousemove="draw"
      @mouseup="stopDraw"
      @mouseleave="stopDraw"
      @touchstart="startDraw"
      @touchmove="draw"
      @touchend="stopDraw"
    />
    <div class="d-flex ga-3 mt-3">
      <button type="button" class="vv-btn vv-btn--primary" :disabled="!hasStroke || loading" :aria-busy="loading" @click="confirmSign">
        {{ loading ? 'Đang lưu chữ ký...' : 'Xác nhận chữ ký điện tử' }}
      </button>
      <button type="button" class="vv-btn vv-btn--on-card" @click="clear">
        Xóa ký lại
      </button>
    </div>
  </div>
</template>
