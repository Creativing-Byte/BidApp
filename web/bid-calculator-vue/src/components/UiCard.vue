<template>
  <div class="ui-card" :class="variant">
    <slot />
  </div>
</template>

<script setup lang="ts">
const props = defineProps<{ variant?: 'default' | 'primary' | 'danger' }>()
</script>

<style scoped>
.ui-card {
  border: 1px solid var(--ui-border);
  background: var(--ui-surface);
  border-radius: 16px;
  padding: 1rem 1.25rem;
  box-shadow: 0 6px 20px rgba(0,0,0,.06);
  transition: transform .2s ease, box-shadow .2s ease;
}
.ui-card:hover {
  transform: translateY(-1px);
  box-shadow: 0 10px 28px rgba(0,0,0,.08);
}
.ui-card.primary { border-color: var(--ui-primary); }
.ui-card.danger { border-color: var(--ui-danger); }
</style>
