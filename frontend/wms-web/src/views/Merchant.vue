<template>
  <div class="merchant">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新增商户</el-button>
      </template>
      <el-form :model="searchForm" inline @submit.prevent="handleSearch">
        <el-form-item label="关键词">
          <el-input v-model="searchForm.keyword" placeholder="编码/名称" clearable style="width: 200px;" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">搜索</el-button>
          <el-button @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="merchantCode" label="编码" />
        <el-table-column prop="merchantName" label="名称" />
        <el-table-column prop="contactPerson" label="联系人" />
        <el-table-column prop="contactPhone" label="联系电话" />
        <el-table-column prop="address" label="地址" />
        <el-table-column label="操作" width="150">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row.id)">删除</el-button>
          </template>
        </el-table-column>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑商户' : '新增商户'" width="500px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="编码"><el-input v-model="form.merchantCode" /></el-form-item>
        <el-form-item label="名称"><el-input v-model="form.merchantName" /></el-form-item>
        <el-form-item label="联系人"><el-input v-model="form.contactPerson" /></el-form-item>
        <el-form-item label="电话"><el-input v-model="form.contactPhone" /></el-form-item>
        <el-form-item label="地址"><el-input v-model="form.address" /></el-form-item>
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
import { merchantApi } from '../api'

interface Merchant {
  id: string
  merchantCode: string
  merchantName: string
  contactPerson?: string
  contactPhone?: string
  address?: string
  remark?: string
}

const list = ref<Merchant[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const form = ref<Merchant>({ id: '', merchantCode: '', merchantName: '', contactPerson: '', contactPhone: '', address: '', remark: '' })
const searchForm = ref({ keyword: '' })
const pageIndex = ref(1)
const pageSize = ref(10)
const total = ref(0)

const loadData = async () => {
  try {
    const res: any = await merchantApi.getPage({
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

const openDialog = (row?: Merchant) => {
  if (row) {
    form.value = { ...row }
    isEdit.value = true
  } else {
    form.value = { id: '', merchantCode: '', merchantName: '', contactPerson: '', contactPhone: '', address: '', remark: '' }
    isEdit.value = false
  }
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    if (isEdit.value) {
      await merchantApi.update(form.value as any)
      ElMessage.success('更新成功')
    } else {
      await merchantApi.create(form.value as any)
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    loadData()
  } catch (e) { ElMessage.error('操作失败') }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    await merchantApi.delete(id)
    ElMessage.success('删除成功')
    loadData()
  } catch { }
}

onMounted(loadData)
</script>