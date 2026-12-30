export function formatVnd(amount) {
  if (amount === null || amount === undefined || Number.isNaN(Number(amount))) return '0 đ'
  return `${Math.round(Number(amount)).toLocaleString('vi-VN')} đ`
}

export function formatShortPrice(amount) {
  const num = Number(amount || 0)
  if (num >= 1000000) {
    const val = (num / 1000000).toFixed(num % 1000000 === 0 ? 0 : 2).replace(/\.?0+$/, '')
    return `${val}tr`
  }
  return `${Math.round(num / 1000)}k`
}

export function formatDateTime(value) {
  if (!value) return 'Chưa có'
  const d = new Date(value)
  if (Number.isNaN(d.getTime())) return String(value)
  return d.toLocaleString('vi-VN', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  })
}

export function formatDateOnly(value) {
  if (!value) return 'Chưa cập nhật'
  const d = new Date(value)
  if (Number.isNaN(d.getTime())) return String(value)
  return d.toLocaleDateString('vi-VN')
}

export const BOOKING_STATUS_MAP = {
  Pending: { label: 'Chờ chủ xe duyệt', color: 'warning' },
  Approved: { label: 'Đã duyệt, chờ cọc', color: 'info' },
  Confirmed: { label: 'Đã cọc, chờ nhận xe', color: 'success' },
  InProgress: { label: 'Đang thuê xe', color: 'secondary' },
  Completed: { label: 'Đã hoàn thành', color: 'success' },
  Cancelled: { label: 'Đã hủy', color: 'error' },
}

export const KYC_STATUS_MAP = {
  Unverified: { label: 'Chưa xác minh', color: 'grey' },
  Pending: { label: 'Chờ duyệt KYC', color: 'warning' },
  Verified: { label: 'Đã xác minh', color: 'success' },
  Rejected: { label: 'Bị từ chối', color: 'error' },
}

export const CONTRACT_STATUS_MAP = {
  Draft: { label: 'Chờ ký 2 bên', color: 'warning' },
  Signed: { label: 'Đã ký, sẵn sàng giao xe', color: 'info' },
  Active: { label: 'Đang giao xe', color: 'secondary' },
  Closed: { label: 'Đã tất toán', color: 'success' },
  Disputed: { label: 'Đang khiếu nại', color: 'error' },
}

export const MAINT_STATUS_MAP = {
  Scheduled: { label: 'Đã lên lịch', color: 'warning' },
  InProgress: { label: 'Đang bảo dưỡng', color: 'info' },
  Completed: { label: 'Đã hoàn thành', color: 'success' },
  Cancelled: { label: 'Đã hủy', color: 'error' },
}

export const MAINT_TYPE_LABELS = {
  Routine: 'Bảo dưỡng định kỳ',
  Repair: 'Sửa chữa',
  Inspection: 'Đăng kiểm',
  TireBattery: 'Lốp và ắc quy / pin',
}
