<template>
  <div class="inventory">
    <el-card>
      <el-form :model="searchForm" inline @submit.prevent="handleSearch">
        <el-form-item label="关键词">
          <el-input v-model="searchForm.keyword" placeholder="货品/仓库/货位" clearable style="width: 200px;" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">搜索</el-button>
          <el-button @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="warehouseName" label="仓库" />
        <el-table-column prop="goodsName" label="货品" />
        <el-table-column prop="locationCode" label="货位" />
        <el-table-column prop="batchNo" label="批次号" />
        <el-table-column prop="quantity" label="库存数量" />
        <el-table-column prop="availableQuantity" label="可用数量" />
        <el-table-column prop="lockedQuantity" label="锁定数量" />
      </el-table>
      <el-pagination
        v-model:current-page="pageIndex"
        v-model:page-size="pageSize"
        :total="total"
        :page-sizes="[10, 20, 50, 100]"
        layout="total, sizes, prev, pager, next"
        @size-change="loadData"
        @current-change="loadData"
      />
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { inventoryApi } from '../api'

interface Inventory {
  id: string
  goodsId: string
  goodsName?: string
  warehouseId: string
  warehouseName?: string
  locationCode?: string
  batchNo?: string
  quantity: number
  availableQuantity: number
  lockedQuantity: number
}

const list = ref<Inventory[]>([])
const searchForm = ref({ keyword: '' })
const pageIndex = ref(1)
const pageSize = ref(10)
const total = ref(0)

const loadData = async () => {
  try {
    const res: any = await inventoryApi.getPage({
      pageIndex: pageIndex.value,
      pageSize: pageSize.value,
      keyword: searchForm.value.keyword || undefined
    })
    if (res.code === 200) {
      list.value = res.data || []
      total.value = res.page?.totalCount || 0
    }
  } catch (e) { console.error(e) }
}

const handleSearch = () => {
  pageIndex.value = 1
  loadData()
}

const handleReset = () => {
  searchForm.value.keyword = ''
  pageIndex.value = 1
  loadData()
}

onMounted(loadData)
</script>