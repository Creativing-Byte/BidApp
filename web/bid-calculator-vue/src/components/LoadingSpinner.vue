<template>
  <div class="spinner" role="status" aria-live="polite" aria-label="Loading">
    <span class="sr-only">Loading</span>
  </div>
</template>

<script setup lang="ts"></script>

<style scoped>
.spinner {
  --size: 22px;
  width: var(--size);
  height: var(--size);
  border-radius: 999px;
  border: 3px solid color-mix(in oklab, var(--ui-primary) 18%, transparent);
  border-top-color: var(--ui-primary);
  animation: spin .9s linear infinite;
  margin: .25rem 0;
}
@keyframes spin { to { transform: rotate(360deg) } }
.sr-only {
  position: absolute; width: 1px; height: 1px; padding: 0; margin: -1px; overflow: hidden; clip: rect(0,0,0,0); border: 0;
}
</style>
