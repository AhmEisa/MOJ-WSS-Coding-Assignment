<template>
  <div class="suppliers-container">
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <span>Supplier List</span>
        </div>
      </template>
      
      <div class="actions-bar">
        <el-button type="primary" @click="showCreateDialog = true">
          <el-icon><Plus /></el-icon>
          Add Supplier
        </el-button>
        <div class="search-section">
          <el-input
            v-model="searchQuery"
            placeholder="Search suppliers by name or product count..."
            style="width: 350px;"
            clearable
            @input="handleSearch"
            @clear="clearSearch"
          >
            <template #prefix>
              <el-icon><Search /></el-icon>
            </template>
          </el-input>
          <span class="search-count" v-if="searchQuery.trim()">
            Found {{ filteredSuppliers.length }} of {{ suppliers.length }} suppliers
          </span>
        </div>
      </div>
      
      <el-table 
        :data="filteredSuppliers" 
        style="width: 100%" 
        class="suppliers-table"
        v-loading="loading"
      >
        <el-table-column prop="id" label="ID" width="80" />
        <el-table-column prop="name" label="Name" />
        <el-table-column prop="productCount" label="Products Count" width="150" />
        <el-table-column label="Actions" width="200" fixed="right">
          <template #default="scope">
            <el-button size="small" @click="editSupplier(scope.row)">Edit</el-button>
            <el-button 
              size="small" 
              type="danger" 
              @click="deleteSupplier(scope.row)"
              :loading="scope.row.deleting"
            >
              Delete
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- Supplier Form Dialog -->
    <SupplierForm
      v-model:visible="showCreateDialog"
      :supplier="editingSupplier"
      :is-edit="!!editingSupplier"
      @saved="handleSupplierSaved"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Search } from '@element-plus/icons-vue'
import SupplierForm from '../components/SupplierForm.vue'

interface Supplier {
  id: number
  name: string
  productCount?: number
  deleting?: boolean
}

const suppliers = ref<Supplier[]>([])
const loading = ref(false)
const showCreateDialog = ref(false)
const editingSupplier = ref<Supplier | null>(null)
const searchQuery = ref('')

const filteredSuppliers = computed(() => {
  if (!searchQuery.value.trim()) return suppliers.value
  
  const query = searchQuery.value.toLowerCase().trim()
  return suppliers.value.filter(supplier => 
    supplier.name.toLowerCase().includes(query) ||
    (supplier.productCount !== undefined && supplier.productCount.toString().includes(query))
  )
})

const loadSuppliers = async () => {
  try {
    loading.value = true
    const response = await fetch('http://localhost:5000/api/suppliers')
    if (response.ok) {
      suppliers.value = await response.json()
    } else {
      ElMessage.error('Failed to load suppliers')
    }
  } catch (error) {
    console.error('Failed to load suppliers:', error)
    ElMessage.error('Failed to load suppliers')
  } finally {
    loading.value = false
  }
}

const handleSearch = () => {
  // Trigger reactive update - search is handled by computed property
  // This function can be used for additional search logic if needed
}

const clearSearch = () => {
  searchQuery.value = ''
}

const editSupplier = (supplier: Supplier) => {
  editingSupplier.value = { ...supplier }
  showCreateDialog.value = true
}

const deleteSupplier = async (supplier: Supplier) => {
  try {
    const confirmed = await ElMessageBox.confirm(
      `Are you sure you want to delete "${supplier.name}"? This will also delete all associated products.`,
      'Confirm Delete',
      {
        confirmButtonText: 'Delete',
        cancelButtonText: 'Cancel',
        type: 'warning'
      }
    )

    if (confirmed) {
      supplier.deleting = true
      
      const response = await fetch(`http://localhost:5000/api/suppliers/${supplier.id}`, {
        method: 'DELETE'
      })

      if (response.ok) {
        ElMessage.success('Supplier deleted successfully')
        await loadSuppliers()
      } else {
        const error = await response.text()
        ElMessage.error(`Failed to delete supplier: ${error}`)
      }
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('Error deleting supplier:', error)
      ElMessage.error('An error occurred while deleting the supplier')
    }
  } finally {
    supplier.deleting = false
  }
}

const handleSupplierSaved = () => {
  loadSuppliers()
  editingSupplier.value = null
}

onMounted(() => {
  loadSuppliers()
})
</script>

<style scoped>
.suppliers-container {
  padding: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 18px;
  font-weight: bold;
}

.actions-bar {
  margin-bottom: 20px;
  display: flex;
  align-items: center;
  flex-wrap: wrap;
  gap: 20px;
}

.search-section {
  display: flex;
  align-items: center;
  gap: 10px;
}

.search-count {
  font-size: 14px;
  color: #606266;
}

.suppliers-table {
  margin-top: 20px;
}

/* Responsive adjustments */
@media (max-width: 768px) {
  .suppliers-container {
    padding: 10px;
  }
  
  .el-table {
    font-size: 14px;
  }
  
  .actions-bar {
    flex-direction: column;
    align-items: stretch;
    gap: 15px;
  }
  
  .actions-bar .el-input {
    margin-left: 0 !important;
    width: 100% !important;
  }
}
</style> 