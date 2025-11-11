<template>
  <label class="ui-field">
    <span class="ui-label" v-if="label">{{ label }}</span>
    <div class="ui-input-wrap" :class="{ invalid }">
      <select class="ui-input" :value="modelValue" @change="$emit('update:modelValue', ($event.target as HTMLSelectElement).value)">
        <slot />
      </select>
    </div>
    <small v-if="hint && !invalid" class="hint">{{ hint }}</small>
    <small v-if="invalid && error" class="error">{{ error }}</small>
  </label>
</template>

<script setup lang="ts">
const props = defineProps<{
  modelValue: string | number | null
  label?: string
  hint?: string
  error?: string
  invalid?: boolean
}>()
const emit = defineEmits<{ (e: 'update:modelValue', value: string | number | null): void }>()
</script>

<style scoped>
.ui-field { display: block; }
.ui-label { display:block; font-weight: 600; margin-bottom: .35rem; }
.ui-input-wrap { position: relative; }
.ui-input {
  width: 100%;
  padding: .7rem .9rem;
  border-radius: 12px;
  border: 1px solid var(--ui-border);
  background: var(--ui-input);
  color: var(--ui-text);
  outline: none;
  transition: border-color .2s ease, box-shadow .2s ease;
}
.ui-input:focus { border-color: var(--ui-primary); box-shadow: 0 0 0 4px color-mix(in oklab, var(--ui-primary) 18%, transparent); }
.ui-input-wrap.invalid .ui-input { border-color: var(--ui-danger); }
.hint { color: var(--ui-muted); }
.error { color: var(--ui-danger); }
</style>
