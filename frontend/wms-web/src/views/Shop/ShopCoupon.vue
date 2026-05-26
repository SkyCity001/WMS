<template>
  <div class="shop-coupon">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新增优惠券</el-button>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="name" label="名称" />
        <el-table-column label="类型" width="100">
          <template #default="{ row }">
            {{ row.type === 1 ? '满减券' : row.type === 2 ? '折扣券' : '兑换券' }}
          </template>
        </el-table-column>
        <el-table-column label="优惠值">
          <template #default="{ row }">
            <span v-if="row.type === 1">满{{ row.threshold }}减{{ row.value }}</span>
            <span v-else-if="row.type === 2">{{ row.value }}折</span>
            <span v-else>{{ row.value }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="totalCount" label="总量" />
        <el-table-column prop="usedCount" label="已用" />
        <el-table-column label="有效期" width="200">
          <template #default="{ row }">
            {{ row.validStartTime }} 至 {{ row.validEndTime }}
          </template>
        </el-table-column>
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag v-if="row.status === 0" type="info">未发布</el-tag>
            <el-tag v-else-if="row.status === 1" type="success">已发布</el-tag>
            <el-tag v-else type="danger">已下架</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="150">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑优惠券' : '新增优惠券'" width="600px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="名称"><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="类型">
          <el-radio-group v-model="form.type">
            <el-radio :label="1">满减券</el-radio>
            <el-radio :label="2">折扣券</el-radio>
            <el-radio :label="3">兑换券</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="使用门槛"><el-input-number v-model="form.threshold" :min="0" :precision="2" /></el-form-item>
        <el-form-item label="优惠值"><el-input-number v-model="form.value" :min="0" :precision="2" /></el-form-item>
        <el-form-item label="发行总量"><el-input-number v-model="form.totalCount" :min="0" /></el-form-item>
        <el-form-item label="限领数量"><el-input-number v-model="form.perLimit" :min="1" /></el-form-item>
        <el-form-item label="有效期">
          <el-date-picker v-model="dateRange" type="daterange" range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期" value-format="YYYY-MM-DD" />
        </el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="form.status">
            <el-radio :label="0">未发布</el-radio>
            <el-radio :label="1">已发布</el-radio>
            <el-radio :label="2">已下架</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="备注"><el-input v-model="form.remark" type="textarea" /></el-form-item>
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
import { ElMessage, ElMessageBox } from 'element-plus'
import { shopCouponApi } from '../../api'

interface Coupon {
  id: string
  name: string
  type: number
  threshold: number
  value: number
  totalCount: number
  usedCount: number
  perLimit: number
  validStartTime: string
  validEndTime: string
  applicableScope: number
  applicableGoods?: string
  status: number
  remark?: string
}

const list = ref<Coupon[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const dateRange = ref<[string, string]>(['', ''])
const form = ref<Coupon>({
  id: '', name: '', type: 1, threshold: 0, value: 0, totalCount: 100, usedCount: 0, perLimit: 1,
  validStartTime: '', validEndTime: '', applicableScope: 0, status: 0, remark: ''
})

const loadData = async () => {
  try {
    const res: any = await shopCouponApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const openDialog = (row?: Coupon) => {
  if (row) {
    form.value = { ...row }
    dateRange.value = [row.validStartTime, row.validEndTime]
  } else {
    form.value = {
      id: '', name: '', type: 1, threshold: 0, value: 0, totalCount: 100, usedCount: 0, perLimit: 1,
      validStartTime: '', validEndTime: '', applicableScope: 0, status: 0, remark: ''
    }
    dateRange.value = ['', '']
  }
  isEdit.value = !!row
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    form.value.validStartTime = dateRange.value[0]
    form.value.validEndTime = dateRange.value[1]
    if (isEdit.value) await shopCouponApi.update(form.value as any)
    else await shopCouponApi.create(form.value as any)
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadData()
  } catch { ElMessage.error('操作失败') }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    await shopCouponApi.delete(id)
    ElMessage.success('删除成功')
    loadData()
  } catch { }
}

onMounted(() => loadData())
</script>
