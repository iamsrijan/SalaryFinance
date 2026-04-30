<template>
  <div class="hybrid-page">
    <h1>Hybrid Page</h1>
    <p class="subtitle">
      This page mixes <strong>native Vue 2 components</strong> with
      <strong>UI_X Web Components</strong> (Vue 3) side by side.
    </p>

    <!-- Native Vue 2 section -->
    <section class="section">
      <h2>Native Vue 2: Cart Summary</h2>
      <NativeCart :items="cartItems" @clear="clearCart" />
    </section>

    <!-- UI_X Web Component: Product Cards -->
    <section class="section">
      <h2>UI_X Web Components: Product Cards</h2>
      <p class="hint">
        These are Vue 3 Web Components rendered inside Shadow DOM.
        Click "Add to Cart" to send data back to the Vue 2 host.
      </p>
      <div class="product-grid">
        <!--
          Web Component consumption:
          - Props passed via kebab-case attributes (Vue 2 → Web Component)
          - Events received via @add-to-cart (Web Component → Vue 2)
          - :product passes serialized JSON attribute
        -->
        <uix-product-card
          v-for="product in products"
          :key="product.id"
          :product="JSON.stringify(product)"
          @add-to-cart="handleAddToCart"
        />
      </div>
    </section>

    <!-- Data flow demonstration -->
    <section class="section" v-if="lastEvent">
      <h2>Bi-directional Data Flow</h2>
      <div class="event-log">
        <p><strong>Last event from Web Component:</strong></p>
        <pre>{{ JSON.stringify(lastEvent, null, 2) }}</pre>
      </div>
    </section>
  </div>
</template>

<script>
import NativeCart from '../components/NativeCart.vue';

export default {
  name: 'HybridView',
  components: { NativeCart },
  data() {
    return {
      products: [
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
      ],
      cartItems: [],
      lastEvent: null,
    };
  },
  methods: {
    /**
     * Handler for the CustomEvent emitted by the <uix-product-card> Web Component.
     * Demonstrates data flowing FROM a Vue 3 Web Component TO the Vue 2 host.
     */
    handleAddToCart(event) {
      // CustomEvent detail contains the product data from the Web Component
      const product = event.detail ? event.detail[0] : event;
      this.lastEvent = { type: 'add-to-cart', product, timestamp: new Date().toISOString() };

      const existing = this.cartItems.find((item) => item.id === product.id);
      if (existing) {
        existing.quantity += 1;
      } else {
        this.cartItems.push({ ...product, quantity: 1 });
      }
    },
    clearCart() {
      this.cartItems = [];
    },
  },
};
</script>

<style scoped>
.hybrid-page h1 {
  font-size: 1.8rem;
  margin-bottom: 0.5rem;
}

.subtitle {
  color: #64748b;
  margin-bottom: 2rem;
}

.section {
  margin-bottom: 2rem;
}

.section h2 {
  font-size: 1.2rem;
  margin-bottom: 0.75rem;
  padding-bottom: 0.5rem;
  border-bottom: 2px solid #e2e8f0;
}

.hint {
  color: #64748b;
  font-size: 0.85rem;
  margin-bottom: 1rem;
}

.product-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 1rem;
}

.event-log {
  background: #f8fafc;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 1rem;
}

.event-log pre {
  background: #1e293b;
  color: #e2e8f0;
  padding: 1rem;
  border-radius: 4px;
  overflow-x: auto;
  font-size: 0.8rem;
  margin-top: 0.5rem;
}
</style>
