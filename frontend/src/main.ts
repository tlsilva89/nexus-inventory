import { createApp } from 'vue'
import { createPinia } from 'pinia'
import Toast from 'vue-toastification'

import router from './router'
import { useAuthStore } from './store/auth.store'
import App from './App.vue'
import './style.css'

const app   = createApp(App)
const pinia = createPinia()

app.use(pinia)
app.use(router)
app.use(Toast, {
  position: 'top-right',
  timeout: 3500,
  closeOnClick: true,
  pauseOnHover: true,
  draggable: false,
  transition: 'Vue-Toastification__fade',
  maxToasts: 5,
  newestOnTop: true
})

const auth = useAuthStore()
auth.init()

app.mount('#app')
