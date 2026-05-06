<script setup lang="ts">
import { Lock, User } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const route = useRoute()
const authStore = useAuthStore()
const loading = ref(false)

const form = reactive({
  userName: 'admin',
  password: 'Admin@123456',
})

async function submit() {
  loading.value = true
  try {
    await authStore.signIn(form.userName, form.password)
    ElMessage.success('登录成功')
    router.replace(String(route.query.redirect ?? '/dashboard'))
  } catch {
    ElMessage.error('登录失败，请确认 Auth 服务地址和账号密码')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="login-page">
    <section class="login-visual">
      <div class="visual-content">
        <div class="product-mark">OTC</div>
        <h1>Micro OTC Acquisition</h1>
        <p>面向商户接入、渠道进件、账户托管、收单订单和结算运营的统一管理平台。</p>
        <div class="visual-metrics">
          <div>
            <strong>14</strong>
            <span>微服务模块</span>
          </div>
          <div>
            <strong>3</strong>
            <span>基础设施资源</span>
          </div>
          <div>
            <strong>RBAC</strong>
            <span>权限模型</span>
          </div>
        </div>
      </div>
    </section>

    <section class="login-panel">
      <div class="login-card">
        <div class="login-header">
          <h2>总后台登录</h2>
          <p>使用平台管理员账号进入运营后台</p>
        </div>

        <el-form size="large" @submit.prevent>
          <el-form-item>
            <el-input v-model="form.userName" :prefix-icon="User" placeholder="用户名" />
          </el-form-item>
          <el-form-item>
            <el-input
              v-model="form.password"
              :prefix-icon="Lock"
              placeholder="密码"
              show-password
              type="password"
              @keyup.enter="submit"
            />
          </el-form-item>
          <el-button class="login-button" type="primary" :loading="loading" @click="submit">
            登录
          </el-button>
        </el-form>

        <el-alert
          class="login-tip"
          type="info"
          :closable="false"
          show-icon
          title="默认账号 admin / Admin@123456"
        />
      </div>
    </section>
  </div>
</template>

<style scoped>
.login-page {
  min-height: 100vh;
  display: grid;
  grid-template-columns: minmax(560px, 1fr) 480px;
  background: #ffffff;
}

.login-visual {
  position: relative;
  display: flex;
  align-items: center;
  padding: 72px;
  overflow: hidden;
  background:
    linear-gradient(rgba(13, 30, 58, 0.76), rgba(13, 30, 58, 0.68)),
    url('https://images.unsplash.com/photo-1551288049-bebda4e38f71?auto=format&fit=crop&w=1800&q=80')
      center/cover;
}

.visual-content {
  width: 660px;
  color: #ffffff;
}

.product-mark {
  width: 56px;
  height: 56px;
  display: grid;
  place-items: center;
  border-radius: 10px;
  color: #10213d;
  background: #9bd8ff;
  font-weight: 900;
}

.visual-content h1 {
  margin: 28px 0 14px;
  font-size: 42px;
  line-height: 1.14;
}

.visual-content p {
  width: 560px;
  max-width: 100%;
  margin: 0;
  color: #d7e2f3;
  font-size: 17px;
  line-height: 1.8;
}

.visual-metrics {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 16px;
  margin-top: 48px;
}

.visual-metrics div {
  padding: 18px;
  border: 1px solid rgba(255, 255, 255, 0.22);
  border-radius: 8px;
  background: rgba(255, 255, 255, 0.1);
}

.visual-metrics strong,
.visual-metrics span {
  display: block;
}

.visual-metrics strong {
  font-size: 24px;
}

.visual-metrics span {
  margin-top: 6px;
  color: #bed0e8;
  font-size: 13px;
}

.login-panel {
  display: flex;
  align-items: center;
  justify-content: center;
  padding: 48px;
  background: #f7f9fc;
}

.login-card {
  width: 100%;
  padding: 34px;
  border: 1px solid #e5e7eb;
  border-radius: 8px;
  background: #ffffff;
  box-shadow: 0 18px 46px rgba(16, 24, 40, 0.08);
}

.login-header {
  margin-bottom: 26px;
}

.login-header h2 {
  margin: 0;
  color: #101828;
  font-size: 24px;
}

.login-header p {
  margin: 8px 0 0;
  color: #667085;
}

.login-button {
  width: 100%;
}

.login-tip {
  margin-top: 18px;
}
</style>
