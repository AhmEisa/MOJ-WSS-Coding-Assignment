<template>
  <el-dialog
    :title="isEdit ? 'Edit Supplier' : 'Add New Supplier'"
    v-model="dialogVisible"
    width="500px"
    :before-close="handleClose"
  >
    <el-form
      ref="supplierForm"
      :model="form"
      :rules="rules"
      label-width="120px"
      @submit.native.prevent="handleSubmit"
    >
      <el-form-item label="Supplier Name" prop="name">
        <el-input
          v-model="form.name"
          placeholder="Enter supplier name"
          maxlength="100"
          show-word-limit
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
import { ref, reactive, watch, computed } from 'vue'
import { ElMessage } from 'element-plus'

interface Supplier {
  id?: number
  name: string
}

interface Props {
  visible: boolean
  supplier?: Supplier | null
  isEdit?: boolean
}

interface Emits {
  (e: 'update:visible', value: boolean): void
  (e: 'saved'): void
}

const props = withDefaults(defineProps<Props>(), {
  isEdit: false,
  supplier: null
})

const emit = defineEmits<Emits>()

const supplierForm = ref()
const loading = ref(false)

const dialogVisible = computed({
  get: () => props.visible,
  set: (value: boolean) => emit('update:visible', value)
})

const form = reactive<Supplier>({
  name: ''
})

const rules = {
  name: [
    { required: true, message: 'Supplier name is required', trigger: 'blur' },
    { min: 2, max: 100, message: 'Length should be 2 to 100 characters', trigger: 'blur' }
  ]
}

const resetForm = () => {
  form.name = ''
}

const handleClose = () => {
  emit('update:visible', false)
  resetForm()
}

const handleSubmit = async () => {
  try {
    const valid = await supplierForm.value.validate()
    if (!valid) return

    loading.value = true

    const url = props.isEdit 
      ? `http://localhost:5000/api/suppliers/${props.supplier?.id}`
      : 'http://localhost:5000/api/suppliers'
    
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
        props.isEdit ? 'Supplier updated successfully' : 'Supplier created successfully'
      )
      emit('saved')
      handleClose()
    } else {
      const error = await response.text()
      ElMessage.error(`Failed to ${props.isEdit ? 'update' : 'create'} supplier: ${error}`)
    }
  } catch (error) {
    console.error('Error saving supplier:', error)
    ElMessage.error('An error occurred while saving the supplier')
  } finally {
    loading.value = false
  }
}

watch(() => props.visible, (newVal) => {
  if (newVal && props.supplier && props.isEdit) {
    Object.assign(form, props.supplier)
  } else if (newVal) {
    resetForm()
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
</style> 