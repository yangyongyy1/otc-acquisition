import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const routes: RouteRecordRaw[] = [
  {
    path: '/login',
    name: 'Login',
    component: () => import('../views/LoginView.vue'),
    meta: { public: true },
  },
  {
    path: '/',
    component: () => import('../layouts/AdminLayout.vue'),
    redirect: '/dashboard',
    children: [
      {
        path: 'dashboard',
        name: 'Dashboard',
        component: () => import('../views/DashboardView.vue'),
        meta: { title: '工作台' },
      },
      {
        path: 'merchants',
        name: 'Merchants',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '商户管理', module: 'Merchant' },
      },
      {
        path: 'merchant-users',
        name: 'MerchantUsers',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '商户用户', module: 'Customer' },
      },
      {
        path: 'channels',
        name: 'Channels',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '渠道管理', module: 'Channel' },
      },
      {
        path: 'onboarding',
        name: 'Onboarding',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '进件管理', module: 'Onboarding' },
      },
      {
        path: 'accounts',
        name: 'Accounts',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '账户账务', module: 'Ledger' },
      },
      {
        path: 'orders',
        name: 'Orders',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '订单管理', module: 'Payment' },
      },
      {
        path: 'pricing-routing',
        name: 'PricingRouting',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '费率路由', module: 'Pricing / Routing' },
      },
      {
        path: 'settlements',
        name: 'Settlements',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '结算管理', module: 'Settlement' },
      },
      {
        path: 'system/users',
        name: 'SystemUsers',
        component: () => import('../views/system/UserManagementView.vue'),
        meta: { title: '后台用户' },
      },
      {
        path: 'system/roles',
        name: 'SystemRoles',
        component: () => import('../views/system/RoleManagementView.vue'),
        meta: { title: '角色权限' },
      },
      {
        path: 'system/audit',
        name: 'SystemAudit',
        component: () => import('../views/PlaceholderView.vue'),
        meta: { title: '系统审计', module: 'Audit' },
      },
    ],
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

router.beforeEach((to) => {
  const authStore = useAuthStore()

  if (!to.meta.public && !authStore.isAuthenticated) {
    return { path: '/login', query: { redirect: to.fullPath } }
  }

  if (to.path === '/login' && authStore.isAuthenticated) {
    return { path: '/dashboard' }
  }
})

export default router
