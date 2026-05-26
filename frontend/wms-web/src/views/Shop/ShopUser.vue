<template>
  <div class="shop-user">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新增会员</el-button>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column prop="userNo" label="会员编号" />
        <el-table-column prop="userName" label="用户名" />
        <el-table-column prop="nickName" label="昵称" />
        <el-table-column prop="phone" label="手机号" />
        <el-table-column prop="email" label="邮箱" />
        <el-table-column label="性别" width="60">
          <template #default="{ row }">
            {{ row.gender === 1 ? '男' : row.gender === 2 ? '女' : '未知' }}
          </template>
        </el-table-column>
        <el-table-column label="等级" width="80">
          <template #default="{ row }">
            <el-tag v-if="row.level === 0" type="info">普通</el-tag>
            <el-tag v-else-if="row.level === 1" type="success">VIP</el-tag>
            <el-tag v-else-if="row.level === 2" type="warning">黄金</el-tag>
            <el-tag v-else type="danger">钻石</el-tag>
          </template>
        </el-table-column>
        <el-table-column prop="points" label="积分" />
        <el-table-column prop="balance" label="余额" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'success' : 'danger'" size="small">
              {{ row.status === 0 ? '正常' : '禁用' }}
            </el-tag>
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

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑会员' : '新增会员'" width="500px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="会员编号"><el-input v-model="form.userNo" /></el-form-item>
        <el-form-item label="用户名"><el-input v-model="form.userName" /></el-form-item>
        <el-form-item label="密码"><el-input v-model="form.password" type="password" show-password /></el-form-item>
        <el-form-item label="昵称"><el-input v-model="form.nickName" /></el-form-item>
        <el-form-item label="手机号"><el-input v-model="form.phone" /></el-form-item>
        <el-form-item label="邮箱"><el-input v-model="form.email" /></el-form-item>
        <el-form-item label="性别">
          <el-radio-group v-model="form.gender">
            <el-radio :label="0">未知</el-radio>
            <el-radio :label="1">男</el-radio>
            <el-radio :label="2">女</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="会员等级">
          <el-select v-model="form.level" style="width: 100%;">
            <el-option :label="0" value="0" />
            <el-option :label="1" value="1" />
            <el-option :label="2" value="2" />
            <el-option :label="3" value="3" />
          </el-select>
        </el-form-item>
        <el-form-item label="积分"><el-input-number v-model="form.points" :min="0" /></el-form-item>
        <el-form-item label="余额"><el-input-number v-model="form.balance" :min="0" :precision="2" /></el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="form.status">
            <el-radio :label="0">正常</el-radio>
            <el-radio :label="1">禁用</el-radio>
          </el-radio-group>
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
import { shopUserApi } from '../../api'

interface ShopUser {
  id: string
  userNo: string
  userName: string
  password: string
  nickName?: string
  phone?: string
  email?: string
  avatar?: string
  gender: number
  birthday?: string
  level: number
  points: number
  balance: number
  status: number
}

const list = ref<ShopUser[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const form = ref<ShopUser>({
  id: '', userNo: '', userName: '', password: '', gender: 0, level: 0, points: 0, balance: 0, status: 0
})

const loadData = async () => {
  try {
    const res: any = await shopUserApi.getAll()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const openDialog = (row?: ShopUser) => {
  form.value = row ? { ...row } : {
    id: '', userNo: '', userName: '', password: '', gender: 0, level: 0, points: 0, balance: 0, status: 0
  }
  isEdit.value = !!row
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    if (isEdit.value) await shopUserApi.update(form.value as any)
    else await shopUserApi.create(form.value as any)
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadData()
  } catch { ElMessage.error('操作失败') }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    await shopUserApi.delete(id)
    ElMessage.success('删除成功')
    loadData()
  } catch { }
}

onMounted(() => loadData())
</script>
