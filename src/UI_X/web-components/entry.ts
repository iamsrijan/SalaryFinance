import { defineCustomElement } from 'vue';
import ProductCardCe from '../components/ProductCard.vue';
import OrderSummaryCe from '../components/OrderSummary.vue';

/**
 * Web Component entry point.
 * Wraps Vue 3 SFC components as standard Custom Elements (Web Components)
 * for consumption in any framework — including Vue 2 (UI_Host).
 *
 * Each component gets:
 * - Shadow DOM encapsulation (zero CSS leak)
 * - Standard Custom Element lifecycle
 * - Attribute-based props and CustomEvent-based emits
 */

// Convert Vue SFC → Custom Element class
const ProductCardElement = defineCustomElement(ProductCardCe as any);
const OrderSummaryElement = defineCustomElement(OrderSummaryCe as any);

// Register as custom elements with the 'uix-' prefix
export function register() {
  if (!customElements.get('uix-product-card')) {
    customElements.define('uix-product-card', ProductCardElement);
  }
  if (!customElements.get('uix-order-summary')) {
    customElements.define('uix-order-summary', OrderSummaryElement);
  }
}

// Auto-register on import
register();

export { ProductCardElement, OrderSummaryElement };
