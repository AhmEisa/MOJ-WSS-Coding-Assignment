<template>
  <div class="statistics-container">
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <span>Business Statistics</span>
        </div>
      </template>
      
      <el-row :gutter="20" class="stats-grid">
        <el-col :xs="24" :sm="12" :md="6" :lg="6" :xl="6">
          <el-card class="stat-card">
            <h3>Total Products</h3>
            <div class="stat-value">{{ statistics.totalProducts || 0 }}</div>
            <p>Products in inventory</p>
          </el-card>
        </el-col>
        
        <el-col :xs="24" :sm="12" :md="6" :lg="6" :xl="6">
          <el-card class="stat-card">
            <h3>Total Suppliers</h3>
            <div class="stat-value">{{ statistics.totalSuppliers || 0 }}</div>
            <p>Active suppliers</p>
          </el-card>
        </el-col>
        
        <el-col :xs="24" :sm="12" :md="6" :lg="6" :xl="6">
          <el-card class="stat-card">
            <h3>Products Needing Reorder</h3>
            <div class="stat-value">{{ statistics.productsNeedingReorderCount || 0 }}</div>
            <p>Below reorder level</p>
          </el-card>
        </el-col>
        
        <el-col :xs="24" :sm="12" :md="6" :lg="6" :xl="6">
          <el-card class="stat-card">
            <h3>Largest Supplier</h3>
            <div class="stat-value">{{ largestSupplierName || 'N/A' }}</div>
            <p>{{ statistics.largestSupplierProductCount || 0 }} products</p>
          </el-card>
        </el-col>
      </el-row>
      
      <el-row :gutter="20" class="stats-grid">
        <el-col :xs="24" :sm="24" :md="12" :lg="12" :xl="12">
          <el-card class="detail-card">
            <h3>Product with Minimum Orders</h3>
            <div v-if="statistics.productWithMinimumOrders" class="detail-content">
              <p><strong>Name:</strong> {{ statistics.productWithMinimumOrders.name }}</p>
              <p><strong>Price:</strong> ${{ statistics.productWithMinimumOrders.unitPrice }}</p>
              <p><strong>Stock:</strong> {{ statistics.productWithMinimumOrders.unitsInStock }}</p>
            </div>
            <div v-else class="detail-content">
              <p>No data available</p>
            </div>
          </el-card>
        </el-col>
        
        <el-col :xs="24" :sm="24" :md="12" :lg="12" :xl="12">
          <el-card class="detail-card">
            <h3>Products Needing Reorder</h3>
            <div v-if="statistics.productsNeedingReorder && statistics.productsNeedingReorder.length > 0" class="detail-content">
              <div v-for="product in statistics.productsNeedingReorder.slice(0, 3)" :key="product.id" class="product-item">
                <span>{{ product.name }}</span>
                <span class="stock-warning">Stock: {{ product.unitsInStock }}</span>
              </div>
              <div v-if="statistics.productsNeedingReorder.length > 3" class="more-items">
                +{{ statistics.productsNeedingReorder.length - 3 }} more
              </div>
            </div>
            <div v-else class="detail-content">
              <p>All products are above reorder level</p>
            </div>
          </el-card>
        </el-col>
      </el-row>
      
      <div class="actions-bar">
        <el-button type="primary" @click="loadStatistics" :loading="loading">
          Refresh Statistics
        </el-button>
      </div>
    </el-card>
  </div>
</template>

<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { statisticsApi } from '@/services/api'

interface ProductDto {
  id: number
  name: string
  unitPrice: number
  unitsInStock: number
  unitsOnOrder: number
  reorderLevel: number
  quantityPerUnit: string
  supplierId: number
}

interface SupplierDto {
  id: number
  name: string
  productCount?: number
}

interface StatisticsDto {
  totalProducts: number
  totalSuppliers: number
  productsNeedingReorder: ProductDto[]
  productsNeedingReorderCount: number
  largestSupplier: SupplierDto | null
  largestSupplierProductCount: number
  productWithMinimumOrders: ProductDto | null
}

const statistics = ref<StatisticsDto>({
  totalProducts: 0,
  totalSuppliers: 0,
  productsNeedingReorder: [],
  productsNeedingReorderCount: 0,
  largestSupplier: null,
  largestSupplierProductCount: 0,
  productWithMinimumOrders: null
})

const loading = ref(false)

const largestSupplierName = computed(() => {
  return statistics.value.largestSupplier?.name || 'N/A'
})

const loadStatistics = async () => {
  try {
    loading.value = true
    const response = await statisticsApi.getAll()
    statistics.value = response.data
  } catch (error) {
    console.error('Failed to load statistics:', error)
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadStatistics()
})
</script>

<style scoped>
.statistics-container {
  padding: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 18px;
  font-weight: bold;
}

.stats-grid {
  margin-bottom: 30px;
}

.stat-card {
  text-align: center;
  height: 180px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  border: none;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  transition: transform 0.3s ease, box-shadow 0.3s ease;
  margin-bottom: 20px;
}

.stat-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.stat-card h3 {
  margin: 0 0 15px 0;
  color: #409eff;
  font-size: 1.1em;
  font-weight: 600;
}

.stat-value {
  font-size: 2.2em;
  font-weight: 700;
  color: #303133;
  margin: 15px 0;
}

.stat-card p {
  margin: 0;
  color: #606266;
  font-size: 0.85em;
  line-height: 1.4;
}

.detail-card {
  height: 200px;
  border: none;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  transition: transform 0.3s ease, box-shadow 0.3s ease;
  margin-bottom: 20px;
}

.detail-card:hover {
  transform: translateY(-3px);
  box-shadow: 0 6px 20px rgba(0, 0, 0, 0.12);
}

.detail-card h3 {
  margin: 0 0 15px 0;
  color: #409eff;
  font-size: 1.1em;
  font-weight: 600;
  border-bottom: 2px solid #f0f0f0;
  padding-bottom: 8px;
}

.detail-content {
  padding: 10px 0;
}

.detail-content p {
  margin: 8px 0;
  color: #606266;
  font-size: 0.9em;
}

.product-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 8px 0;
  border-bottom: 1px solid #f5f5f5;
}

.product-item:last-child {
  border-bottom: none;
}

.stock-warning {
  color: #e6a23c;
  font-weight: 600;
  font-size: 0.85em;
}

.more-items {
  text-align: center;
  color: #909399;
  font-size: 0.85em;
  font-style: italic;
  margin-top: 10px;
  padding: 5px;
  background-color: #f5f5f5;
  border-radius: 4px;
}

.actions-bar {
  margin-top: 20px;
  text-align: center;
}

/* Responsive adjustments */
@media (max-width: 768px) {
  .statistics-container {
    padding: 10px;
  }
  
  .stat-card {
    height: 160px;
  }
  
  .stat-value {
    font-size: 1.8em;
  }
  
  .detail-card {
    height: 180px;
  }
}

@media (min-width: 1200px) {
  .statistics-container {
    padding: 30px 40px;
  }
  
  .stat-card {
    height: 200px;
  }
  
  .stat-value {
    font-size: 2.5em;
  }
  
  .detail-card {
    height: 220px;
  }
}

@media (min-width: 1600px) {
  .statistics-container {
    padding: 40px 60px;
  }
  
  .stat-card {
    height: 220px;
  }
  
  .stat-value {
    font-size: 2.8em;
  }
  
  .detail-card {
    height: 240px;
  }
}

@media (min-width: 1920px) {
  .statistics-container {
    padding: 50px 80px;
  }
  
  .stat-card {
    height: 240px;
  }
  
  .stat-value {
    font-size: 3.2em;
  }
  
  .detail-card {
    height: 260px;
  }
}

@media (min-width: 2560px) {
  .statistics-container {
    padding: 60px 100px;
    max-width: 2400px;
    margin: 0 auto;
  }
  
  .stat-card {
    height: 260px;
  }
  
  .stat-value {
    font-size: 3.5em;
  }
  
  .detail-card {
    height: 280px;
  }
}
</style> 