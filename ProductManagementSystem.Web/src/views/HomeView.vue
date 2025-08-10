<script setup lang="ts">
// Component logic can be added here if needed
</script>

<template>
  <div class="home-container">
    <el-card class="box-card">
      <template #header>
        <div class="card-header">
          <span>Welcome to Product Management System</span>
        </div>
      </template>
      <div class="welcome-content">
        <p>This system provides comprehensive management of products and suppliers with the following features:</p>
        <el-row :gutter="20" class="feature-grid">
          <el-col :xs="24" :sm="24" :md="8" :lg="8" :xl="8">
            <el-card class="feature-card">
              <h3>Products Management</h3>
              <p>Add, edit, delete, and search products. Track inventory levels and reorder points.</p>
              <el-button type="primary" @click="$router.push('/products')">Manage Products</el-button>
            </el-card>
          </el-col>
          <el-col :xs="24" :sm="24" :md="8" :lg="8" :xl="8">
            <el-card class="feature-card">
              <h3>Suppliers Management</h3>
              <p>Manage supplier information and track supplier relationships with products.</p>
              <el-button type="primary" @click="$router.push('/suppliers')">Manage Suppliers</el-button>
            </el-card>
          </el-col>
          <el-col :xs="24" :sm="24" :md="8" :lg="8" :xl="8">
            <el-card class="feature-card">
              <h3>Business Intelligence</h3>
              <p>View statistics including reorder alerts, supplier analysis, and order insights.</p>
              <el-button type="primary" @click="$router.push('/statistics')">View Statistics</el-button>
            </el-card>
          </el-col>
        </el-row>
      </div>
    </el-card>
  </div>
</template>

<style scoped>
.home-container {
  padding: 20px;
}

.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 18px;
  font-weight: bold;
}

.welcome-content {
  text-align: center;
}

.welcome-content p {
  font-size: 18px;
  margin-bottom: 30px;
  color: #606266;
  line-height: 1.6;
}

.feature-grid {
  margin-top: 30px;
}

.feature-card {
  text-align: center;
  height: 220px;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  border: none;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.08);
  transition: transform 0.3s ease, box-shadow 0.3s ease;
  margin-bottom: 20px;
}

.feature-card:hover {
  transform: translateY(-5px);
  box-shadow: 0 8px 25px rgba(0, 0, 0, 0.15);
}

.feature-card h3 {
  margin: 0 0 15px 0;
  color: #409eff;
  font-size: 1.3em;
  font-weight: 600;
}

.feature-card p {
  margin: 0 0 20px 0;
  color: #606266;
  font-size: 0.95em;
  line-height: 1.5;
  flex: 1;
}

/* Responsive adjustments */
@media (max-width: 768px) {
  .home-container {
    padding: 10px;
  }
  
  .feature-card {
    height: 200px;
  }
  
  .welcome-content p {
    font-size: 16px;
  }
}

@media (min-width: 1200px) {
  .home-container {
    padding: 30px 40px;
  }
  
  .feature-card {
    height: 240px;
  }
  
  .welcome-content p {
    font-size: 20px;
  }
}

@media (min-width: 1600px) {
  .home-container {
    padding: 40px 60px;
  }
  
  .feature-card {
    height: 260px;
  }
  
  .welcome-content p {
    font-size: 22px;
  }
}

@media (min-width: 1920px) {
  .home-container {
    padding: 50px 80px;
  }
  
  .feature-card {
    height: 280px;
  }
  
  .welcome-content p {
    font-size: 24px;
  }
}

@media (min-width: 2560px) {
  .home-container {
    padding: 60px 100px;
    max-width: 2400px;
    margin: 0 auto;
  }
  
  .feature-card {
    height: 300px;
  }
  
  .welcome-content p {
    font-size: 26px;
  }
}
</style>
