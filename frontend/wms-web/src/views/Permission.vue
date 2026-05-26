<template>
  <div class="permission">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()" v-if="hasPermission('PERMISSION-create')">新增权限</el-button>
        <el-select v-model="searchForm.type" placeholder="选择类型" clearable style="width: 150px; margin-left: 10px;" @change="handleSearch">
          <el-option label="菜单" value="menu" />
          <el-option label="按钮" value="button" />
          <el-option label="API" value="api" />
        </el-select>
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
        <el-table-column prop="code" label="编码" />
        <el-table-column prop="name" label="名称" />
        <el-table-column prop="type" label="类型">
          <template #default="{ row }">
            <el-tag v-if="row.type === 'menu'" type="success">菜单</el-tag>
            <el-tag v-else-if="row.type === 'button'" type="warning">按钮</el-tag>
            <el-tag v-else-if="row.type === 'api'" type="info">API</el-tag>
            <span v-else>{{ row.type }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="remark" label="备注" />
        <el-table-column label="操作" width="150">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)" v-if="hasPermission('PERMISSION-edit')">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row.id)" v-if="hasPermission('PERMISSION-delete')">删除</el-button>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑权限' : '新增权限'" width="500px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="编码"><el-input v-model="form.code" /></el-form-item>
        <el-form-item label="名称"><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="类型">
          <el-select v-model="form.type" style="width: 100%;">
            <el-option label="菜单" value="menu" />
            <el-option label="按钮" value="button" />
            <el-option label="API" value="api" />
          </el-select>
        </el-form-item>
        <el-form-item label="上级ID"><el-input v-model="form.parentId" /></el-form-item>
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
import { permissionApi, userApi } from '../api'

interface Permission {
  id: string
  code: string
  name: string
  type: string
  parentId?: string
  remark?: string
}

const list = ref<Permission[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const form = ref<Permission>({ id: '', code: '', name: '', type: 'menu', parentId: '', remark: '' })
const searchForm = ref({ keyword: '', type: '' })
const pageIndex = ref(1)
const pageSize = ref(10)
const total = ref(0)
const permissions = ref<string[]>([])

const hasPermission = (code: string) => {
  return permissions.value.includes('ALL') || permissions.value.includes(code)
}

const loadData = async () => {
  try {
    const res: any = await permissionApi.getPage({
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
  searchForm.value.type = ''
  pageIndex.value = 1
  loadData()
}

const openDialog = (row?: Permission) => {
  if (row) {
    form.value = { ...row }
    isEdit.value = true
  } else {
    form.value = { id: '', code: '', name: '', type: 'menu', parentId: '', remark: '' }
    isEdit.value = false
  }
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    if (isEdit.value) {
      await permissionApi.update(form.value as any)
      ElMessage.success('更新成功')
    } else {
      await permissionApi.create(form.value as any)
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    loadData()
  } catch (e) { ElMessage.error('操作失败') }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    await permissionApi.delete(id)
    ElMessage.success('删除成功')
    loadData()
  } catch { }
}

onMounted(async () => {
  loadData()
  try {
    const res: any = await userApi.getPermissions()
    if (res.code === 200) {
      permissions.value = (res.data || []).map((p: any) => p.code)
      if (permissions.value.length === 0) permissions.value = ['ALL']
    }
  } catch (e) {
    console.error(e)
    permissions.value = ['ALL']
  }
})
</script>