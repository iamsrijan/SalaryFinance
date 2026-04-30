<template>
  <div class="remote-page">
    <div class="remote-banner">
      <p>
        This entire page is composed of <strong>UI_X Web Components</strong>.
        The Vue 2 host only provides the navigation shell and routing.
      </p>
    </div>

    <!--
      Page 2 (Remote): Entire page content sourced from UI_X.
      All components below are Vue 3 Web Components rendered in Shadow DOM.
    -->
    <div class="remote-content">
      <!-- Order Summary Web Components -->
      <uix-order-summary
        v-for="order in orders"
        :key="order.id"
        :order="JSON.stringify(order)"
        @status-change="handleStatusChange"
        style="margin-bottom: 1.5rem; display: block;"
      />

      <!-- Product Cards Web Components -->
      <h2 class="section-title">Featured Products</h2>
      <div class="product-grid">
        <uix-product-card
          v-for="product in products"
          :key="product.id"
          :product="JSON.stringify(product)"
          @add-to-cart="handleAddToCart"
        />
      </div>
    </div>

    <!-- Event monitor (minimal host-native element to show data flow) -->
    <div v-if="events.length" class="event-monitor">
      <h3>Event Log (host-side)</h3>
      <div v-for="(evt, i) in events" :key="i" class="event-entry">
        <span class="event-type">{{ evt.type }}</span>
        <span class="event-detail">{{ evt.summary }}</span>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'RemoteView',
  data() {
    return {
      orders: [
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
      ],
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
      ],
      events: [],
    };
  },
  methods: {
    handleStatusChange(event) {
      const detail = event.detail ? event.detail[0] : event;
      this.events.unshift({
        type: 'status-change',
        summary: `Order #${detail.orderId} → ${detail.newStatus}`,
      });

      const order = this.orders.find((o) => o.id === detail.orderId);
      if (order) order.status = detail.newStatus;
    },
    handleAddToCart(event) {
      const product = event.detail ? event.detail[0] : event;
      this.events.unshift({
        type: 'add-to-cart',
        summary: `Added "${product.name}" ($${product.price})`,
      });
    },
  },
};
</script>

<style scoped>
.remote-banner {
  background: #eff6ff;
  border: 1px solid #bfdbfe;
  border-radius: 8px;
  padding: 1rem;
  margin-bottom: 1.5rem;
  font-size: 0.9rem;
  color: #1e40af;
}

.section-title {
  font-size: 1.3rem;
  margin: 2rem 0 1rem;
  padding-bottom: 0.5rem;
  border-bottom: 2px solid #e2e8f0;
}

.product-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 1rem;
}

.event-monitor {
  margin-top: 2rem;
  background: #f8fafc;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 1rem;
}

.event-monitor h3 {
  font-size: 1rem;
  margin-bottom: 0.75rem;
}

.event-entry {
  display: flex;
  gap: 0.75rem;
  padding: 0.4rem 0;
  border-bottom: 1px solid #f1f5f9;
  font-size: 0.85rem;
}

.event-type {
  background: #e0e7ff;
  color: #3730a3;
  padding: 0.15rem 0.5rem;
  border-radius: 4px;
  font-size: 0.75rem;
  font-weight: 600;
  white-space: nowrap;
}

.event-detail {
  color: #475569;
}
</style>
