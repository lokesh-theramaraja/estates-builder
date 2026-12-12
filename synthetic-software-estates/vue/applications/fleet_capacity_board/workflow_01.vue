<script setup lang="ts">
import { computed, ref } from "vue";
const reference = ref("");
const status = ref<"READY" | "BLOCKED">("BLOCKED");
const canReserve = computed(() => reference.value.trim().length > 0 && status.value === "READY");
</script>

<template>
  <main class="capacity-board">
    <h1>Fleet Capacity Board</h1>
    <label>Route reference <input v-model="reference" required /></label>
    <p role="status">{{ canReserve ? "Capacity available" : "Check route and capacity" }}</p>
    <button :disabled="!canReserve">Reserve capacity</button>
  </main>
</template>

<style scoped>
.capacity-board { display: grid; gap: 1rem; max-width: 42rem; }
button:disabled { opacity: .55; cursor: not-allowed; }
</style>
