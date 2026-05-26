<template>
  <div class="shop-order">
    <el-card>
      <template #header>
        <span>商城订单</span>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="orderNo" label="订单编号" width="180" />
        <el-table-column prop="userName" label="会员" />
        <el-table-column label="订单类型" width="100">
          <template #default="{ row }">
            {{ row.orderType === 1 ? '普通订单' : '门店自提' }}
          </template>
        </el-table-column>
        <el-table-column prop="goodsAmount" label="商品金额" />
        <el-table-column prop="freightAmount" label="运费" />
        <el-table-column prop="payAmount" label="应付金额" />
        <el-table-column prop="paidAmount" label="实付金额" />
        <el-table-column label="状态" width="100">
          <template #default="{ row }">
            <el-tag v-if="row.status === 0" type="warning">待付款</el-tag>
            <el-tag v-else-if="row.status === 1" type="info">待发货</el-tag>
            <el-tag v-else-if="row.status === 2" type="primary">待收货</el-tag>
            <el-tag v-else-if="row.status === 3" type="success">已完成</el-tag>
            <el-tag v-else-if="row.status === 4" type="info">已取消</el-tag>
            <el-tag v-else-if="row.status === 5" type="danger">退款中</el-tag>
            <el-tag v-else type="danger">已退款</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="orderTime" label="下单时间" width="160" />
        <el-table-column label="操作" width="150">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)">详情</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" title="订单详情" width="700px">
      <el-descriptions :column="2" border>
        <el-descriptions-item label="订单编号">{{ form.orderNo }}</el-descriptions-item>
        <el-descriptions-item label="订单状态">{{ getStatusText(form.status) }}</el-descriptions-item>
        <el-descriptions-item label="收货人">{{ form.consignee }}</el-descriptions-item>
        <el-descriptions-item label="联系电话">{{ form.phone }}</el-descriptions-item>
        <el-descriptions-item label="收货地址" :span="2">{{ form.address }}</el-descriptions-item>
        <el-descriptions-item label="商品金额">{{ form.goodsAmount }}</el-descriptions-item>
        <el-descriptions-item label="运费">{{ form.freightAmount }}</el-descriptions-item>
        <el-descriptions-item label="优惠券">{{ form.couponAmount }}</el-descriptions-item>
        <el-descriptions-item label="应付金额">{{ form.payAmount }}</el-descriptions-item>
        <el-descriptions-item label="实付金额">{{ form.paidAmount }}</el-descriptions-item>
        <el-descriptions-item label="支付方式">{{ getPayTypeText(form.payType) }}</el-descriptions-item>
        <el-descriptions-item label="下单时间">{{ form.orderTime }}</el-descriptions-item>
        <el-descriptions-item label="备注" :span="2">{{ form.remark }}</el-descriptions-item>
      </el-descriptions>
      <template #footer>
        <el-button @click="dialogVisible = false">关闭</el-button>
      </template>
    </el-dialog>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { shopOrderApi } from '../../api'

interface ShopOrder {
  id: string
  orderNo: string
  userId: string
  userName?: string
  orderType: number
  consignee?: string
  phone?: string
  address?: string
  goodsAmount: number
  freightAmount: number
  couponAmount: number
  pointsAmount: number
  payAmount: number
  paidAmount: number
  payType: number
  payTime?: string
  status: number
  orderTime: string
  remark?: string
}

const list = ref<ShopOrder[]>([])
const dialogVisible = ref(false)
const form = ref<ShopOrder>({} as ShopOrder)

const getStatusText = (status: number) => {
  const map: Record<number, string> = {
    0: '待付款', 1: '待发货', 2: '待收货', 3: '已完成', 4: '已取消', 5: '退款中', 6: '已退款'
  }
  return map[status] || '未知'
}

const getPayTypeText = (payType: number) => {
  const map: Record<number, string> = { 0: '未支付', 1: '微信', 2: '支付宝', 3: '余额' }
  return map[payType] || '未知'
}

const loadData = async () => {
  try {
    const res: any = await shopOrderApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const openDialog = (row: ShopOrder) => {
  form.value = { ...row }
  dialogVisible.value = true
}

onMounted(() => loadData())
</script>
