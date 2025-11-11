<template>
  <div class="segmented" role="radiogroup" :aria-label="ariaLabel">
    <button
      v-for="opt in options"
      :key="String(opt.value)"
      class="segmented-item"
      :class="{ active: isActive(opt.value) }"
      role="radio"
      :aria-checked="isActive(opt.value)"
      type="button"
      @click="onSelect(opt.value)"
      @keydown.left.prevent="focusPrev(opt.value)"
      @keydown.right.prevent="focusNext(opt.value)"
    >
      <span class="label">{{ opt.label }}</span>
    </button>
  </div>
</template>

<script setup lang="ts">
type OptionValue = string | number
interface SegmentedOption { label: string; value: OptionValue }

const props = defineProps<{
  modelValue: OptionValue
  options: SegmentedOption[]
  ariaLabel?: string
}>()
const emit = defineEmits<{ (e: 'update:modelValue', v: OptionValue): void }>()

function isActive(v: OptionValue): boolean { return v === props.modelValue }
function onSelect(v: OptionValue) { emit('update:modelValue', v) }
function focusPrev(current: OptionValue) {
  const idx = props.options.findIndex(o => o.value === current)
  const prev = props.options[(idx - 1 + props.options.length) % props.options.length]
  emit('update:modelValue', prev.value)
}
function focusNext(current: OptionValue) {
  const idx = props.options.findIndex(o => o.value === current)
  const next = props.options[(idx + 1) % props.options.length]
  emit('update:modelValue', next.value)
}
</script>

<style scoped>
.segmented {
  display: grid;
  grid-auto-flow: column;
  gap: .4rem;
  padding: .35rem;
  background: var(--ui-surface);
  border: 1px solid var(--ui-border);
  border-radius: 12px;
  width: 100%;
}
.segmented-item {
  border: 1px solid transparent;
  background: transparent;
  color: var(--ui-text);
  padding: .55rem .9rem;
  border-radius: 10px;
  cursor: pointer;
  transition: background .2s ease, color .2s ease, border-color .2s ease, box-shadow .2s ease;
}
.segmented-item:hover { background: color-mix(in oklab, var(--ui-primary) 8%, transparent); }
.segmented-item.active {
  background: color-mix(in oklab, var(--ui-primary) 14%, transparent);
  border-color: color-mix(in oklab, var(--ui-primary) 28%, var(--ui-border));
  box-shadow: inset 0 0 0 1px color-mix(in oklab, var(--ui-primary) 20%, transparent);
}
.label { font-weight: 600; font-size: .95rem; }
</style>
