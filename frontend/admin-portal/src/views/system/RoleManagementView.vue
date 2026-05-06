<script setup lang="ts">
import { Plus, Refresh } from '@element-plus/icons-vue'
import { ElMessage } from 'element-plus'
import { onMounted, reactive, ref } from 'vue'
import {
  assignRolePermissions,
  createRole,
  getPermissions,
  getRoles,
  type PermissionSummary,
  type RoleSummary,
} from '../../api/auth'

const loading = ref(false)
const roleDialogVisible = ref(false)
const permissionDialogVisible = ref(false)
const saving = ref(false)
const roles = ref<RoleSummary[]>([])
const permissions = ref<PermissionSummary[]>([])
const currentRole = ref<RoleSummary | null>(null)

const roleForm = reactive({
  code: '',
  name: '',
  description: '',
  scope: 'Platform' as 'Platform' | 'Merchant',
})

const permissionForm = reactive({
  permissionIds: [] as string[],
})

async function loadData() {
  loading.value = true
  try {
    const [roleRows, permissionRows] = await Promise.all([getRoles(), getPermissions()])
    roles.value = roleRows
    permissions.value = permissionRows
  } catch {
    ElMessage.warning('无法加载角色权限，请确认 Auth 服务已启动')
  } finally {
    loading.value = false
  }
}

function openRoleDialog() {
  roleForm.code = ''
  roleForm.name = ''
  roleForm.description = ''
  roleForm.scope = 'Platform'
  roleDialogVisible.value = true
}

async function submitRole() {
  saving.value = true
  try {
    await createRole({ ...roleForm, merchantId: null })
    ElMessage.success('角色已创建')
    roleDialogVisible.value = false
    await loadData()
  } catch {
    ElMessage.error('创建失败，请检查角色编码是否重复')
  } finally {
    saving.value = false
  }
}

function openPermissionDialog(role: RoleSummary) {
  currentRole.value = role
  permissionForm.permissionIds = permissions.value
    .filter((permission) => role.permissions.includes(permission.code))
    .map((permission) => permission.id)
  permissionDialogVisible.value = true
}

async function submitPermissions() {
  if (!currentRole.value) {
    return
  }

  saving.value = true
  try {
    await assignRolePermissions(currentRole.value.id, permissionForm.permissionIds)
    ElMessage.success('权限已更新')
    permissionDialogVisible.value = false
    await loadData()
  } catch {
    ElMessage.error('保存失败，请稍后重试')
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
        <h1 class="page-title">角色权限</h1>
        <p class="page-desc">维护平台后台角色，控制用户可访问的业务能力。</p>
      </div>
      <el-button type="primary" :icon="Plus" @click="openRoleDialog">新增角色</el-button>
    </div>

    <div class="toolbar">
      <el-form inline>
        <el-form-item label="角色编码">
          <el-input placeholder="SUPER_ADMIN / OPERATOR" style="width: 260px" />
        </el-form-item>
        <el-form-item label="权限域">
          <el-select placeholder="全部" style="width: 150px">
            <el-option label="全部" value="" />
            <el-option label="平台" value="Platform" />
            <el-option label="商户" value="Merchant" />
          </el-select>
        </el-form-item>
      </el-form>
      <el-button :icon="Refresh" @click="loadData">刷新</el-button>
    </div>

    <el-card class="content-card" shadow="never">
      <el-table v-loading="loading" :data="roles" height="520">
        <el-table-column prop="code" label="角色编码" min-width="160" />
        <el-table-column prop="name" label="角色名称" min-width="180" />
        <el-table-column prop="scope" label="权限域" width="110" />
        <el-table-column label="权限点" min-width="320">
          <template #default="{ row }">
            <el-space wrap>
              <el-tag v-for="permission in row.permissions" :key="permission" size="small" type="info">
                {{ permission }}
              </el-tag>
              <span v-if="!row.permissions.length" class="muted">未配置</span>
            </el-space>
          </template>
        </el-table-column>
        <el-table-column label="系统角色" width="110">
          <template #default="{ row }">
            <el-tag :type="row.isSystem ? 'warning' : 'info'">{{ row.isSystem ? '是' : '否' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag :type="row.isEnabled ? 'success' : 'danger'">{{ row.isEnabled ? '启用' : '停用' }}</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="150" fixed="right">
          <template #default="{ row }">
            <el-button link type="primary" @click="openPermissionDialog(row)">配置权限</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="roleDialogVisible" title="新增角色" width="520px">
      <el-form label-width="96px">
        <el-form-item label="角色编码" required>
          <el-input v-model="roleForm.code" placeholder="例如 OPERATOR" />
        </el-form-item>
        <el-form-item label="角色名称" required>
          <el-input v-model="roleForm.name" placeholder="例如 平台运营" />
        </el-form-item>
        <el-form-item label="权限域">
          <el-select v-model="roleForm.scope" style="width: 100%">
            <el-option label="平台" value="Platform" />
            <el-option label="商户" value="Merchant" />
          </el-select>
        </el-form-item>
        <el-form-item label="说明">
          <el-input v-model="roleForm.description" type="textarea" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="roleDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submitRole">创建</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="permissionDialogVisible" title="配置权限" width="680px">
      <el-checkbox-group v-model="permissionForm.permissionIds">
        <div class="permission-grid">
          <el-checkbox
            v-for="permission in permissions"
            :key="permission.id"
            :label="permission.id"
            border
          >
            <strong>{{ permission.name }}</strong>
            <span>{{ permission.code }}</span>
          </el-checkbox>
        </div>
      </el-checkbox-group>
      <template #footer>
        <el-button @click="permissionDialogVisible = false">取消</el-button>
        <el-button type="primary" :loading="saving" @click="submitPermissions">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<style scoped>
.permission-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 10px;
}

.permission-grid :deep(.el-checkbox) {
  height: auto;
  min-height: 62px;
  margin: 0;
  padding: 10px 12px;
}

.permission-grid strong,
.permission-grid span {
  display: block;
}

.permission-grid span {
  margin-top: 4px;
  color: #667085;
  font-size: 12px;
}
</style>
