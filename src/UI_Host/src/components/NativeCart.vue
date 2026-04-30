<template>
  <div class="native-cart">
    <div v-if="items.length === 0" class="empty-cart">
      <p>Your cart is empty. Add products from the Web Components below!</p>
    </div>

    <div v-else>
      <div class="cart-items">
        <div v-for="item in items" :key="item.id" class="cart-item">
          <div class="item-info">
            <span class="item-name">{{ item.name }}</span>
            <span class="item-qty">x{{ item.quantity }}</span>
          </div>
          <span class="item-price">${{ (item.price * item.quantity).toFixed(2) }}</span>
        </div>
      </div>

      <div class="cart-footer">
        <div class="cart-total">
          <span>Total:</span>
          <span class="total-price">${{ total.toFixed(2) }}</span>
        </div>
        <button class="clear-btn" @click="$emit('clear')">Clear Cart</button>
      </div>
    </div>
  </div>
</template>

<script>
/**
 * NativeCart — A pure Vue 2 component (host-native).
 * Receives cart items populated by UI_X Web Component events.
 * Demonstrates data flowing from Web Components → Vue 2 host → native component.
 */
export default {
  name: 'NativeCart',
  props: {
    items: {
      type: Array,
      default: () => [],
    },
  },
  computed: {
    total() {
      return this.items.reduce((sum, item) => sum + item.price * item.quantity, 0);
    },
  },
};
</script>

<style scoped>
.native-cart {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 1rem;
}

.empty-cart {
  text-align: center;
  color: #94a3b8;
  padding: 1rem;
  font-size: 0.9rem;
}

.cart-items {
  margin-bottom: 1rem;
}

.cart-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0.5rem 0;
  border-bottom: 1px solid #f1f5f9;
}

.item-info {
  display: flex;
  gap: 0.5rem;
  align-items: center;
}

.item-name {
  font-weight: 500;
  font-size: 0.9rem;
}

.item-qty {
  color: #64748b;
  font-size: 0.8rem;
}

.item-price {
  font-weight: 600;
  color: #1e40af;
}

.cart-footer {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding-top: 0.75rem;
  border-top: 2px solid #e2e8f0;
}

.cart-total {
  display: flex;
  gap: 0.5rem;
  font-weight: 600;
}

.total-price {
  color: #1e40af;
  font-size: 1.1rem;
}

.clear-btn {
  background: #ef4444;
  color: white;
  border: none;
  padding: 0.4rem 1rem;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.85rem;
  transition: background 0.15s;
}

.clear-btn:hover {
  background: #dc2626;
}
</style>
