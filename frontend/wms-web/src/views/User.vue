<template>
  <div class="user">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()" v-if="hasPermission('USER-create')">新增用户</el-button>
      </template>
      <el-form :model="searchForm" inline @submit.prevent="handleSearch">
        <el-form-item label="关键词">
          <el-input v-model="searchForm.keyword" placeholder="用户名/姓名" clearable style="width: 200px;" />
        </el-form-item>
        <el-form-item>
          <el-button type="primary" @click="handleSearch">搜索</el-button>
          <el-button @click="handleReset">重置</el-button>
        </el-form-item>
      </el-form>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="userName" label="用户名" />
        <el-table-column prop="realName" label="姓名" />
        <el-table-column prop="role" label="角色">
          <template #default="{ row }">
            <el-tag v-if="row.role === '管理员'" type="danger">管理员</el-tag>
            <el-tag v-else-if="row.role === '仓库管理员'" type="success">仓库管理员</el-tag>
            <el-tag v-else-if="row.role === '操作员'" type="warning">操作员</el-tag>
            <el-tag v-else-if="row.role === '财务'" type="info">财务</el-tag>
            <span v-else>{{ row.role }}</span>
          </template>
        </el-table-column>
        <el-table-column prop="phone" label="手机号" />
        <el-table-column prop="email" label="邮箱" />
        <el-table-column label="操作" width="150">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)" v-if="hasPermission('USER-edit')">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row.id)" v-if="hasPermission('USER-delete')">删除</el-button>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑用户' : '新增用户'" width="500px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="用户名"><el-input v-model="form.userName" :disabled="isEdit" /></el-form-item>
        <el-form-item label="姓名"><el-input v-model="form.realName" /></el-form-item>
        <el-form-item label="密码">
          <el-input v-model="form.password" type="password" :placeholder="isEdit ? '留空则不修改密码' : ''" show-password />
        </el-form-item>
        <el-form-item label="手机号"><el-input v-model="form.phone" /></el-form-item>
        <el-form-item label="邮箱"><el-input v-model="form.email" /></el-form-item>
        <el-form-item label="角色">
          <el-select v-model="form.role" placeholder="请选择角色" clearable style="width: 100%;">
            <el-option v-for="item in roleList" :key="item.id" :label="item.name" :value="item.name" />
          </el-select>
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
import { ElMessage, ElMessageBox } from 'element-plus'
import { userApi, dictionaryApi } from '../api'

interface User {
  id: string
  userName: string
  realName: string
  password?: string
  phone?: string
  email?: string
  avatar?: string
  role?: string
}

interface DictItem {
  id: string
  code: string
  name: string
  type: string
  remark?: string
}

const list = ref<User[]>([])
const roleList = ref<DictItem[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const form = ref<User>({ id: '', userName: '', realName: '', password: '', phone: '', email: '', avatar: '', role: '' })
const searchForm = ref({ keyword: '' })
const pageIndex = ref(1)
const pageSize = ref(10)
const total = ref(0)
const permissions = ref<string[]>([])

const hasPermission = (code: string) => {
  return permissions.value.includes('ALL') || permissions.value.includes(code)
}

const loadData = async () => {
  try {
    const res: any = await userApi.getPage({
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

const loadRoles = async () => {
  try {
    const res: any = await dictionaryApi.getByType('role')
    if (res.code === 200) roleList.value = res.data || []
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

const openDialog = (row?: User) => {
  if (row) {
    form.value = { ...row, password: '' }
    isEdit.value = true
  } else {
    form.value = { id: '', userName: '', realName: '', password: '', phone: '', email: '', avatar: '', role: '' }
    isEdit.value = false
  }
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    if (isEdit.value) {
      await userApi.update(form.value as any)
      ElMessage.success('更新成功')
    } else {
      await userApi.create(form.value as any)
      ElMessage.success('创建成功')
    }
    dialogVisible.value = false
    loadData()
  } catch (e) { ElMessage.error('操作失败') }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    await userApi.delete(id)
    ElMessage.success('删除成功')
    loadData()
  } catch { }
}

onMounted(async () => {
  loadData()
  loadRoles()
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