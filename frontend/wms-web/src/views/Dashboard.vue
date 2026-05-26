<template>
  <div class="dashboard">
    <el-row :gutter="20">
      <el-col :span="6"><el-card><div class="stat-card"><h3>仓库数量</h3><p class="num">{{ stats.warehouse }}</p></div></el-card></el-col>
      <el-col :span="6"><el-card><div class="stat-card"><h3>货品种类</h3><p class="num">{{ stats.goods }}</p></div></el-card></el-col>
      <el-col :span="6"><el-card><div class="stat-card"><h3>库存总量</h3><p class="num">{{ stats.inventory }}</p></div></el-card></el-col>
      <el-col :span="6"><el-card><div class="stat-card"><h3>今日入库</h3><p class="num">{{ stats.inStock }}</p></div></el-card></el-col>
    </el-row>
    <el-row :gutter="20" style="margin-top: 20px;">
      <el-col :span="12"><el-card header="最近入库"><el-table :data="recentInStock" size="small" empty-text="暂无数据"><el-table-column prop="orderNo" label="单号" /><el-table-column prop="type" label="类型" /><el-table-column prop="inStockDate" label="日期" /></el-table></el-card></el-col>
      <el-col :span="12"><el-card header="最近出库"><el-table :data="recentOutStock" size="small" empty-text="暂无数据"><el-table-column prop="orderNo" label="单号" /><el-table-column prop="type" label="类型" /><el-table-column prop="outStockDate" label="日期" /></el-table></el-card></el-col>
    </el-row>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { warehouseApi, goodsApi, inventoryApi, inStockApi, outStockApi } from '../api'

const stats = ref({ warehouse: 0, goods: 0, inventory: 0, inStock: 0 })
const recentInStock = ref<any[]>([])
const recentOutStock = ref<any[]>([])

onMounted(async () => {
  try {
    const [wh, gd, inv, ins, outs] = await Promise.all([
      warehouseApi.getAll(),
      goodsApi.getAll(),
      inventoryApi.getAll(),
      inStockApi.getAll(),
      outStockApi.getAll()
    ])
    const whData: any = wh
    const gdData: any = gd
    const invData: any = inv
    const insData: any = ins
    const outsData: any = outs
    const whList = whData.code === 200 ? whData.data : []
    const gdList = gdData.code === 200 ? gdData.data : []
    const invList = invData.code === 200 ? invData.data : []
    const insList = insData.code === 200 ? insData.data : []
    const outsList = outsData.code === 200 ? outsData.data : []
    stats.value = {
      warehouse: Array.isArray(whList) ? whList.length : 0,
      goods: Array.isArray(gdList) ? gdList.length : 0,
      inventory: Array.isArray(invList) ? invList.length : 0,
      inStock: Array.isArray(insList) ? insList.length : 0
    }
    recentInStock.value = Array.isArray(insList) ? insList.slice(0, 5) : []
    recentOutStock.value = Array.isArray(outsList) ? outsList.slice(0, 5) : []
  } catch (e) {
    console.error(e)
  }
})
</script>

<style scoped>
.stat-card { text-align: center; padding: 20px; }
.stat-card h3 { color: #666; font-size: 14px; }
.stat-card .num { font-size: 32px; font-weight: bold; color: #409eff; margin-top: 10px; }
</style>