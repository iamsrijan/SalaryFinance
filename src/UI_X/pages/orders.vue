<script setup lang="ts">
/**
 * Orders page — displays order list with the OrderSummary component.
 */
import { ref } from 'vue';
import { useNotification } from '~/composables/useNotification';

const { info } = useNotification();

const orders = ref([
  {
    id: 1,
    orderDate: '2024-12-15T10:30:00Z',
    status: 'Shipped',
    customer: {
      fullName: 'Alice Johnson',
      email: 'alice@example.com',
      loyaltyTier: 'Gold',
      shippingAddress: {
        street: '123 Elm St',
        city: 'Portland',
        state: 'OR',
        zipCode: '97201',
        country: 'US',
      },
    },
    items: [
      { productName: 'Wireless Mouse', quantity: 2, unitPrice: 29.99, lineTotal: 59.98 },
      { productName: 'USB-C Hub', quantity: 1, unitPrice: 49.99, lineTotal: 49.99 },
    ],
    total: 109.97,
    notes: 'Please gift-wrap.',
  },
  {
    id: 2,
    orderDate: '2024-12-20T14:15:00Z',
    status: 'Pending',
    customer: {
      fullName: 'Bob Smith',
      email: 'bob@example.com',
      loyaltyTier: 'Bronze',
      shippingAddress: {
        street: '456 Oak Ave',
        city: 'Seattle',
        state: 'WA',
        zipCode: '98101',
        country: 'US',
      },
    },
    items: [
      { productName: 'Clean Code', quantity: 1, unitPrice: 34.99, lineTotal: 34.99 },
    ],
    total: 34.99,
  },
]);

function handleStatusChange(payload: { orderId: number; newStatus: string }) {
  const order = orders.value.find((o) => o.id === payload.orderId);
  if (order) {
    order.status = payload.newStatus;
    info(`Order #${payload.orderId} status changed to "${payload.newStatus}"`);
  }
}
</script>

<template>
  <div class="min-h-screen bg-gray-50">
    <NotificationToast />

    <!-- Header -->
    <header class="bg-white shadow-sm border-b border-gray-200">
      <div class="max-w-7xl mx-auto px-4 py-6">
        <h1 class="text-2xl font-bold text-gray-900">Orders</h1>
        <p class="mt-1 text-sm text-gray-500">Manage and track customer orders</p>
      </div>
    </header>

    <!-- Navigation -->
    <nav class="max-w-7xl mx-auto px-4 py-3">
      <div class="flex gap-4">
        <NuxtLink to="/" class="text-gray-600 hover:text-primary-600 hover:underline">Products</NuxtLink>
        <NuxtLink to="/orders" class="text-primary-600 font-medium hover:underline">Orders</NuxtLink>
      </div>
    </nav>

    <!-- Order List -->
    <main class="max-w-4xl mx-auto px-4 py-6 space-y-6">
      <OrderSummary
        v-for="order in orders"
        :key="order.id"
        :order="order"
        @status-change="handleStatusChange"
      />
    </main>
  </div>
</template>
