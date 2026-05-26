<template>
  <div class="merchant-stock">
    <el-card>
      <template #header>
        <span>商户库存管理</span>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="merchantName" label="商户" />
        <el-table-column prop="goodsCode" label="货品编码" />
        <el-table-column prop="goodsName" label="货品名称" />
        <el-table-column prop="quantity" label="库存数量" />
        <el-table-column prop="availableQuantity" label="可用数量" />
        <el-table-column prop="lockedQuantity" label="锁定数量" />
      </el-table>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { merchantStockApi } from '../../api'

interface MerchantStock {
  id: string
  merchantId: string
  merchantName?: string
  goodsId: string
  goodsName?: string
  goodsCode?: string
  quantity: number
  availableQuantity: number
  lockedQuantity: number
}

const list = ref<MerchantStock[]>([])

const loadData = async () => {
  try {
    const res: any = await merchantStockApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

onMounted(() => loadData())
</script>
