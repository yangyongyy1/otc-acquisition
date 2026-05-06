<script setup lang="ts">
import { DataLine, Money, Tickets, Warning } from '@element-plus/icons-vue'

const metrics = [
  { label: '今日订单金额', value: '0.00', unit: 'CNY', icon: Money, trend: '等待订单接入' },
  { label: '订单成功率', value: '--', unit: '', icon: DataLine, trend: '暂无统计数据' },
  { label: '待处理进件', value: '0', unit: '笔', icon: Tickets, trend: '渠道审核队列' },
  { label: '异常回调', value: '0', unit: '条', icon: Warning, trend: '需要人工处理' },
]

const serviceRows = [
  { name: 'Auth', status: 'Running', desc: '登录、Token、角色权限' },
  { name: 'Merchant', status: 'Planned', desc: '商户接入与配置' },
  { name: 'Payment', status: 'Planned', desc: '收单订单生命周期' },
  { name: 'Ledger', status: 'Planned', desc: '账户余额和账务分录' },
  { name: 'Settlement', status: 'Planned', desc: '结算批次和出款处理' },
]
</script>

<template>
  <div class="page">
    <div class="page-header">
      <div>
        <h1 class="page-title">运营工作台</h1>
        <p class="page-desc">总览平台收单、进件、账户与结算的关键运营状态。</p>
      </div>
      <el-button type="primary">新建商户</el-button>
    </div>

    <div class="metric-grid">
      <el-card v-for="item in metrics" :key="item.label" shadow="never">
        <div class="metric-card">
          <div>
            <div class="metric-value">{{ item.value }} <span>{{ item.unit }}</span></div>
            <div class="metric-label">{{ item.label }}</div>
            <p>{{ item.trend }}</p>
          </div>
          <el-icon class="metric-icon"><component :is="item.icon" /></el-icon>
        </div>
      </el-card>
    </div>

    <div class="dashboard-grid">
      <el-card shadow="never">
        <template #header>
          <div class="card-header">
            <span>服务建设进度</span>
            <el-tag type="info">MVP</el-tag>
          </div>
        </template>
        <el-table :data="serviceRows" height="318">
          <el-table-column prop="name" label="服务" width="130" />
          <el-table-column prop="desc" label="职责" />
          <el-table-column prop="status" label="状态" width="120">
            <template #default="{ row }">
              <el-tag :type="row.status === 'Running' ? 'success' : 'info'">
                {{ row.status }}
              </el-tag>
            </template>
          </el-table-column>
        </el-table>
      </el-card>

      <el-card shadow="never">
        <template #header>
          <div class="card-header">
            <span>待办事项</span>
            <el-button link type="primary">查看全部</el-button>
          </div>
        </template>
        <el-timeline>
          <el-timeline-item timestamp="Auth" type="success">
            完成登录、Token、后台用户和角色权限接口
          </el-timeline-item>
          <el-timeline-item timestamp="Gateway" type="primary">
            接入统一鉴权和服务反向代理
          </el-timeline-item>
          <el-timeline-item timestamp="Merchant">
            创建商户主体、产品开通和 API 配置
          </el-timeline-item>
          <el-timeline-item timestamp="Payment">
            建立收单订单、渠道回调和账务事件
          </el-timeline-item>
        </el-timeline>
      </el-card>
    </div>
  </div>
</template>

<style scoped>
.metric-grid {
  display: grid;
  grid-template-columns: repeat(4, minmax(0, 1fr));
  gap: 16px;
}

.metric-card {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  min-height: 116px;
}

.metric-card p {
  margin: 12px 0 0;
  color: #98a2b3;
  font-size: 12px;
}

.metric-value span {
  color: #667085;
  font-size: 13px;
  font-weight: 500;
}

.metric-icon {
  width: 42px;
  height: 42px;
  border-radius: 8px;
  color: #2563eb;
  background: #eff6ff;
  font-size: 22px;
}

.dashboard-grid {
  display: grid;
  grid-template-columns: minmax(0, 1.3fr) minmax(360px, 0.7fr);
  gap: 16px;
}

.card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
</style>
