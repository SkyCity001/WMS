import { createRouter, createWebHistory } from 'vue-router'
import Layout from '../views/Layout.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/login',
      name: 'Login',
      component: () => import('../views/Login.vue')
    },
    {
      path: '/',
      component: Layout,
      children: [
        { path: '', redirect: '/dashboard' },
        { path: 'dashboard', name: 'Dashboard', component: () => import('../views/Dashboard.vue') },
        { path: 'warehouse', name: 'Warehouse', component: () => import('../views/Warehouse.vue') },
        { path: 'merchant', name: 'Merchant', component: () => import('../views/Merchant.vue') },
        { path: 'goods', name: 'Goods', component: () => import('../views/Goods.vue') },
        { path: 'inventory', name: 'Inventory', component: () => import('../views/Inventory.vue') },
        { path: 'inStock', name: 'InStock', component: () => import('../views/InStock.vue') },
        { path: 'outStock', name: 'OutStock', component: () => import('../views/OutStock.vue') },
        { path: 'dictionary', name: 'Dictionary', component: () => import('../views/Dictionary.vue') },
        { path: 'user', name: 'User', component: () => import('../views/User.vue') },
        { path: 'role', name: 'Role', component: () => import('../views/Role.vue') },
        { path: 'permission', name: 'Permission', component: () => import('../views/Permission.vue') },
        { path: 'merchantStock', name: 'MerchantStock', component: () => import('../views/Stock/MerchantStock.vue') },
        { path: 'merchantDelivery', name: 'MerchantDelivery', component: () => import('../views/Stock/MerchantDelivery.vue') },
        { path: 'shopGoods', name: 'ShopGoods', component: () => import('../views/Shop/ShopGoods.vue') },
        { path: 'shopGoodsCategory', name: 'ShopGoodsCategory', component: () => import('../views/Shop/ShopGoodsCategory.vue') },
        { path: 'shopOrder', name: 'ShopOrder', component: () => import('../views/Shop/ShopOrder.vue') },
        { path: 'shopCoupon', name: 'ShopCoupon', component: () => import('../views/Shop/ShopCoupon.vue') },
        { path: 'shopUser', name: 'ShopUser', component: () => import('../views/Shop/ShopUser.vue') },
        { path: 'shopReview', name: 'ShopReview', component: () => import('../views/Shop/ShopReview.vue') }
      ]
    }
  ]
})

router.beforeEach((to, _from, next) => {
  const token = localStorage.getItem('token')
  if (!token && to.path !== '/login') {
    next('/login')
  } else {
    next()
  }
})

export default router