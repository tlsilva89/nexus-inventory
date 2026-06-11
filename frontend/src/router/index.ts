import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '@/store/auth.store'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/dashboard' },

    // Auth (público)
    { path: '/login',            component: () => import('@/pages/LoginPage.vue'),            meta: { public: true } },
    { path: '/register',         component: () => import('@/pages/RegisterPage.vue'),         meta: { public: true } },
    { path: '/recover-password', component: () => import('@/pages/RecoverPasswordPage.vue'),  meta: { public: true } },

    // App (protegido)
    {
      path: '/',
      component: () => import('@/components/layout/AppLayout.vue'),
      children: [
        { path: 'dashboard',  name: 'dashboard',  component: () => import('@/pages/DashboardPage.vue') },
        { path: 'inventory',  name: 'inventory',  component: () => import('@/pages/InventoryPage.vue') },
        { path: 'movements',  name: 'movements',  component: () => import('@/pages/MovementsPage.vue') },
        { path: 'reports',    name: 'reports',    component: () => import('@/pages/ReportsPage.vue') },
        { path: 'locations',  name: 'locations',  component: () => import('@/pages/LocationsPage.vue') },
      ]
    }
  ]
})

router.beforeEach((to, _from, next) => {
  const auth = useAuthStore()
  if (!to.meta.public && !auth.isAuthenticated) return next('/login')
  if (to.meta.public && auth.isAuthenticated && to.path !== '/') return next('/dashboard')
  next()
})

export default router
