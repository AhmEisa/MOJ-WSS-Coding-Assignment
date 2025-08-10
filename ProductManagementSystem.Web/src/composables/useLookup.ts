import { ref, onMounted } from 'vue'
import { lookupApi } from '@/services/api'

export interface UnitTypeOption {
  value: string
  label: string
}

export function useLookup() {
  const unitTypes = ref<UnitTypeOption[]>([])
  const loading = ref(false)
  const error = ref<string | null>(null)

  const fetchUnitTypes = async () => {
    try {
      loading.value = true
      error.value = null
      const response = await lookupApi.getQuantityPerUnit()
      unitTypes.value = response.data
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch unit types'
      console.error('Error fetching unit types:', err)
    } finally {
      loading.value = false
    }
  }

  onMounted(() => {
    fetchUnitTypes()
  })

  return {
    unitTypes,
    loading,
    error,
    fetchUnitTypes
  }
} 