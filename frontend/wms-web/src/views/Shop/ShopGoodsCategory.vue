<template>
  <div class="shop-goods-category">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新增分类</el-button>
      </template>
      <el-table :data="treeData" stripe size="small" row-key="id" empty-text="暂无数据">
        <el-table-column prop="name" label="分类名称" />
        <el-table-column label="图标" width="80">
          <template #default="{ row }">
            <el-avatar v-if="row.icon" :src="getIconUrl(row.icon)" size="small" />
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column prop="sort" label="排序" width="80" />
        <el-table-column label="状态" width="80">
          <template #default="{ row }">
            <el-tag :type="row.status === 0 ? 'success' : 'info'" size="small">
              {{ row.status === 0 ? '启用' : '禁用' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row, 1)">添加子分类</el-button>
            <el-button size="small" @click="openDialog(row, 2)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑分类' : '新增分类'" width="500px">
      <el-form :model="form" label-width="80px">
        <el-form-item v-if="isChild" label="上级分类">
          <el-input :value="parentName" disabled />
        </el-form-item>
        <el-form-item v-else label="上级分类">
          <el-select v-model="form.parentId" placeholder="请选择上级分类" clearable style="width: 100%;">
            <el-option v-for="item in parentList" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="名称"><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="图标">
          <el-upload class="avatar-uploader" :show-file-list="false" :before-upload="beforeUpload" :http-request="handleUpload">
            <img v-if="form.icon" :src="getIconUrl(form.icon)" class="avatar" />
            <el-icon v-else class="avatar-uploader-icon"><Plus /></el-icon>
          </el-upload>
        </el-form-item>
        <el-form-item label="排序"><el-input-number v-model="form.sort" :min="0" /></el-form-item>
        <el-form-item label="状态">
          <el-radio-group v-model="form.status">
            <el-radio :label="0">启用</el-radio>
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
import { ref, onMounted, computed } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus } from '@element-plus/icons-vue'
import { shopGoodsCategoryApi, uploadApi } from '../../api'

interface Category {
  id: string
  name: string
  icon?: string
  parentId?: string
  sort: number
  status: number
  children?: Category[]
}

const list = ref<Category[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const isChild = ref(false)
const parentName = ref('')
const form = ref<Category>({ id: '', name: '', icon: '', parentId: '', sort: 0, status: 0 })

const parentList = computed(() => list.value.filter(x => !x.parentId))

const getIconUrl = (icon: string) => {
  if (!icon) return ''
  return icon.startsWith('http') ? icon : `http://localhost:5002${icon}`
}

const treeData = computed(() => {
  return list.value
    .filter(x => !x.parentId)
    .map(parent => ({
      ...parent,
      children: list.value.filter(x => x.parentId === parent.id)
    }))
})

const loadData = async () => {
  try {
    const res: any = await shopGoodsCategoryApi.getAll()
    if (res.code === 200) list.value = res.data || []
  } catch (e) { console.error(e) }
}

const beforeUpload = (file: File) => {
  const isImage = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'].includes(file.type)
  const isLt2M = file.size / 1024 / 1024 < 2
  if (!isImage) ElMessage.error('只能上传 JPG/PNG/GIF/WEBP 格式图片')
  if (!isLt2M) ElMessage.error('图片大小不能超过 2MB')
  return isImage && isLt2M
}

const handleUpload = async (options: any) => {
  const { file } = options
  const formData = new FormData()
  formData.append('file', file)

  try {
    const res = await fetch('http://localhost:5002/api/upload/image', {
      method: 'POST',
      body: formData
    })
    const resData = await res.json()
    if (resData.code === 200) {
      form.value.icon = resData.data
      ElMessage.success('上传成功')
    } else {
      ElMessage.error(resData.message || '上传失败')
    }
  } catch (e: any) {
    console.error('Upload error:', e)
    ElMessage.error('上传失败')
  }
}

const openDialog = (row?: Category, type = 0) => {
  if (type === 1) {
    isEdit.value = false
    isChild.value = true
    parentName.value = row?.name || ''
    form.value = { id: '', name: '', icon: '', parentId: row?.id || '', sort: 0, status: 0 }
  } else if (type === 2) {
    isEdit.value = true
    isChild.value = false
    form.value = row ? { ...row } : { id: '', name: '', icon: '', parentId: '', sort: 0, status: 0 }
  } else {
    isEdit.value = false
    isChild.value = false
    form.value = { id: '', name: '', icon: '', parentId: '', sort: 0, status: 0 }
  }
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    if (isEdit.value) await shopGoodsCategoryApi.update(form.value as any)
    else await shopGoodsCategoryApi.create(form.value as any)
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadData()
  } catch { ElMessage.error('操作失败') }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    const res: any = await shopGoodsCategoryApi.delete(id)
    if (res.code === 200) {
      ElMessage.success('删除成功')
      loadData()
    } else {
      ElMessage.error(res.message || '删除失败')
    }
  } catch (e: any) {
    if (e !== 'cancel') ElMessage.error(e?.message || '删除失败')
  }
}

onMounted(() => loadData())
</script>

<style scoped>
.avatar-uploader { border: 1px dashed #d9d9d9; border-radius: 8px; cursor: pointer; width: 100px; height: 100px; display: flex; align-items: center; justify-content: center; overflow: hidden; }
.avatar-uploader:hover { border-color: #409eff; }
.avatar-uploader-icon { font-size: 28px; color: #8c939d; }
.avatar { width: 100px; height: 100px; object-fit: cover; }
</style>
