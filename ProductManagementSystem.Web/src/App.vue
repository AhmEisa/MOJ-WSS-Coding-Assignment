<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRoute } from 'vue-router'

const route = useRoute()
const activeIndex = computed(() => route.path)
</script>

<template>
  <div id="app">
    <el-container>
      <el-header>
        <el-menu
          :default-active="activeIndex"
          class="el-menu-demo"
          mode="horizontal"
          router
        >
          <el-menu-item index="/" class="brand-item">Product Management System</el-menu-item>
          <el-menu-item index="/products">Products</el-menu-item>
          <el-menu-item index="/suppliers">Suppliers</el-menu-item>
          <el-menu-item index="/statistics">Statistics</el-menu-item>
        </el-menu>
      </el-header>
      
      <el-main>
        <router-view />
      </el-main>
    </el-container>
  </div>
</template>

<style>
* {
  box-sizing: border-box;
}

html, body {
  margin: 0;
  padding: 0;
  height: 100%;
}

#app {
  font-family: Avenir, Helvetica, Arial, sans-serif;
  -webkit-font-smoothing: antialiased;
  -moz-osx-font-smoothing: grayscale;
  color: #2c3e50;
  height: 100vh;
  min-height: 100vh;
  display: flex;
  flex-direction: column;
}

.el-container {
  height: 100%;
  min-height: 100vh;
}

.el-header {
  padding: 0;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
  background-color: #fff;
  height: auto !important;
  min-height: 60px;
  flex-shrink: 0;
}

.el-main {
  padding: 20px;
  background-color: #f5f7fa;
  flex: 1;
  min-height: calc(100vh - 60px);
  overflow-x: auto;
}

.el-menu {
  border-bottom: none;
  display: flex;
  justify-content: flex-start;
  align-items: center;
  height: 60px;
  padding: 0 20px;
}

.el-menu-item {
  font-weight: 500;
  padding: 0 25px;
  height: 60px;
  line-height: 60px;
  font-size: 16px;
  white-space: nowrap;
  flex-shrink: 0;
}

.brand-item {
  font-weight: 600;
  font-size: 18px;
  color: #409eff;
  margin-right: 20px;
}

.el-menu-item:hover {
  background-color: #ecf5ff;
}

.el-menu-item.is-active {
  color: #409eff;
  border-bottom: 2px solid #409eff;
}

/* Ensure Element Plus components are visible */
.el-card {
  margin-bottom: 20px;
  border-radius: 8px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
}

.el-card__header {
  background-color: #fafafa;
  border-bottom: 1px solid #ebeef5;
}

.el-button {
  border-radius: 4px;
}

.el-table {
  border-radius: 8px;
  overflow: hidden;
}

.el-table th {
  background-color: #fafafa;
  font-weight: 600;
}

/* Responsive design for large screens */
@media (min-width: 1200px) {
  .el-main {
    padding: 30px 40px;
  }
  
  .el-menu-item {
    padding: 0 30px;
    font-size: 16px;
  }
  
  .brand-item {
    font-size: 20px;
  }
}

@media (min-width: 1600px) {
  .el-main {
    padding: 40px 60px;
  }
  
  .el-menu-item {
    padding: 0 35px;
    font-size: 17px;
  }
  
  .brand-item {
    font-size: 22px;
  }
}

@media (min-width: 1920px) {
  .el-main {
    padding: 50px 80px;
  }
  
  .el-menu-item {
    padding: 0 40px;
    font-size: 18px;
  }
  
  .brand-item {
    font-size: 24px;
  }
}

/* Ensure proper spacing on ultra-wide screens */
@media (min-width: 2560px) {
  .el-main {
    padding: 60px 100px;
    max-width: 2400px;
    margin: 0 auto;
  }
  
  .el-menu-item {
    padding: 0 45px;
    font-size: 19px;
  }
  
  .brand-item {
    font-size: 26px;
  }
}

/* Mobile responsive adjustments */
@media (max-width: 768px) {
  .el-menu {
    justify-content: center;
    padding: 0 10px;
  }
  
  .el-menu-item {
    padding: 0 15px;
    font-size: 14px;
  }
  
  .brand-item {
    font-size: 16px;
    margin-right: 10px;
  }
}
</style>
