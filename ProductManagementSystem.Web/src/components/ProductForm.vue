<template>
  <el-dialog
    :title="isEdit ? 'Edit Product' : 'Add New Product'"
    v-model="dialogVisible"
    width="600px"
    :before-close="handleClose"
  >
    <el-form
      ref="productForm"
      :model="form"
      :rules="rules"
      label-width="120px"
      @submit.native.prevent="handleSubmit"
    >
      <el-form-item label="Product Name" prop="name">
        <el-input
          v-model="form.name"
          placeholder="Enter product name"
          maxlength="100"
          show-word-limit
        />
      </el-form-item>

      <el-form-item label="Unit Type" prop="quantityPerUnit">
        <el-select
          v-model="form.quantityPerUnit"
          placeholder="Select unit type"
          style="width: 100%"
          :loading="lookupLoading"
        >
          <el-option
            v-for="unitType in unitTypes"
            :key="unitType.value"
            :label="unitType.label"
            :value="unitType.value"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="Reorder Level" prop="reorderLevel">
        <el-input-number
          v-model="form.reorderLevel"
          :min="0"
          :max="999999"
          style="width: 100%"
          placeholder="Enter reorder level"
        />
      </el-form-item>

      <el-form-item label="Supplier" prop="supplierId">
        <el-select
          v-model="form.supplierId"
          placeholder="Select supplier"
          style="width: 100%"
          filterable
        >
          <el-option
            v-for="supplier in suppliers"
            :key="supplier.id"
            :label="supplier.name"
            :value="supplier.id"
          />
        </el-select>
      </el-form-item>

      <el-form-item label="Unit Price" prop="unitPrice">
        <el-input-number
          v-model="form.unitPrice"
          :min="0.01"
          :max="999999.99"
          :precision="2"
          style="width: 100%"
          placeholder="Enter unit price"
        />
      </el-form-item>

      <el-form-item label="Units In Stock" prop="unitsInStock">
        <el-input-number
          v-model="form.unitsInStock"
          :min="0"
          :max="999999"
          style="width: 100%"
          placeholder="Enter units in stock"
        />
      </el-form-item>

      <el-form-item label="Units On Order" prop="unitsOnOrder">
        <el-input-number
          v-model="form.unitsOnOrder"
          :min="0"
          :max="999999"
          style="width: 100%"
          placeholder="Enter units on order"
        />
      </el-form-item>
    </el-form>

    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">Cancel</el-button>
        <el-button type="primary" @click="handleSubmit" :loading="loading">
          {{ isEdit ? 'Update' : 'Create' }}
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, reactive, watch, onMounted, computed } from 'vue'
import { ElMessage } from 'element-plus'
import { useLookup } from '@/composables/useLookup'

interface Product {
  id?: number
  name: string
  quantityPerUnit: string
  reorderLevel: number
  supplierId: number
  unitPrice: number
  unitsInStock: number
  unitsOnOrder: number
}

interface Supplier {
  id: number
  name: string
}

interface Props {
  visible: boolean
  product?: Product | null
  isEdit?: boolean
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'saved'): void
}

const props = withDefaults(defineProps<Props>(), {
  isEdit: false,
  product: null
})

const emit = defineEmits<Emits>()

const productForm = ref()
const loading = ref(false)
const suppliers = ref<Supplier[]>([])

// Use the lookup composable
const { unitTypes, loading: lookupLoading, error: lookupError } = useLookup()

const dialogVisible = computed({
  get: () => props.visible,
  set: (value: boolean) => emit('update:visible', value)
})

const form = reactive<Product>({
  name: '',
  quantityPerUnit: '',
  reorderLevel: 0,
  supplierId: 0,
  unitPrice: 0,
  unitsInStock: 0,
  unitsOnOrder: 0
})

const rules = {
  name: [
    { required: true, message: 'Product name is required', trigger: 'blur' },
    { min: 2, max: 100, message: 'Length should be 2 to 100 characters', trigger: 'blur' }
  ],
  quantityPerUnit: [
    { required: true, message: 'Unit type is required', trigger: 'change' }
  ],
  reorderLevel: [
    { required: true, message: 'Reorder level is required', trigger: 'blur' },
    { type: 'number', min: 0, message: 'Reorder level must be non-negative', trigger: 'blur' }
  ],
  supplierId: [
    { required: true, message: 'Supplier is required', trigger: 'change' }
  ],
  unitPrice: [
    { required: true, message: 'Unit price is required', trigger: 'blur' },
    { type: 'number', min: 0.01, message: 'Unit price must be greater than 0', trigger: 'blur' }
  ],
  unitsInStock: [
    { required: true, message: 'Units in stock is required', trigger: 'blur' },
    { type: 'number', min: 0, message: 'Units in stock must be non-negative', trigger: 'blur' }
  ],
  unitsOnOrder: [
    { required: true, message: 'Units on order is required', trigger: 'blur' },
    { type: 'number', min: 0, message: 'Units on order must be non-negative', trigger: 'blur' }
  ]
}

const loadSuppliers = async () => {
  try {
    const response = await fetch('http://localhost:5000/api/suppliers')
    suppliers.value = await response.json()
  } catch (error) {
    console.error('Failed to load suppliers:', error)
    ElMessage.error('Failed to load suppliers')
  }
}

const resetForm = () => {
  form.name = ''
  form.quantityPerUnit = ''
  form.reorderLevel = 0
  form.supplierId = 0
  form.unitPrice = 0
  form.unitsInStock = 0
  form.unitsOnOrder = 0
}

const handleClose = () => {
  emit('update:visible', false)
  resetForm()
}

const handleSubmit = async () => {
  try {
    const valid = await productForm.value.validate()
    if (!valid) return

    loading.value = true

    const url = props.isEdit 
      ? `http://localhost:5000/api/products/${props.product?.id}`
      : 'http://localhost:5000/api/products'
    
    const method = props.isEdit ? 'PUT' : 'POST'
    
    const response = await fetch(url, {
      method,
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(form)
    })

    if (response.ok) {
      ElMessage.success(
        props.isEdit ? 'Product updated successfully' : 'Product created successfully'
      )
      emit('saved')
      handleClose()
    } else {
      const error = await response.text()
      ElMessage.error(`Failed to ${props.isEdit ? 'update' : 'create'} product: ${error}`)
    }
  } catch (error) {
    console.error('Error saving product:', error)
    ElMessage.error('An error occurred while saving the product')
  } finally {
    loading.value = false
  }
}

watch(() => props.visible, (newVal) => {
  if (newVal && props.product && props.isEdit) {
    Object.assign(form, props.product)
  } else if (newVal) {
    resetForm()
  }
})

onMounted(() => {
  loadSuppliers()
  
  // Handle lookup errors
  if (lookupError.value) {
    ElMessage.error(`Failed to load unit types: ${lookupError.value}`)
  }
})
</script>

<style scoped>
.dialog-footer {
  text-align: right;
}

.el-form-item {
  margin-bottom: 20px;
}

.el-input-number {
  width: 100%;
}
</style> 