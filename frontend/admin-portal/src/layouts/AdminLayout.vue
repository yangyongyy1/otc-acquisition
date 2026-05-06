<script setup lang="ts">
import {
  Bell,
  Connection,
  CreditCard,
  DataLine,
  Fold,
  Grid,
  House,
  Key,
  Money,
  Operation,
  Setting,
  Tickets,
  User,
  UserFilled,
} from '@element-plus/icons-vue'
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()
const collapsed = ref(false)

const activeMenu = computed(() => route.path)
const currentTitle = computed(() => String(route.meta.title ?? '工作台'))

const menus = [
  { index: '/dashboard', title: '工作台', icon: House },
  { index: '/merchants', title: '商户管理', icon: Grid },
  { index: '/merchant-users', title: '商户用户', icon: User },
  { index: '/channels', title: '渠道管理', icon: Connection },
  { index: '/onboarding', title: '进件管理', icon: Tickets },
  { index: '/accounts', title: '账户账务', icon: CreditCard },
  { index: '/orders', title: '订单管理', icon: DataLine },
  { index: '/pricing-routing', title: '费率路由', icon: Operation },
  { index: '/settlements', title: '结算管理', icon: Money },
]

function handleCommand(command: string) {
  if (command === 'logout') {
    authStore.signOut()
    router.replace('/login')
  }
}
</script>

<template>
  <el-container class="admin-layout">
    <el-aside class="admin-sidebar" :width="collapsed ? '72px' : '232px'">
      <div class="brand" :class="{ collapsed }">
        <div class="brand-mark">OTC</div>
        <div v-if="!collapsed" class="brand-text">
          <strong>收单总后台</strong>
          <span>Micro OTC Platform</span>
        </div>
      </div>

      <el-scrollbar height="calc(100vh - 76px)">
        <el-menu
          :collapse="collapsed"
          :default-active="activeMenu"
          :router="true"
          background-color="#111827"
          text-color="#aab4c3"
          active-text-color="#ffffff"
        >
          <el-menu-item v-for="item in menus" :key="item.index" :index="item.index">
            <el-icon><component :is="item.icon" /></el-icon>
            <template #title>{{ item.title }}</template>
          </el-menu-item>

          <el-sub-menu index="/system">
            <template #title>
              <el-icon><Setting /></el-icon>
              <span>系统管理</span>
            </template>
            <el-menu-item index="/system/users">
              <el-icon><UserFilled /></el-icon>
              <template #title>后台用户</template>
            </el-menu-item>
            <el-menu-item index="/system/roles">
              <el-icon><Key /></el-icon>
              <template #title>角色权限</template>
            </el-menu-item>
            <el-menu-item index="/system/audit">
              <el-icon><Tickets /></el-icon>
              <template #title>系统审计</template>
            </el-menu-item>
          </el-sub-menu>
        </el-menu>
      </el-scrollbar>
    </el-aside>

    <el-container>
      <el-header class="admin-header">
        <div class="header-left">
          <el-button text :icon="Fold" @click="collapsed = !collapsed" />
          <el-breadcrumb separator="/">
            <el-breadcrumb-item>总后台</el-breadcrumb-item>
            <el-breadcrumb-item>{{ currentTitle }}</el-breadcrumb-item>
          </el-breadcrumb>
        </div>

        <div class="header-right">
          <el-button :icon="Bell" circle />
          <el-dropdown trigger="click" @command="handleCommand">
            <div class="user-entry">
              <el-avatar :size="32">{{ authStore.user?.displayName?.slice(0, 1) ?? 'A' }}</el-avatar>
              <div class="user-meta">
                <strong>{{ authStore.user?.displayName ?? 'Administrator' }}</strong>
                <span>{{ authStore.user?.roles?.[0] ?? 'Platform' }}</span>
              </div>
            </div>
            <template #dropdown>
              <el-dropdown-menu>
                <el-dropdown-item disabled>账号信息</el-dropdown-item>
                <el-dropdown-item command="logout">退出登录</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
      </el-header>

      <el-main class="admin-main">
        <router-view />
      </el-main>
    </el-container>
  </el-container>
</template>

<style scoped>
.admin-layout {
  height: 100vh;
  background: #f5f7fb;
}

.admin-sidebar {
  overflow: hidden;
  background: #111827;
  transition: width 0.18s ease;
}

.brand {
  height: 76px;
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 0 18px;
  border-bottom: 1px solid rgba(255, 255, 255, 0.08);
}

.brand.collapsed {
  justify-content: center;
  padding: 0;
}

.brand-mark {
  width: 38px;
  height: 38px;
  display: grid;
  place-items: center;
  flex: 0 0 auto;
  border-radius: 8px;
  color: #111827;
  background: #8bd3ff;
  font-size: 13px;
  font-weight: 800;
}

.brand-text strong,
.brand-text span {
  display: block;
}

.brand-text strong {
  color: #ffffff;
  font-size: 15px;
}

.brand-text span {
  margin-top: 2px;
  color: #8a96a8;
  font-size: 12px;
}

.admin-sidebar :deep(.el-menu) {
  border-right: 0;
}

.admin-sidebar :deep(.el-menu-item),
.admin-sidebar :deep(.el-sub-menu__title) {
  height: 44px;
  margin: 4px 10px;
  border-radius: 6px;
}

.admin-sidebar :deep(.el-menu-item.is-active) {
  background: #2563eb;
}

.admin-header {
  height: 64px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 0 24px;
  border-bottom: 1px solid #e5e7eb;
  background: #ffffff;
}

.header-left,
.header-right,
.user-entry {
  display: flex;
  align-items: center;
  gap: 14px;
}

.user-entry {
  cursor: pointer;
}

.user-meta strong,
.user-meta span {
  display: block;
  line-height: 1.2;
}

.user-meta strong {
  color: #101828;
  font-size: 13px;
}

.user-meta span {
  margin-top: 3px;
  color: #667085;
  font-size: 12px;
}

.admin-main {
  height: calc(100vh - 64px);
  overflow: auto;
  padding: 20px 24px 28px;
}
</style>
