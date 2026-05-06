<script setup lang="ts">
import { Plus, Refresh } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { onMounted, reactive, ref } from 'vue'
import { createUser, getRoles, getUsers, type RoleSummary, type UserSummary } from '../../api/auth'

const loading = ref(false)
const saving = ref(false)
const dialogVisible = ref(false)
const users = ref<UserSummary[]>([])
const roles = ref<RoleSummary[]>([])

const form = reactive({
  userName: '',
  password: '',
  displayName: '',
  email: '',
  phoneNumber: '',
  roleIds: [] as string[],
})

async function loadData() {
  loading.value = true
  try {
    const [userRows, roleRows] = await Promise.all([getUsers(), getRoles()])
    users.value = userRows
    roles.value = roleRows
  } catch {
    ElMessage.warning('无法加载后台用户，请确认 VITE_AUTH_API_BASE_URL 已指向 Auth 服务')
  } finally {
    loading.value = false
  }
}

function openCreateDialog() {
  form.userName = ''
  form.password = ''
  form.displayName = ''
  form.email = ''
  form.phoneNumber = ''
  form.roleIds = []
  dialogVisible.value = true
}

async function submitCreate() {
  saving.value = true
  try {
    await createUser({
      userName: form.userName,
      password: form.password,
      displayName: form.displayName,
      email: form.email || undefined,
      phoneNumber: form.phoneNumber || undefined,
      roleIds: form.roleIds,
    })
    ElMessage.success('后台用户已创建')
    dialogVisible.value = false
    await loadData()
  } catch {
    ElMessage.error('创建失败，请检查用户名是否重复或接口是否可用')
  } finally {
    saving.value = false
  }
}

onMounted(loadData)
</script>

<template>
  <div class="page">
    <div class="page-header">
      <div>
        <h1 class="page-title">后台用户</h1>
        <p class="page-desc">管理平台运营、财务、风控和技术支持人员账号。</p>
      </div>
      <el-button type="primary" :icon="Plus" @click="openCreateDialog">新增用户</el-button>
    </div>

    <div class="toolbar">
      <el-form inline>
        <el-form-item label="关键词">
          <el-input placeholder="用户名 / 姓名 / 邮箱" style="width: 260px" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select placeholder="全部" style="width: 150px">
            <el-option label="全部" value="" />
            <el-option label="启用" value="Active" />
            <el-option label="锁定" value="Locked" />
            <el-option label="停用" value="Disabled" />
          </el-select>
        </el-form-item>
      </el-form>
      <el-button :icon="Refresh" @click="loadData">刷新</el-button>
    </div>

    <el-card class="content-card" shadow="never">
      <el-table v-loading="loading" :data="users" height="520">
        <el-table-column prop="userName" label="用户名" min-width="150" />
        <el-table-column prop="displayName" label="姓名" min-width="170" />
        <el-table-column prop="email" label="邮箱" min-width="220" />
        <el-table-column label="角色" min-width="220">
          <template #default="{ row }">
            <el-space wrap>
              <el-tag v-for="role in row.roles" :key="role" size="small">{{ role }}</el-tag>
              <span v-if="!row.roles.length" class="muted">未分配</span>
            </el-space>
          </template>
        </el-table-column>
        <el-table-column prop="status" label="状态" width="110">
          <template #default="{ row }">
            <el-tag :type="row.status === 'Active' ? 'success' : 'warning'">{{ row.status }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="createdAtUtc" label="创建时间" width="210" />
        <el-table-column label="操作" width="150" fixed="right">
          <template #default>
            <el-button link type="primary">分配角色</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" title="新增后台用户" width="560px">
      <el-form label-width="96px">
        <el-form-item label="用户名" required>
          <el-input v-model="form.userName" placeholder="例如 ops" />
        </el-form-item>
        <el-form-item label="初始密码" required>
          <el-input v-model="form.password" show-password placeholder="至少 8 位，包含大小写和符号" />
        </el-form-item>
        <el-form-item label="姓名" required>
          <el-input v-model="form.displayName" placeholder="显示在后台顶部的姓名" />
        </el-form-item>
        <el-form-item label="邮箱">
          <el-input v-model="form.email" placeholder="name@company.com" />
        </el-form-item>
        <el-form-item label="手机号">
          <el-input v-model="form.phoneNumber" placeholder="可选" />
        </el-form-item>
        <el-form-item label="角色">
          <el-select v-model="form.roleIds" multiple placeholder="选择角色" style="width: 100%">
            <el-option v-for="role in roles" :key="role.id" :label="role.name" :value="role.id" />
          </el-select>
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submitCreate">创建</el-button>
      </template>
    </el-dialog>
  </div>
</template>
