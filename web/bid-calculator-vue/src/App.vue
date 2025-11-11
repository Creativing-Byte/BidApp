<script setup lang="ts">
import { ref, watch, computed } from 'vue'
import axios from 'axios'
import UiCard from './components/UiCard.vue'
import UiInput from './components/UiInput.vue'
import UiSegmented from './components/UiSegmented.vue'
import UiStat from './components/UiStat.vue'
import LoadingSpinner from './components/LoadingSpinner.vue'

type VehicleType = 'Common' | 'Luxury'
interface BidRequestDto { basePrice: number; vehicleType: VehicleType }
interface BidResponseDto {
  basePrice: number; vehicleType: VehicleType;
  basicBuyerFee: number; specialSellerFee: number;
  associationFee: number; storageFee: number; total: number;
}

const API_BASE = (import.meta as any).env?.VITE_API_BASE_URL ?? ''

const basePrice = ref<number | null>(null)
const vehicleType = ref<VehicleType>('Common')
const vehicleOptions = [
  { label: '🚗 Common', value: 'Common' as VehicleType },
  { label: '👑 Luxury', value: 'Luxury' as VehicleType },
]
const result = ref<BidResponseDto | null>(null)
const loading = ref(false)
const error = ref<string | null>(null)

const invalidBase = computed(() =>
  basePrice.value == null ||
  !Number.isFinite(basePrice.value as number) ||
  basePrice.value <= 0
)

const money = (v?: number) =>
  typeof v === 'number'
    ? new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(v)
    : '-'

async function fetchCalc() {
  if (invalidBase.value) return
  loading.value = true
  error.value = null
  try {
    const payload: BidRequestDto = { basePrice: basePrice.value ?? 0, vehicleType: vehicleType.value }
    const { data } = await axios.post<BidResponseDto>(`${API_BASE}/api/Bids/calculate`, payload)
    result.value = data
  } catch (e: any) {
    error.value = e?.message ?? 'Unknown error'
  } finally {
    loading.value = false
  }
}

watch([basePrice, vehicleType], () => {
  const t = setTimeout(fetchCalc, 240) // debounce
  return () => clearTimeout(t)
}, { immediate: true })

const feeRows = computed(() => result.value ? [
  { label: 'Basic buyer fee', value: result.value.basicBuyerFee },
  { label: 'Special seller fee', value: result.value.specialSellerFee },
  { label: 'Association fee',   value: result.value.associationFee },
  { label: 'Storage fee',       value: result.value.storageFee },
] : [])
</script>

<template>
  <div class="page">
    <header class="hero">
      <h1>Bid Calculator</h1>
      <p>Calculate fees and total by vehicle type.</p>
    </header>

    <div class="grid">
      <UiCard class="panel">
        <h2 class="panel-title">Parameters</h2>

        <UiInput
          type="number"
          label="Base price (USD)"
          v-model="basePrice"
          :invalid="invalidBase"
          error="Must be a number greater than 0"
          hint="Enter the auction base price"
          placeholder="Enter base price"
          inputmode="decimal"
          step="any"
          min="0.01"
          pattern="^[0-9]*[.,]?[0-9]+$" />

        <label class="ui-field">
          <span class="ui-label">Vehicle type</span>
          <UiSegmented
            :options="vehicleOptions"
            v-model="vehicleType"
            aria-label="Vehicle type" />
          <small class="hint">Affects the fees applied</small>
        </label>

        <div class="state-row">
          <LoadingSpinner v-if="loading" />
          <span v-if="loading">Calculating…</span>
        </div>

        <transition name="fade">
          <UiCard v-if="error" variant="danger" class="mt">
            <strong>Error:</strong> {{ error }}
          </UiCard>
        </transition>
      </UiCard>

      <transition name="slide-up">
        <UiCard v-if="result" class="panel highlight">
          <h2 class="panel-title">Fee breakdown</h2>
          <div class="stats">
            <UiStat v-for="row in feeRows" :key="row.label" :label="row.label">
              {{ money(row.value) }}
            </UiStat>
          </div>
          <hr class="divider" />
          <UiStat label="Base price">{{ money(result.basePrice) }}</UiStat>
          <div class="total">
            <span>Estimated total</span>
            <strong>{{ money(result.total) }}</strong>
          </div>
        </UiCard>
      </transition>
    </div>
  </div>
</template>

<style scoped>
.page { max-width: 1040px; margin: 0 auto; padding: 2rem 1rem 3rem; }
.hero { text-align: left; margin-bottom: 1.5rem; }
.hero h1 { margin: 0; font-size: 2.2rem; }
.hero p { margin: .25rem 0 0; color: var(--ui-muted); }

.grid {
  display: grid;
  grid-template-columns: 1fr;
  gap: 1rem;
}
@media (min-width: 920px) {
  .grid { grid-template-columns: 1fr 1fr; align-items: start; }
}
.panel-title { margin: 0 0 .75rem; font-size: 1.1rem; }
.panel.highlight { border-color: color-mix(in oklab, var(--ui-primary) 40%, var(--ui-border)); }
.state-row { display: flex; gap: .5rem; align-items: center; min-height: 28px; }
.divider { border: none; border-top: 1px solid var(--ui-border); margin: .75rem 0 1rem; }
.total { display: flex; justify-content: space-between; align-items: baseline; margin-top: .5rem; }
.total strong { font-size: 1.6rem; color: var(--ui-primary); }
.mt { margin-top: .5rem; }

/* transitions */
.fade-enter-active, .fade-leave-active { transition: opacity .18s ease; }
.fade-enter-from, .fade-leave-to { opacity: 0; }
.slide-up-enter-active { transition: transform .22s ease, opacity .22s ease; }
.slide-up-enter-from { opacity: 0; transform: translateY(6px); }
</style>
