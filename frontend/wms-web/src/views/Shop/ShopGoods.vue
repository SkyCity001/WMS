<template>
  <div class="shop-goods">
    <el-card>
      <template #header>
        <el-button type="primary" @click="openDialog()">新增商品</el-button>
      </template>
      <el-table :data="list" stripe size="small" empty-text="暂无数据">
        <el-table-column label="图片" width="80">
          <template #default="{ row }">
            <el-avatar v-if="row.image" :src="getImageUrl(row.image)" size="small" shape="square" />
            <span v-else>-</span>
          </template>
        </el-table-column>
        <el-table-column prop="code" label="编码" />
        <el-table-column prop="name" label="名称" />
        <el-table-column prop="categoryName" label="分类" />
        <el-table-column prop="unit" label="单位" />
        <el-table-column prop="price" label="零售价" />
        <el-table-column prop="memberPrice" label="会员价" />
        <el-table-column prop="stock" label="库存" />
        <el-table-column prop="sales" label="销量" />
        <el-table-column label="上架" width="60">
          <template #default="{ row }">
            <el-tag :type="row.isOnline === 1 ? 'success' : 'info'" size="small">
              {{ row.isOnline === 1 ? '是' : '否' }}
            </el-tag>
          </template>
        </el-table-column>
        <el-table-column label="操作" width="200">
          <template #default="{ row }">
            <el-button size="small" @click="openDialog(row)">编辑</el-button>
            <el-button size="small" type="danger" @click="handleDelete(row.id)">删除</el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <el-dialog v-model="dialogVisible" :title="isEdit ? '编辑商品' : '新增商品'" width="600px">
      <el-form :model="form" label-width="80px">
        <el-form-item label="图片">
          <el-upload class="goods-uploader" :show-file-list="false" :before-upload="beforeUpload" :http-request="handleUpload">
            <img v-if="form.image" :src="getImageUrl(form.image)" class="goods-image" />
            <el-icon v-else class="goods-uploader-icon"><Plus /></el-icon>
          </el-upload>
        </el-form-item>
        <el-form-item label="编码"><el-input v-model="form.code" /></el-form-item>
        <el-form-item label="名称"><el-input v-model="form.name" /></el-form-item>
        <el-form-item label="分类">
          <el-select v-model="form.categoryId" placeholder="请选择分类" clearable style="width: 100%;">
            <el-option v-for="item in categoryList" :key="item.id" :label="item.name" :value="item.id" />
          </el-select>
        </el-form-item>
        <el-form-item label="单位"><el-input v-model="form.unit" /></el-form-item>
        <el-form-item label="零售价"><el-input-number v-model="form.price" :min="0" :precision="2" /></el-form-item>
        <el-form-item label="会员价"><el-input-number v-model="form.memberPrice" :min="0" :precision="2" /></el-form-item>
        <el-form-item label="成本价"><el-input-number v-model="form.costPrice" :min="0" :precision="2" /></el-form-item>
        <el-form-item label="库存"><el-input-number v-model="form.stock" :min="0" /></el-form-item>
        <el-form-item label="上架">
          <el-radio-group v-model="form.isOnline">
            <el-radio :label="1">是</el-radio>
            <el-radio :label="0">否</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item label="推荐">
          <el-switch v-model="form.isRecommend" :active-value="1" :inactive-value="0" />
        </el-form-item>
        <el-form-item label="热卖">
          <el-switch v-model="form.isHot" :active-value="1" :inactive-value="0" />
        </el-form-item>
        <el-form-item label="新品">
          <el-switch v-model="form.isNew" :active-value="1" :inactive-value="0" />
        </el-form-item>
        <el-form-item label="排序"><el-input-number v-model="form.sort" :min="0" /></el-form-item>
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
import { Plus } from '@element-plus/icons-vue'
import { shopGoodsApi, shopGoodsCategoryApi } from '../../api'

interface ShopGoods {
  id: string
  code: string
  name: string
  categoryId: string
  categoryName?: string
  image?: string
  unit?: string
  price: number
  memberPrice: number
  costPrice: number
  stock: number
  sales: number
  isOnline: number
  isRecommend: number
  isHot: number
  isNew: number
  sort: number
  remark?: string
}

interface Category {
  id: string
  name: string
}

const list = ref<ShopGoods[]>([])
const categoryList = ref<Category[]>([])
const dialogVisible = ref(false)
const isEdit = ref(false)
const form = ref<ShopGoods>({
  id: '', code: '', name: '', categoryId: '', image: '', unit: '', price: 0, memberPrice: 0,
  costPrice: 0, stock: 0, sales: 0, isOnline: 1, isRecommend: 0, isHot: 0, isNew: 0, sort: 0, remark: ''
})

const getImageUrl = (img: string) => img?.startsWith('http') ? img : `http://localhost:5002${img}`

const loadData = async () => {
  try {
    const res: any = await shopGoodsApi.getAllWithCategory()
    list.value = res.code === 200 ? (res.data || []) : []
  } catch (e) { console.error(e) }
}

const loadCategories = async () => {
  try {
    const res: any = await shopGoodsCategoryApi.getAll()
    if (res.code === 200) categoryList.value = res.data || []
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
      form.value.image = resData.data
      ElMessage.success('上传成功')
    } else {
      ElMessage.error(resData.message || '上传失败')
    }
  } catch (e) { ElMessage.error('上传失败') }
}

const openDialog = (row?: ShopGoods) => {
  form.value = row ? { ...row } : {
    id: '', code: '', name: '', categoryId: '', image: '', unit: '', price: 0, memberPrice: 0,
    costPrice: 0, stock: 0, sales: 0, isOnline: 1, isRecommend: 0, isHot: 0, isNew: 0, sort: 0, remark: ''
  }
  isEdit.value = !!row
  dialogVisible.value = true
}

const handleSave = async () => {
  try {
    if (isEdit.value) await shopGoodsApi.update(form.value as any)
    else await shopGoodsApi.create(form.value as any)
    ElMessage.success('操作成功')
    dialogVisible.value = false
    loadData()
  } catch { ElMessage.error('操作失败') }
}

const handleDelete = async (id: string) => {
  try {
    await ElMessageBox.confirm('确认删除?', '提示', { type: 'warning' })
    await shopGoodsApi.delete(id)
    ElMessage.success('删除成功')
    loadData()
  } catch { }
}

onMounted(() => {
  loadData()
  loadCategories()
})
</script>

<style scoped>
.goods-uploader { border: 1px dashed #d9d9d9; border-radius: 8px; cursor: pointer; width: 100px; height: 100px; display: flex; align-items: center; justify-content: center; overflow: hidden; }
.goods-uploader:hover { border-color: #409eff; }
.goods-uploader-icon { font-size: 28px; color: #8c939d; }
.goods-image { width: 100px; height: 100px; object-fit: cover; }
</style>
