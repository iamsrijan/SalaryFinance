<script setup lang="ts">
/**
 * OrderSummary — Reusable component for displaying order details.
 * Emits 'status-change' when the status dropdown is changed.
 * Designed to be exported as a Web Component for cross-framework use.
 */
interface Address {
  street: string;
  city: string;
  state: string;
  zipCode: string;
  country: string;
}

interface Customer {
  fullName: string;
  email: string;
  loyaltyTier: string;
  shippingAddress: Address;
}

interface OrderItem {
  productName: string;
  quantity: number;
  unitPrice: number;
  lineTotal: number;
}

interface Order {
  id: number;
  orderDate: string;
  status: string;
  customer: Customer;
  items: OrderItem[];
  total: number;
  notes?: string;
}

const props = defineProps<{
  order: Order;
}>();

const emit = defineEmits<{
  (e: 'status-change', payload: { orderId: number; newStatus: string }): void;
}>();

const statusOptions = ['Pending', 'Processing', 'Shipped', 'Delivered', 'Cancelled'];

function onStatusChange(event: Event) {
  const select = event.target as HTMLSelectElement;
  emit('status-change', { orderId: props.order.id, newStatus: select.value });
}

function formatDate(iso: string): string {
  return new Date(iso).toLocaleDateString('en-US', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
  });
}

function statusColor(status: string): string {
  const colors: Record<string, string> = {
    Pending: 'bg-yellow-100 text-yellow-800',
    Processing: 'bg-blue-100 text-blue-800',
    Shipped: 'bg-indigo-100 text-indigo-800',
    Delivered: 'bg-green-100 text-green-800',
    Cancelled: 'bg-red-100 text-red-800',
  };
  return colors[status] ?? 'bg-gray-100 text-gray-800';
}
</script>

<template>
  <div class="bg-white rounded-lg shadow-md border border-gray-200 p-6">
    <!-- Header -->
    <div class="flex items-center justify-between mb-4">
      <div>
        <h3 class="text-lg font-semibold text-gray-900">Order #{{ order.id }}</h3>
        <p class="text-sm text-gray-500">{{ formatDate(order.orderDate) }}</p>
      </div>
      <div class="flex items-center gap-3">
        <span :class="['px-3 py-1 rounded-full text-xs font-medium', statusColor(order.status)]">
          {{ order.status }}
        </span>
        <select
          :value="order.status"
          @change="onStatusChange"
          class="text-sm border border-gray-300 rounded-md px-2 py-1 focus:ring-2 focus:ring-primary-500 focus:border-primary-500"
        >
          <option v-for="s in statusOptions" :key="s" :value="s">{{ s }}</option>
        </select>
      </div>
    </div>

    <!-- Customer Info -->
    <div class="mb-4 p-3 bg-gray-50 rounded-md">
      <p class="text-sm font-medium text-gray-700">{{ order.customer.fullName }}</p>
      <p class="text-xs text-gray-500">{{ order.customer.email }}</p>
      <p class="text-xs text-gray-500 mt-1">
        {{ order.customer.shippingAddress.street }},
        {{ order.customer.shippingAddress.city }},
        {{ order.customer.shippingAddress.state }}
        {{ order.customer.shippingAddress.zipCode }}
      </p>
      <span class="inline-block mt-1 text-xs bg-amber-100 text-amber-800 px-2 py-0.5 rounded">
        {{ order.customer.loyaltyTier }}
      </span>
    </div>

    <!-- Items Table -->
    <table class="w-full text-sm mb-4">
      <thead>
        <tr class="border-b border-gray-200">
          <th class="text-left py-2 text-gray-600 font-medium">Item</th>
          <th class="text-center py-2 text-gray-600 font-medium">Qty</th>
          <th class="text-right py-2 text-gray-600 font-medium">Price</th>
          <th class="text-right py-2 text-gray-600 font-medium">Total</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in order.items" :key="item.productName" class="border-b border-gray-100">
          <td class="py-2 text-gray-900">{{ item.productName }}</td>
          <td class="py-2 text-center text-gray-600">{{ item.quantity }}</td>
          <td class="py-2 text-right text-gray-600">${{ item.unitPrice.toFixed(2) }}</td>
          <td class="py-2 text-right font-medium text-gray-900">${{ item.lineTotal.toFixed(2) }}</td>
        </tr>
      </tbody>
      <tfoot>
        <tr class="border-t-2 border-gray-300">
          <td colspan="3" class="py-2 text-right font-semibold text-gray-900">Total</td>
          <td class="py-2 text-right font-bold text-primary-600">${{ order.total.toFixed(2) }}</td>
        </tr>
      </tfoot>
    </table>

    <!-- Notes -->
    <div v-if="order.notes" class="text-sm text-gray-600 italic bg-yellow-50 p-2 rounded">
      Note: {{ order.notes }}
    </div>
  </div>
</template>
