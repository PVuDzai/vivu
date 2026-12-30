<template>
  <footer class="vv-footer">
    <div class="vv-container">
      <div class="vv-footer__mast" aria-hidden="true">Vi Vu</div>
      <div class="vv-footer__bar">
        <p>Chốt lịch gọn, vi vu trọn hành trình. Nền tảng cho thuê xe tự lái P2P và quản lý lịch trình.</p>
        <div class="d-flex flex-wrap ga-4">
          <router-link to="/vehicles" style="font-weight: 700;">Tìm xe trống</router-link>
          <router-link to="/profile" style="font-weight: 700;">Đăng ký làm chủ xe</router-link>
          <router-link to="/my-trips" style="font-weight: 700;">Hợp đồng và chuyến đi</router-link>
        </div>
      </div>
      <p style="margin-top: var(--space-sm); font-size: var(--text-xs); color: var(--color-muted);">
        Ảnh minh họa tạm từ Unsplash (thay bằng ảnh xe thực tế của chủ xe trong mục Quản lý đội xe).
      </p>
    </div>
  </footer>
</template>
