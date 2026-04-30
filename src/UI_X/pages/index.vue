<script setup lang="ts">
/**
 * Home page — displays product catalog with sample data.
 */
import { ref } from 'vue';
import { useNotification } from '~/composables/useNotification';

const { success } = useNotification();

const products = ref([
  {
    id: 101,
    name: 'Wireless Mouse',
    description: 'Ergonomic wireless mouse with USB-C receiver.',
    price: 29.99,
    stockQuantity: 150,
    category: 'Electronics',
  },
  {
    id: 102,
    name: 'USB-C Hub',
    description: '7-in-1 USB-C hub with HDMI, SD card reader, and USB-A ports.',
    price: 49.99,
    stockQuantity: 75,
    category: 'Electronics',
  },
  {
    id: 103,
    name: 'Clean Code',
    description: 'A Handbook of Agile Software Craftsmanship by Robert C. Martin.',
    price: 34.99,
    stockQuantity: 200,
    category: 'Books',
  },
  {
    id: 104,
    name: 'Standing Desk Mat',
    description: 'Anti-fatigue comfort mat for standing desks.',
    price: 44.99,
    stockQuantity: 0,
    category: 'Office',
  },
]);

function handleAddToCart(product: any) {
  success(`Added "${product.name}" to cart!`);
}
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <NotificationToast />

    <!-- Header -->
    <header class="bg-white shadow-sm border-b border-gray-200">
      <div class="max-w-7xl mx-auto px-4 py-6">
        <h1 class="text-2xl font-bold text-gray-900">UI_X — Product Catalog</h1>
        <p class="mt-1 text-sm text-gray-500">Vue 3 + Nuxt 3 + Tailwind CSS Component Library</p>
      </div>
    </header>

    <!-- Navigation -->
    <nav class="max-w-7xl mx-auto px-4 py-3">
      <div class="flex gap-4">
        <NuxtLink to="/" class="text-primary-600 font-medium hover:underline">Products</NuxtLink>
        <NuxtLink to="/orders" class="text-gray-600 hover:text-primary-600 hover:underline">Orders</NuxtLink>
      </div>
    </nav>

    <!-- Product Grid -->
    <main class="max-w-7xl mx-auto px-4 py-6">
      <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
        <ProductCard
          v-for="product in products"
          :key="product.id"
          :product="product"
          @add-to-cart="handleAddToCart"
        />
      </div>
    </main>
  </div>
</template>
