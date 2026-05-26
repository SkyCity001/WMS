<template>
  <div class="shop-review">
    <el-card>
      <template #header>
        <span>商品评价管理</span>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="goodsName" label="商品" />
        <el-table-column prop="userName" label="用户" />
        <el-table-column prop="rating" label="评分" width="80">
          <template #default="{ row }">
            <el-rate v-model="row.rating" disabled text-color="#ff9900" />
          </template>
        </el-table-column>
        <el-table-column prop="content" label="评价内容" :show-overflow-tooltip="true" />
        <el-table-column prop="reviewTime" label="评价时间" width="160" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'success' : 'info'" size="small">
              {{ row.status === 0 ? '显示' : '隐藏' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="150">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)">回复</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" title="评价回复" width="500px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="评价内容"><span>{{ form.content }}</span></el-form-item>
        <el-form-item label="商家回复">
          <el-input v-model="form.reply" type="textarea" :rows="3" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSave">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import { shopReviewApi } from '../../api'

interface Review {
  id: string
  orderId: string
  orderDetailId: string
  userId: string
  userName?: string
  goodsId: string
  goodsName?: string
  rating: number
  content: string
  images?: string
  reviewTime: string
  reply?: string
  replyTime?: string
  status: number
  isAnonymous: number
}

const list = ref<Review[]>([])
const dialogVisible = ref(false)
const form = ref<Review>({} as Review)

const loadData = async () => {
  try {
    const res: any = await shopReviewApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const openDialog = (row: Review) => {
  form.value = { ...row }
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    await shopReviewApi.update(form.value as any)
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadData()
  } catch { ElMessage.error('操作失败') }
}

onMounted(() => loadData())
</script>
