<template>
  <el-container class="layout-container">
    <el-aside width="200px" class="aside">
      <div class="logo">巡食记仓储</div>
      <el-menu router :default-active="$route.path" class="menu">
        <el-menu-item v-for="menu in filteredMenus" :key="menu.path" :index="menu.path">{{ menu.label }}</el-menu-item>
      </el-menu>
    </el-aside>
    <el-container>
      <el-header class="header">
        <span class="title">巡食记仓储管理系统</span>
        <el-dropdown @command="handleCommand">
          <span class="user-info">{{ username }}</span>
          <template #dropdown>
            <el-dropdown-menu>
              <el-dropdown-item command="logout">退出登录</el-dropdown-item>
            </el-dropdown-menu>
          </template>
        </el-dropdown>
      </el-header>
      <el-main class="main">
        <router-view />
      </el-main>
    </el-container>
  </el-container>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { userApi } from '../api'

const router = useRouter()
const username = ref('')
const permissions = ref<string[]>([])

const allMenus = [
  { path: '/dashboard', label: '首页', code: 'DASHBOARD' },
  { path: '/warehouse', label: '仓库管理', code: 'WAREHOUSE' },
  { path: '/merchant', label: '商户管理', code: 'MERCHANT' },
  { path: '/goods', label: '货品管理', code: 'GOODS' },
  { path: '/inventory', label: '库存查询', code: 'INVENTORY' },
  { path: '/inStock', label: '入库管理', code: 'INSTOCK' },
  { path: '/outStock', label: '出库管理', code: 'OUTSTOCK' },
  { path: '/dictionary', label: '字典管理', code: 'DICTIONARY' },
  { path: '/user', label: '用户管理', code: 'USER' },
  { path: '/role', label: '角色管理', code: 'ROLE' },
  { path: '/permission', label: '权限管理', code: 'PERMISSION' },
  { path: '/merchantStock', label: '商户库存', code: 'MERCHANT_STOCK' },
  { path: '/merchantDelivery', label: '商户发货', code: 'MERCHANT_DELIVERY' },
  { path: '/shopGoods', label: '商城商品', code: 'SHOP_GOODS' },
  { path: '/shopGoodsCategory', label: '商品分类', code: 'SHOP_CATEGORY' },
  { path: '/shopOrder', label: '商城订单', code: 'SHOP_ORDER' },
  { path: '/shopCoupon', label: '优惠券', code: 'SHOP_COUPON' },
  { path: '/shopUser', label: '商城会员', code: 'SHOP_USER' },
  { path: '/shopReview', label: '商品评价', code: 'SHOP_REVIEW' }
]

const filteredMenus = computed(() => {
  if (permissions.value.includes('ALL')) return allMenus
  return allMenus.filter(menu => permissions.value.includes(menu.code))
})

onMounted(async () => {
  const user = localStorage.getItem('user')
  if (user) {
    username.value = JSON.parse(user).realName || 'Admin'
  }

  try {
    const res: any = await userApi.getPermissions()
    if (res.code === 200) {
      permissions.value = (res.data || []).map((p: any) => p.code)
      if (permissions.value.length === 0) permissions.value = ['ALL']
    }
  } catch (e) {
    console.error(e)
    permissions.value = ['ALL']
  }
})

const handleCommand = (command: string) => {
  if (command === 'logout') {
    localStorage.removeItem('token')
    localStorage.removeItem('user')
    router.push('/login')
  }
}
</script>

<style scoped>
.layout-container { height: 100vh; }
.aside { background: #304156; color: #fff; }
.logo { height: 60px; line-height: 60px; text-align: center; font-size: 18px; color: #fff; }
.menu { border: none; background: #304156; }
.menu .el-menu-item { color: #bfcbd9; }
.menu .el-menu-item:hover, .el-menu-item.is-active { background: #263445; color: #409eff; }
.header { background: #fff; display: flex; justify-content: space-between; align-items: center; box-shadow: 0 1px 4px rgba(0,21,41,.08); }
.title { font-size: 18px; font-weight: 500; }
.user-info { cursor: pointer; color: #409eff; }
.main { background: #f0f2f5; padding: 20px; }
</style>