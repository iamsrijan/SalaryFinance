<script setup lang="ts">
/**
 * ProductCard — Reusable card component for displaying a product.
 * Emits 'add-to-cart' with the product data when the button is clicked.
 * Designed to be exported as a Web Component for cross-framework use.
 */
interface Product {
  id: number;
  name: string;
  description: string;
  price: number;
  stockQuantity: number;
  category: string;
}

const props = defineProps<{
  product: Product;
}>();

const emit = defineEmits<{
  (e: 'add-to-cart', product: Product): void;
}>();

function handleAddToCart() {
  emit('add-to-cart', props.product);
}
</script>

<template>
  <div class="bg-white rounded-lg shadow-md overflow-hidden border border-gray-200 hover:shadow-lg transition-shadow duration-200">
    <!-- Category Badge -->
    <div class="px-4 pt-4">
      <span class="inline-block bg-primary-100 text-primary-800 text-xs font-semibold px-2.5 py-0.5 rounded">
        {{ product.category }}
      </span>
    </div>

    <!-- Content -->
    <div class="p-4">
      <h3 class="text-lg font-semibold text-gray-900 mb-1">{{ product.name }}</h3>
      <p class="text-sm text-gray-600 mb-3 line-clamp-2">{{ product.description }}</p>

      <div class="flex items-center justify-between">
        <span class="text-xl font-bold text-primary-600">${{ product.price.toFixed(2) }}</span>
        <span class="text-sm text-gray-500">
          {{ product.stockQuantity }} in stock
        </span>
      </div>
    </div>

    <!-- Action -->
    <div class="px-4 pb-4">
      <button
        @click="handleAddToCart"
        :disabled="product.stockQuantity === 0"
        class="w-full bg-primary-600 text-white py-2 px-4 rounded-md hover:bg-primary-700 disabled:bg-gray-300 disabled:cursor-not-allowed transition-colors duration-150 text-sm font-medium"
      >
        {{ product.stockQuantity > 0 ? 'Add to Cart' : 'Out of Stock' }}
      </button>
    </div>
  </div>
</template>
