<template>
  <div class="goods">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新增货品</el-button>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="code" label="编码" />
        <el-table-column prop="name" label="名称" />
        <el-table-column prop="specification" label="规格" />
        <el-table-column prop="unit" label="单位" />
        <el-table-column prop="price" label="单价" />
        <el-table-column prop="safeStock" label="安全库存" />
        <el-table-column label="操作" width="150">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑货品' : '新增货品'" width="500px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="编码"><el-input v-model="form.code" /></el-form-item>
        <el-form-item label="名称"><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="规格">
          <el-select v-model="form.specification" placeholder="请选择规格" clearable style="width: 100%;">
            <el-option v-for="item in specList" :key="item.id" :label="item.name" :value="item.name" />
          </el-select>
        </el-form-item>
        <el-form-item label="单位">
          <el-select v-model="form.unit" placeholder="请选择单位" clearable style="width: 100%;">
            <el-option v-for="item in unitList" :key="item.id" :label="item.name" :value="item.name" />
          </el-select>
        </el-form-item>
        <el-form-item label="单价"><el-input-number v-model="form.price" :min="0" /></el-form-item>
        <el-form-item label="安全库存"><el-input-number v-model="form.safeStock" :min="0" /></el-form-item>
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
import { goodsApi, dictionaryApi } from '../api'

interface Goods {
  id: string
  code: string
  name: string
  specification?: string
  unit?: string
  price: number
  safeStock: number
  remark?: string
}

interface DictItem {
  id: string
  code: string
  name: string
  type: string
  remark?: string
}

const list = ref<Goods[]>([])
const unitList = ref<DictItem[]>([])
const specList = ref<DictItem[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const form = ref<Goods>({ id: '', code: '', name: '', specification: '', unit: '', price: 0, safeStock: 0, remark: '' })

const loadData = async () => {
  try {
    const res: any = await goodsApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const loadDicts = async () => {
  try {
    const unitRes: any = await dictionaryApi.getByType('unit')
    if (unitRes.code === 200) unitList.value = unitRes.data || []
    const specRes: any = await dictionaryApi.getByType('specification')
    if (specRes.code === 200) specList.value = specRes.data || []
  } catch (e) { console.error(e) }
}

const openDialog = (row?: Goods) => {
  form.value = row ? { ...row } : { id: '', code: '', name: '', specification: '', unit: '', price: 0, safeStock: 0, remark: '' }
  isEdit.value = !!row
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    let res: any
    if (isEdit.value) {
      res = await goodsApi.update(form.value as any)
    } else {
      res = await goodsApi.create(form.value as any)
    }
    if (res.code === 200) {
      ElMessage.success(res.message || '操作成功')
      dialogVisible.value = false
      loadData()
    } else {
      ElMessage.error(res.message || '操作失败')
    }
  } catch (e: any) {
    ElMessage.error(e?.message || '操作失败')
  }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    await goodsApi.delete(id)
    ElMessage.success('删除成功')
    loadData()
  } catch { }
}

onMounted(() => {
  loadData()
  loadDicts()
})
</script>