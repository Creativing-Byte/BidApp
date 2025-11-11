<template>
  <label class="ui-field">
    <span class="ui-label" v-if="label">{{ label }}</span>
    <div class="ui-input-wrap" :class="{ invalid }">
      <input
        v-bind="$attrs"
        class="ui-input"
        :value="modelValue"
        @input="$emit('update:modelValue', cast(($event.target as HTMLInputElement).value))"
        @keydown="handleKeydown"
        @beforeinput="handleBeforeInput"
        @paste="handlePaste"
        @drop="handleDrop"
      />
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
  type?: string
}>()
const emit = defineEmits<{ (e: 'update:modelValue', value: string | number | null): void }>()

function cast(v: string): string | number | null {
  if (props.type === 'number') {
    if (v === '') return null
    const normalized = v.replace(',', '.')
    const n = Number(normalized)
    return Number.isFinite(n) ? n : null
  }
  return v
}

function handleKeydown(e: KeyboardEvent) {
  if (props.type !== 'number') return
  // allow shortcuts (copy/paste/undo), navigation and editing keys
  if (e.ctrlKey || e.metaKey || e.altKey) return
  const allowedKeys = ['Backspace', 'Delete', 'Tab', 'Enter', 'Escape', 'ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End']
  if (allowedKeys.includes(e.key)) return

  const isDigit = /^[0-9]$/.test(e.key)
  const isDecimal = e.key === '.' || e.key === ','
  if (!isDigit && !isDecimal) {
    e.preventDefault()
    return
  }

  // only one decimal separator
  if (isDecimal) {
    const input = e.currentTarget as HTMLInputElement
    if (input.value.includes('.') || input.value.includes(',')) {
      e.preventDefault()
    }
  }
}

function handlePaste(e: ClipboardEvent) {
  if (props.type !== 'number') return
  const text = e.clipboardData?.getData('text') ?? ''
  // allow only digits with optional single decimal separator
  if (!/^\d*([.,]\d*)?$/.test(text)) {
    e.preventDefault()
  }
}

function handleBeforeInput(e: InputEvent) {
  if (props.type !== 'number') return
  // For direct text insertions, block any non-digit except one decimal separator
  if (e.inputType === 'insertText') {
    const data = (e as any).data as string | null
    if (!data) return
    if (!/^[0-9.,]+$/.test(data)) {
      e.preventDefault()
      return
    }
    const target = e.target as HTMLInputElement
    const next = (target.value.slice(0, target.selectionStart ?? target.value.length)
      + data
      + target.value.slice(target.selectionEnd ?? target.value.length))
    // ensure at most one decimal separator overall
    const decimals = (next.match(/[.,]/g) ?? []).length
    if (decimals > 1 || !/^\d*([.,]\d*)?$/.test(next)) {
      e.preventDefault()
    }
  }
}

function handleDrop(e: DragEvent) {
  if (props.type !== 'number') return
  const text = e.dataTransfer?.getData('text') ?? ''
  if (!/^\d*([.,]\d*)?$/.test(text)) {
    e.preventDefault()
  }
}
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
