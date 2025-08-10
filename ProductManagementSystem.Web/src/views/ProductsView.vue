<template>
  <div class="products">
    <el-card>
      <template #header>
        <div class="card-header">
          <h2>Products Management</h2>
        </div>
      </template>
      
      <div class="actions-bar">
        <el-button type="primary" @click="showCreateDialog = true">
          <el-icon><Plus /></el-icon>
          Add Product
        </el-button>
        <div class="search-section">
          <el-input
            v-model="searchQuery"
            placeholder="Search products by name, unit type, supplier, price, stock, orders, or reorder level..."
            style="width: 400px;"
            clearable
            @input="handleSearch"
            @clear="clearSearch"
          >
            <template #prefix>
              <el-icon><Search /></el-icon>
            </template>
          </el-input>
          <span class="search-count" v-if="searchQuery.trim()">
            Found {{ filteredProducts.length }} of {{ products.length }} products
          </span>
        </div>
      </div>
      
      <el-table 
        :data="filteredProducts" 
        style="width: 100%" 
        class="products-table"
        v-loading="loading"
      >
        <el-table-column prop="id" label="ID" width="80" />
        <el-table-column prop="name" label="Name" />
        <el-table-column prop="quantityPerUnit" label="Unit" width="100" />
        <el-table-column prop="unitPrice" label="Price" width="120">
          <template #default="scope">
            ${{ scope.row.unitPrice?.toFixed(2) || '0.00' }}
          </template>
        </el-table-column>
        <el-table-column prop="unitsInStock" label="In Stock" width="100" />
        <el-table-column prop="reorderLevel" label="Reorder Level" width="120" />
        <el-table-column prop="supplierName" label="Supplier" />
        <el-table-column label="Actions" width="200" fixed="right">
          <template #default="scope">
            <el-button size="small" @click="editProduct(scope.row)">Edit</el-button>
            <el-button 
              size="small" 
              type="danger" 
              @click="deleteProduct(scope.row)"
              :loading="scope.row.deleting"
            >
              Delete
            </el-button>
          </template>
        </el-table-column>
      </el-table>
    </el-card>

    <!-- Product Form Dialog -->
    <ProductForm
      v-model:visible="showCreateDialog"
      :product="editingProduct"
      :is-edit="!!editingProduct"
      @saved="handleProductSaved"
    />
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { ElMessage, ElMessageBox } from 'element-plus'
import { Plus, Search } from '@element-plus/icons-vue'
import ProductForm from '../components/ProductForm.vue'

interface Product {
  id: number
  name: string
  quantityPerUnit: string
  reorderLevel: number
  supplierId: number
  unitPrice: number
  unitsInStock: number
  unitsOnOrder: number
  supplierName?: string
  deleting?: boolean
}

const products = ref<Product[]>([])
const loading = ref(false)
const showCreateDialog = ref(false)
const editingProduct = ref<Product | null>(null)
const searchQuery = ref('')

const filteredProducts = computed(() => {
  if (!searchQuery.value.trim()) return products.value
  
  const query = searchQuery.value.toLowerCase().trim()
  return products.value.filter(product => 
    product.name.toLowerCase().includes(query) ||
    product.quantityPerUnit.toLowerCase().includes(query) ||
    (product.supplierName && product.supplierName.toLowerCase().includes(query)) ||
    product.unitPrice.toString().includes(query) ||
    product.unitsInStock.toString().includes(query) ||
    product.unitsOnOrder.toString().includes(query) ||
    product.reorderLevel.toString().includes(query)
  )
})

const loadProducts = async () => {
  try {
    loading.value = true
    const response = await fetch('http://localhost:5000/api/products')
    if (response.ok) {
      products.value = await response.json()
    } else {
      ElMessage.error('Failed to load products')
    }
  } catch (error) {
    console.error('Failed to load products:', error)
    ElMessage.error('Failed to load products')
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

const editProduct = (product: Product) => {
  editingProduct.value = { ...product }
  showCreateDialog.value = true
}

const deleteProduct = async (product: Product) => {
  try {
    const confirmed = await ElMessageBox.confirm(
      `Are you sure you want to delete "${product.name}"?`,
      'Confirm Delete',
      {
        confirmButtonText: 'Delete',
        cancelButtonText: 'Cancel',
        type: 'warning'
      }
    )

    if (confirmed) {
      product.deleting = true
      
      const response = await fetch(`http://localhost:5000/api/products/${product.id}`, {
        method: 'DELETE'
      })

      if (response.ok) {
        ElMessage.success('Product deleted successfully')
        await loadProducts()
      } else {
        const error = await response.text()
        ElMessage.error(`Failed to delete product: ${error}`)
      }
    }
  } catch (error) {
    if (error !== 'cancel') {
      console.error('Error deleting product:', error)
      ElMessage.error('An error occurred while deleting the product')
    }
  } finally {
    product.deleting = false
  }
}

const handleProductSaved = () => {
  loadProducts()
  editingProduct.value = null
}

onMounted(() => {
  loadProducts()
})
</script>

<style scoped>
.products {
  max-width: 100%;
  margin: 0 auto;
}

.card-header h2 {
  margin: 0;
  color: #409eff;
  font-size: 2em;
  font-weight: 600;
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
  font-size: 0.9em;
  color: #909399;
  margin-left: 10px;
}

.products-table {
  margin-top: 20px;
}

.el-table {
  border-radius: 8px;
  overflow: hidden;
}

.el-table th {
  background-color: #fafafa;
  font-weight: 600;
  color: #606266;
}

.el-table td {
  padding: 12px 0;
}

.el-button {
  margin-right: 8px;
}

.el-button:last-child {
  margin-right: 0;
}

/* Responsive design for different screen sizes */
@media (min-width: 768px) {
  .products {
    padding: 0 20px;
  }
  
  .card-header h2 {
    font-size: 2.2em;
  }
}

@media (min-width: 1200px) {
  .products {
    padding: 0 40px;
    max-width: 1400px;
  }
  
  .card-header h2 {
    font-size: 2.5em;
  }
  
  .products-table {
    margin-top: 30px;
  }
}

@media (min-width: 1600px) {
  .products {
    padding: 0 60px;
    max-width: 1600px;
  }
  
  .card-header h2 {
    font-size: 2.8em;
  }
  
  .products-table {
    margin-top: 40px;
  }
  
  .el-table th,
  .el-table td {
    font-size: 16px;
  }
}

@media (min-width: 1920px) {
  .products {
    padding: 0 80px;
    max-width: 1800px;
  }
  
  .card-header h2 {
    font-size: 3em;
  }
  
  .products-table {
    margin-top: 50px;
  }
  
  .el-table th,
  .el-table td {
    font-size: 18px;
  }
}

@media (min-width: 2560px) {
  .products {
    padding: 0 100px;
    max-width: 2200px;
  }
  
  .card-header h2 {
    font-size: 3.5em;
  }
  
  .products-table {
    margin-top: 60px;
  }
  
  .el-table th,
  .el-table td {
    font-size: 20px;
  }
}

/* Ensure proper spacing on mobile devices */
@media (max-width: 767px) {
  .products {
    padding: 0 10px;
  }
  
  .card-header h2 {
    font-size: 1.8em;
  }
  
  .products-table {
    margin-top: 15px;
  }
  
  .el-table th,
  .el-table td {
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