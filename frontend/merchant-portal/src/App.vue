<template>
  <div class="shell">
    <aside class="sidebar">
      <div class="brand">
        <span class="brand-mark">OTC</span>
        <div>
          <strong>商户后台</strong>
          <small>Merchant Portal</small>
        </div>
      </div>

      <nav>
        <a class="active">工作台</a>
        <a>商户资料</a>
        <a>用户管理</a>
        <a>收单订单</a>
        <a>账户中心</a>
        <a>结算中心</a>
        <a>开发者中心</a>
        <a>对账报表</a>
        <a>权限管理</a>
      </nav>
    </aside>

    <main>
      <header>
        <div>
          <p class="eyebrow">Merchant Workspace</p>
          <h1>商户运营工作台</h1>
        </div>
        <button>创建用户</button>
      </header>

      <section class="metrics">
        <article>
          <span>可结算余额</span>
          <strong>0.00</strong>
          <small>CNY</small>
        </article>
        <article>
          <span>今日订单</span>
          <strong>0</strong>
          <small>收单订单</small>
        </article>
        <article>
          <span>已开户用户</span>
          <strong>0</strong>
          <small>虚拟账户</small>
        </article>
        <article>
          <span>回调成功率</span>
          <strong>--</strong>
          <small>Webhook</small>
        </article>
      </section>

      <section class="board">
        <article>
          <h2>商户核心操作</h2>
          <ul>
            <li>创建商户用户并提交实名资料</li>
            <li>查看渠道进件与虚拟账户状态</li>
            <li>查询订单、手续费与回调记录</li>
            <li>下载结算单与账户流水</li>
          </ul>
        </article>
        <article>
          <h2>开发者中心</h2>
          <ul>
            <li>API Key 与 Secret 管理</li>
            <li>IP 白名单与回调地址配置</li>
            <li>签名示例、错误码、联调工具</li>
            <li>Webhook 重发与日志追踪</li>
          </ul>
        </article>
      </section>
    </main>
  </div>
</template>
