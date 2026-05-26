<template>
  <div class="role-container">
    <div class="role-left">
      <el-card class="role-list-card">
        <template #header>
          <span>角色列表</span>
        </template>
        <div class="role-list">
          <div
            v-for="role in roleList"
            :key="role.code"
            class="role-item"
            :class="{ active: selectedRole === role.code }"
            @click="selectRole(role)"
          >
            <span class="role-name">{{ role.name }}</span>
            <el-tag size="small" type="info">{{ role.code }}</el-tag>
          </div>
        </div>
      </el-card>
    </div>
    <div class="role-right">
      <el-card class="permission-card">
        <template #header>
          <span>分配权限 - {{ selectedRoleName }}</span>
          <div style="float: right; display: flex; gap: 10px;">
            <el-button type="text" @click="handleSelectAll" :disabled="!selectedRole">全选</el-button>
            <el-button type="text" @click="handleClearAll" :disabled="!selectedRole">清空</el-button>
            <el-button type="primary" size="small" @click="handleSavePermissions" :disabled="!selectedRole">
              保存权限
            </el-button>
          </div>
        </template>
        <el-tree
          ref="permissionTreeRef"
          :data="permissionTree"
          :props="{ label: 'name' }"
          node-key="id"
          show-checkbox
          default-expand-all
          check-strictly
          :disabled="!selectedRole"
        />
      </el-card>
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, nextTick, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { roleApi, permissionApi, userApi, dictionaryApi } from '../api'

interface Permission {
  id: string
  code: string
  name: string
  type: string
  parentId?: string
  remark?: string
  children?: Permission[]
}

interface DictItem {
  id: string
  code: string
  name: string
  type: string
}

const roleList = ref<DictItem[]>([])
const selectedRole = ref('')
const selectedRoleName = ref('')
const permissionTree = ref<Permission[]>([])
const permissionTreeRef = ref()
const permissions = ref<string[]>([])
const currentRoleId = ref('')

const hasPermission = (code: string) => {
  return permissions.value.includes('ALL') || permissions.value.includes(code)
}

watch(selectedRole, async (newRole) => {
  if (!newRole) return
  const role = roleList.value.find(r => r.code === newRole)
  if (!role) return

  currentRoleId.value = ''
  permissionTreeRef.value?.setCheckedKeys([])

  try {
    const res: any = await permissionApi.getAll()
    if (res.code === 200) {
      permissionTree.value = res.data || []
    }

    await nextTick()

    const roleRes: any = await roleApi.getByCode(role.code)
    if (roleRes.code === 200 && roleRes.data) {
      currentRoleId.value = roleRes.data.id
      const permRes: any = await roleApi.getPermissions(roleRes.data.id)
      if (permRes.code === 200) {
        const checkedIds = (permRes.data || []).map((rp: any) => rp.permissionId)
        await nextTick()
        permissionTreeRef.value?.setCheckedKeys(checkedIds)
      }
    }
  } catch (e) { console.error(e) }
})

const loadRoles = async () => {
  try {
    const res: any = await dictionaryApi.getByType('role')
    if (res.code === 200) roleList.value = res.data || []
  } catch (e) { console.error(e) }
}

const loadPermissions = async () => {
  try {
    const res: any = await permissionApi.getAll()
    if (res.code === 200) {
      permissionTree.value = res.data || []
    }
  } catch (e) { console.error(e) }
}

const buildTree = (permissions: Permission[]): Permission[] => {
  const map = new Map<string, Permission>()
  const roots: Permission[] = []

  permissions.forEach(p => {
    map.set(p.id, { ...p, children: [] })
  })

  map.forEach(p => {
    if (p.parentId && map.has(p.parentId)) {
      map.get(p.parentId)!.children!.push(p)
    } else {
      roots.push(p)
    }
  })

  return roots
}

const selectRole = (role: DictItem) => {
  selectedRole.value = role.code
  selectedRoleName.value = role.name
}

const handleSavePermissions = async () => {
  if (!selectedRole.value) {
    ElMessage.warning('请先选择角色')
    return
  }

  if (!currentRoleId.value) {
    ElMessage.warning('角色实体不存在，请先创建角色')
    return
  }

  const checkedNodes = permissionTreeRef.value?.getCheckedNodes(false) || []
  const checkedIds = checkedNodes.map((n: any) => n.id)
  try {
    await roleApi.assignPermissions({ roleId: currentRoleId.value, permissionIds: checkedIds })
    ElMessage.success('权限分配成功')
  } catch (e) { ElMessage.error('权限分配失败') }
}

const handleSelectAll = () => {
  const allIds = permissionTree.value.map((p: Permission) => p.id)
  permissionTreeRef.value?.setCheckedKeys(allIds)
}

const handleClearAll = () => {
  permissionTreeRef.value?.setCheckedKeys([])
}

onMounted(async () => {
  loadRoles()
  loadPermissions()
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

<style scoped>
.role-container {
  display: flex;
  gap: 20px;
  height: calc(100vh - 140px);
}

.role-left {
  width: 280px;
  flex-shrink: 0;
}

.role-right {
  flex: 1;
  min-width: 0;
}

.role-list-card {
  height: 100%;
}

.role-list-card :deep(.el-card__body) {
  padding: 0;
}

.role-list {
  max-height: calc(100vh - 220px);
  overflow-y: auto;
}

.role-item {
  padding: 12px 16px;
  cursor: pointer;
  border-bottom: 1px solid #f0f0f0;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.role-item:hover {
  background: #f5f7fa;
}

.role-item.active {
  background: #ecf5ff;
  border-left: 3px solid #409eff;
}

.role-name {
  font-size: 14px;
  color: #333;
}

.permission-card {
  height: 100%;
}

.permission-card :deep(.el-card__body) {
  max-height: calc(100vh - 200px);
  overflow-y: auto;
}
</style>