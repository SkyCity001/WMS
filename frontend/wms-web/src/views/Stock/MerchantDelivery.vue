<template>
  <div class="merchant-delivery">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新建发货单</el-button>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="orderNo" label="发货单号" width="180" />
        <el-table-column prop="merchantName" label="商户" />
        <el-table-column prop="warehouseName" label="发货仓库" />
        <el-table-column prop="totalQuantity" label="总数量" />
        <el-table-column prop="totalAmount" label="总金额" />
        <el-table-column prop="deliveryDate" label="发货日期" width="160" />
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag v-if="row.status === 0" type="warning">待发货</el-tag>
            <el-tag v-else-if="row.status === 1" type="primary">已发货</el-tag>
            <el-tag v-else-if="row.status === 2" type="success">已收货</el-tag>
            <el-tag v-else type="info">已取消</el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="250">
          <template #default="{ row }">
            <el-button size="small" @click="viewDetails(row)">明细</el-button>
            <el-button v-if="row.status === 0" size="small" type="primary" @click="doDelivery(row)">发货</el-button>
            <el-button v-if="row.status === 1" size="small" type="success" @click="confirmReceive(row)">确认收货</el-button>
            <el-button v-if="row.status === 0" size="small" type="danger" @click="cancelOrder(row)">取消</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- 新建发货单对话框 -->
    <el-dialog v-model="dialogVisible" title="新建发货单" width="700px">
      <el-form :model="form" label-width="100px">
        <el-form-item label="商户">
          <el-select v-model="form.merchantId" placeholder="请选择商户" style="width: 100%;">
            <el-option v-for="item in merchantList" :key="item.id" :label="item.merchantName" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="发货仓库">
          <el-select v-model="form.warehouseId" placeholder="请选择仓库" style="width: 100%;">
            <el-option v-for="item in warehouseList" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="发货明细">
          <div v-for="(item, index) in form.details" :key="index" class="detail-row">
            <el-select v-model="item.goodsId" placeholder="选择货品" style="width: 40%;">
              <el-option v-for="g in goodsList" :key="g.id" :label="g.name" :value="g.id" />
            </el-select>
            <el-input-number v-model="item.quantity" :min="1" style="width: 30%;" />
            <el-button type="danger" @click="removeDetail(index)">删除</el-button>
          </div>
          <el-button type="primary" plain @click="addDetail">添加货品</el-button>
        </el-form-item>
        <el-form-item label="备注">
          <el-input v-model="form.remark" type="textarea" />
        </el-form-item>
      </el-form>
      <template #footer>
        <el-button @click="dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="handleCreate">创建</el-button>
      </template>
    </el-dialog>

    <!-- 货品选择对话框（发货用） -->
    <el-dialog v-model="deliveryDialogVisible" title="选择发货货品" width="700px">
      <el-table :data="availableGoods" stripe size="small" @selection-change="handleSelectionChange">
        <el-table-column type="selection" width="55" />
        <el-table-column prop="goodsName" label="货品名称" />
        <el-table-column prop="goodsCode" label="货品编码" />
        <el-table-column prop="availableQuantity" label="可用库存" />
        <el-table-column label="发货数量" width="150">
          <template #default="{ row }">
            <el-input-number v-model="row.deliveryQuantity" :min="1" :max="row.availableQuantity" size="small" />
          </template>
        </el-table-column>
      </el-table>
      <template #footer>
        <el-button @click="deliveryDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="confirmDelivery">确认发货</el-button>
      </template>
    </el-dialog>

    <!-- 明细查看对话框 -->
    <el-dialog v-model="detailDialogVisible" title="发货单明细" width="600px">
      <el-descriptions :column="2" border>
        <el-descriptions-item label="发货单号">{{ currentOrder?.orderNo }}</el-descriptions-item>
        <el-descriptions-item label="状态">{{ getStatusText(currentOrder?.status) }}</el-descriptions-item>
        <el-descriptions-item label="商户">{{ currentOrder?.merchantName }}</el-descriptions-item>
        <el-descriptions-item label="发货仓库">{{ currentOrder?.warehouseName }}</el-descriptions-item>
        <el-descriptions-item label="总数量">{{ currentOrder?.totalQuantity }}</el-descriptions-item>
        <el-descriptions-item label="总金额">{{ currentOrder?.totalAmount }}</el-descriptions-item>
        <el-descriptions-item label="发货日期">{{ currentOrder?.deliveryDate }}</el-descriptions-item>
        <el-descriptions-item label="备注" :span="2">{{ currentOrder?.remark }}</el-descriptions-item>
      </el-descriptions>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { merchantDeliveryApi, merchantApi, warehouseApi, goodsApi, inventoryApi } from '../../api'

interface DeliveryOrder {
  id: string
  orderNo: string
  merchantId: string
  merchantName?: string
  warehouseId: string
  warehouseName?: string
  totalQuantity: number
  totalAmount: number
  deliveryDate: string
  status: number
  remark?: string
}

interface Merchant {
  id: string
  merchantName: string
}

interface Warehouse {
  id: string
  name: string
}

interface Goods {
  id: string
  name: string
  code: string
}

interface Inventory {
  id: string
  goodsId: string
  goodsName?: string
  goodsCode?: string
  availableQuantity: number
}

const list = ref<DeliveryOrder[]>([])
const merchantList = ref<Merchant[]>([])
const warehouseList = ref<Warehouse[]>([])
const goodsList = ref<Goods[]>([])
const availableGoods = ref<any[]>([])
const dialogVisible = ref(false)
const deliveryDialogVisible = ref(false)
const detailDialogVisible = ref(false)
const currentOrder = ref<DeliveryOrder | null>(null)
const selectedOrderId = ref('')
const selectedGoods = ref<any[]>([])

const form = ref({
  merchantId: '',
  warehouseId: '',
  remark: '',
  details: [{ goodsId: '', quantity: 1 }]
})

const getStatusText = (status?: number) => {
  const map: Record<number, string> = { 0: '待发货', 1: '已发货', 2: '已收货', 3: '已取消' }
  return status !== undefined ? (map[status] || '未知') : ''
}

const loadData = async () => {
  try {
    const res: any = await merchantDeliveryApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const loadMerchants = async () => {
  try {
    const res: any = await merchantApi.getAll()
    if (res.code === 200) merchantList.value = res.data || []
  } catch (e) { console.error(e) }
}

const loadWarehouses = async () => {
  try {
    const res: any = await warehouseApi.getAll()
    if (res.code === 200) warehouseList.value = res.data || []
  } catch (e) { console.error(e) }
}

const loadGoods = async () => {
  try {
    const res: any = await goodsApi.getAll()
    if (res.code === 200) goodsList.value = res.data || []
  } catch (e) { console.error(e) }
}

const openDialog = async () => {
  form.value = { merchantId: '', warehouseId: '', remark: '', details: [{ goodsId: '', quantity: 1 }] }
  await loadMerchants()
  await loadWarehouses()
  await loadGoods()
  dialogVisible.value = true
}

const addDetail = () => {
  form.value.details.push({ goodsId: '', quantity: 1 })
}

const removeDetail = (index: number) => {
  form.value.details.splice(index, 1)
}

const handleCreate = async () => {
  try {
    await merchantDeliveryApi.create(form.value as any)
    ElMessage.success('创建成功')
    dialogVisible.value = false
    loadData()
  } catch { ElMessage.error('创建失败') }
}

const doDelivery = async (row: DeliveryOrder) => {
  selectedOrderId.value = row.id
  // 获取仓库库存
  try {
    const res: any = await inventoryApi.getAll()
    if (res.code === 200) {
      availableGoods.value = (res.data || []).filter((i: Inventory) => i.warehouseId === row.warehouseId).map((i: Inventory) => ({
        ...i,
        deliveryQuantity: 1
      }))
    }
  } catch (e) { console.error(e) }
  deliveryDialogVisible.value = true
}

const handleSelectionChange = (selection: any[]) => {
  selectedGoods.value = selection
}

const confirmDelivery = async () => {
  if (selectedGoods.value.length === 0) {
    ElMessage.warning('请选择要发货的货品')
    return
  }
  try {
    const details = selectedGoods.value.map((g: any) => ({
      goodsId: g.goodsId,
      quantity: g.deliveryQuantity
    }))
    await merchantDeliveryApi.doDelivery({ orderId: selectedOrderId.value, details })
    ElMessage.success('发货成功')
    deliveryDialogVisible.value = false
    loadData()
  } catch (e: any) { ElMessage.error('发货失败：' + (e?.message || '')) }
}

const confirmReceive = async (row: DeliveryOrder) => {
  try {
    await ElMessageBox.confirm('确认收货?', '提示', { type: 'warning' })
    await merchantDeliveryApi.confirmReceive(row.id)
    ElMessage.success('确认收货成功')
    loadData()
  } catch { }
}

const cancelOrder = async (row: DeliveryOrder) => {
  try {
    await ElMessageBox.confirm('确认取消?', '提示', { type: 'warning' })
    await merchantDeliveryApi.cancel({ orderId: row.id, reason: '用户取消' })
    ElMessage.success('取消成功')
    loadData()
  } catch { }
}

const viewDetails = (row: DeliveryOrder) => {
  currentOrder.value = row
  detailDialogVisible.value = true
}

onMounted(() => loadData())
</script>

<style scoped>
.detail-row {
  display: flex;
  gap: 10px;
  margin-bottom: 10px;
}
</style>
