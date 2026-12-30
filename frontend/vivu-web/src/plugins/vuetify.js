import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import { createVuetify } from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import { vi } from 'vuetify/locale'

export default createVuetify({
  components,
  directives,
  locale: {
    locale: 'vi',
    messages: { vi },
  },
  theme: {
    defaultTheme: 'vivuSqueeze',
    themes: {
      vivuSqueeze: {
        dark: false,
        colors: {
          background: '#176040',
          surface: '#F9F5EC',
          'on-surface': '#132B21',
          primary: '#FFB57A',
          'on-primary': '#47210D',
          secondary: '#176040',
          'on-secondary': '#FCFAF5',
          accent: '#F58E4E',
          info: '#2563EB',
          success: '#168052',
          warning: '#D97706',
          error: '#C83E2B',
        },
      },
    },
  },
  defaults: {
    VTextField: { variant: 'outlined', density: 'comfortable', color: 'secondary', rounded: 'lg' },
    VSelect: { variant: 'outlined', density: 'comfortable', color: 'secondary', rounded: 'lg' },
    VTextarea: { variant: 'outlined', density: 'comfortable', color: 'secondary', rounded: 'lg' },
    VBtn: { rounded: 'lg' },
  },
})
