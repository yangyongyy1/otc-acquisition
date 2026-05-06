<script setup lang="ts">
import { computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const title = computed(() => String(route.meta.title ?? '业务模块'))
const moduleName = computed(() => String(route.meta.module ?? title.value))
</script>

<template>
  <div class="page">
    <div class="page-header">
      <div>
        <h1 class="page-title">{{ title }}</h1>
        <p class="page-desc">{{ moduleName }} 服务的后台操作界面将在对应领域模型完成后接入。</p>
      </div>
      <el-button type="primary">新增</el-button>
    </div>

    <div class="toolbar">
      <el-form inline>
        <el-form-item label="关键词">
          <el-input placeholder="请输入名称、编号或状态" style="width: 260px" />
        </el-form-item>
        <el-form-item label="状态">
          <el-select placeholder="全部" style="width: 150px">
            <el-option label="全部" value="" />
            <el-option label="启用" value="enabled" />
            <el-option label="停用" value="disabled" />
          </el-select>
        </el-form-item>
        <el-form-item>
          <el-button type="primary">查询</el-button>
          <el-button>重置</el-button>
        </el-form-item>
      </el-form>
    </div>

    <el-empty class="content-card empty-state" description="等待后端领域接口接入" />
  </div>
</template>

<style scoped>
.empty-state {
  min-height: 420px;
}
</style>
