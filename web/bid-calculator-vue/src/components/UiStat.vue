<template>
  <div class="ui-stat">
    <span class="label">{{ label }}</span>
    <span class="value"><slot /></span>
  </div>
</template>

<script setup lang="ts">
const props = defineProps<{ label: string }>()
</script>

<style scoped>
.ui-stat {
  display: grid;
  grid-template-columns: 1fr auto;
  gap: .75rem;
  padding: .5rem 0;
  align-items: center;
}
.label { color: var(--ui-muted); }
.value { font-weight: 600; }
</style>
