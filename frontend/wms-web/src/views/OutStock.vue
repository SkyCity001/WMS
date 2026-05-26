<template>
  <div class="out-stock">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新增出库单</el-button>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="orderNo" label="单号" />
        <el-table-column prop="type" label="类型" />
        <el-table-column prop="warehouseName" label="仓库" />
        <el-table-column prop="outStockDate" label="出库日期" />
        <el-table-column prop="handler" label="负责人" />
        <el-table-column prop="status" label="状态">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'info' : row.status === 1 ? 'success' : row.status === 2 ? 'warning' : 'danger'">
              {{ ['待审核', '已审核', '已完成', '已取消'][row.status] || '未知' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="280">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row, true)">查看</el-button>
            <el-button size="small" type="primary" @click="openDetailDialog(row)" :disabled="row.status !== 0">添加明细</el-button>
            <el-button size="small" type="success" @click="handleAudit(row)" :disabled="row.status !== 0">审核</el-button>
            <el-button size="small" type="warning" @click="handleComplete(row)" :disabled="row.status !== 1">完成</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isViewDetail ? '出库单详情' : (isEdit ? '编辑出库单' : '新增出库单')" width="600px">
      <el-form :model="form" :rules="formRules" ref="formRef" label-width="100px" :disabled="isViewDetail">
        <el-form-item label="出库类型" prop="type">
          <el-select v-model="form.type" placeholder="请选择出库类型">
            <el-option label="销售出库" value="销售出库" />
            <el-option label="调拨出库" value="调拨出库" />
            <el-option label="领料出库" value="领料出库" />
          </el-select>
        </el-form-item>
        <el-form-item label="仓库" prop="warehouseId">
          <el-select v-model="form.warehouseId" placeholder="请选择仓库">
            <el-option v-for="wh in warehouses" :key="wh.id" :label="wh.name" :value="wh.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="出库日期" prop="outStockDate">
          <el-date-picker v-model="form.outStockDate" type="date" placeholder="请选择出库日期" style="width: 100%;" />
        </el-form-item>
        <el-form-item label="负责人" prop="handler">
          <el-input v-model="form.handler" placeholder="请输入负责人" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" type="textarea" placeholder="请输入备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">关闭</el-button>
        <el-button v-if="!isViewDetail" type="primary" @click="handleSave">保存</el-button>
      </template>
    </el-dialog>

    <el-dialog v-model="detailDialogVisible" title="添加出库明细" width="700px">
      <el-form :model="detailForm" :rules="detailRules" ref="detailFormRef" label-width="100px">
        <el-form-item label="货品" prop="goodsId">
          <el-select v-model="detailForm.goodsId" placeholder="请选择货品" filterable>
            <el-option v-for="g in goodsList" :key="g.id" :label="g.name" :value="g.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="批次号">
          <el-input v-model="detailForm.batchNo" placeholder="请输入批次号" />
        </el-form-item>
        <el-form-item label="货位">
          <el-input v-model="detailForm.locationCode" placeholder="请输入货位" />
        </el-form-item>
        <el-form-item label="数量" prop="quantity">
          <el-input-number v-model="detailForm.quantity" :min="1" placeholder="请输入数量" style="width: 100%;" />
        </el-form-item>
        <el-form-item label="单位">
          <el-input v-model="detailForm.unit" placeholder="请输入单位" />
        </el-form-item>
        <el-form-item label="单价">
          <el-input-number v-model="detailForm.price" :min="0" :precision="2" placeholder="请输入单价" style="width: 100%;" />
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="detailForm.remark" type="textarea" placeholder="请输入备注" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="detailDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleSaveDetail">保存</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { outStockApi, warehouseApi, goodsApi } from '../api'

interface OutStockOrder {
  id: string
  orderNo: string
  type: string
  warehouseId: string
  warehouseName?: string
  outStockDate: string
  handler?: string
  remark?: string
  status: number
}

interface Goods {
  id: string
  name: string
  code: string
}

const list = ref<OutStockOrder[]>([])
const warehouses = ref<Warehouse[]>([])
const goodsList = ref<Goods[]>([])
const dialogVisible = ref(false)
const detailDialogVisible = ref(false)
const isEdit = ref(false)
const isViewDetail = ref(false)
const formRef = ref<FormInstance>()
const detailFormRef = ref<FormInstance>()
const form = ref({ type: '', warehouseId: '', outStockDate: '', handler: '', remark: '' })
const detailForm = ref({ goodsId: '', batchNo: '', locationCode: '', quantity: 1, unit: '', price: 0, remark: '' })
const currentOrderId = ref('')

interface Warehouse {
  id: string
  name: string
  code: string
}

const formRules: FormRules = {
  type: [{ required: true, message: '请选择出库类型', trigger: 'change' }],
  warehouseId: [{ required: true, message: '请选择仓库', trigger: 'change' }],
  outStockDate: [{ required: true, message: '请选择出库日期', trigger: 'change' }],
  handler: [{ required: true, message: '请输入负责人', trigger: 'blur' }]
}

const detailRules: FormRules = {
  goodsId: [{ required: true, message: '请选择货品', trigger: 'change' }],
  quantity: [{ required: true, message: '请输入数量', trigger: 'blur' }]
}

const loadData = async () => {
  try {
    const res: any = await outStockApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const loadWarehouses = async () => {
  try {
    const res: any = await warehouseApi.getAll()
    warehouses.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const loadGoods = async () => {
  try {
    const res: any = await goodsApi.getAll()
    goodsList.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const openDialog = async (row?: OutStockOrder, viewDetail = false) => {
  await loadWarehouses()
  if (row) {
    form.value = {
      type: row.type || '',
      warehouseId: row.warehouseId || '',
      outStockDate: row.outStockDate || '',
      handler: row.handler || '',
      remark: row.remark || ''
    }
    isEdit.value = true
    isViewDetail.value = viewDetail
  } else {
    form.value = { type: '', warehouseId: '', outStockDate: '', handler: '', remark: '' }
    isEdit.value = false
    isViewDetail.value = false
  }
  dialogVisible.value = true
}

const openDetailDialog = async (row: OutStockOrder) => {
  await loadGoods()
  currentOrderId.value = row.id
  detailForm.value = { goodsId: '', batchNo: '', locationCode: '', quantity: 1, unit: '', price: 0, remark: '' }
  detailDialogVisible.value = true
}

const handleSave = async () => {
  if (!formRef.value) return
  await formRef.value.validate(async (valid) => {
    if (valid) {
      try {
        if (isEdit.value) {
          await outStockApi.update(form.value as any)
          ElMessage.success('更新成功')
        } else {
          await outStockApi.create(form.value as any)
          ElMessage.success('创建成功')
        }
        dialogVisible.value = false
        loadData()
      } catch { ElMessage.error('操作失败') }
    }
  })
}

const handleSaveDetail = async () => {
  if (!detailFormRef.value) return
  await detailFormRef.value.validate(async (valid) => {
    if (valid) {
      try {
        const data = { ...detailForm.value, outStockOrderId: currentOrderId.value }
        await outStockApi.createDetail(data)
        ElMessage.success('添加成功')
        detailDialogVisible.value = false
      } catch { ElMessage.error('添加失败') }
    }
  })
}

const handleAudit = async (row: OutStockOrder) => {
  try {
    await outStockApi.updateStatus({ id: row.id, status: 1 })
    ElMessage.success('审核成功')
    loadData()
  } catch { ElMessage.error('审核失败') }
}

const handleComplete = async (row: OutStockOrder) => {
  try {
    await outStockApi.updateStatus({ id: row.id, status: 2 })
    ElMessage.success('已完成')
    loadData()
  } catch { ElMessage.error('操作失败') }
}

onMounted(loadData)
</script>