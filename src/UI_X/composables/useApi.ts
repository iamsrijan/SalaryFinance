import { ref } from 'vue';
import type { paths } from '~/api-types/api';

export function useApi(baseUrl: string = '/api') {
  const loading = ref(false);
  const error = ref<string | null>(null);

  async function fetchJson<T>(url: string, options?: RequestInit): Promise<T | null> {
    loading.value = true;
    error.value = null;

    try {
      const response = await fetch(`${baseUrl}${url}`, {
        headers: { 'Content-Type': 'application/json', Accept: 'application/json' },
        ...options,
      });

      if (!response.ok) {
        const problemDetails = await response.json().catch(() => null);
        error.value = problemDetails?.detail ?? `HTTP ${response.status}: ${response.statusText}`;
        return null;
      }

      if (response.status === 204) return null;
      return (await response.json()) as T;
    } catch (e) {
      error.value = e instanceof Error ? e.message : 'Unknown error';
      return null;
    } finally {
      loading.value = false;
    }
  }

  const orders = {
    getAll: (page = 1, pageSize = 25) =>
      fetchJson<any>(`/orders?page=${page}&pageSize=${pageSize}`),

    getById: (id: number) => fetchJson<any>(`/orders/${id}`),

    create: (data: any) =>
      fetchJson<any>('/orders', { method: 'POST', body: JSON.stringify(data) }),

    updateStatus: (id: number, data: { status: string; reason?: string }) =>
      fetchJson<void>(`/orders/${id}/status`, { method: 'PATCH', body: JSON.stringify(data) }),
  };

  const products = {
    getAll: (page = 1, pageSize = 25) =>
      fetchJson<any>(`/products?page=${page}&pageSize=${pageSize}`),

    getById: (id: number) => fetchJson<any>(`/products/${id}`),

    create: (data: any) =>
      fetchJson<any>('/products', { method: 'POST', body: JSON.stringify(data) }),

    search: (q?: string, category?: string) => {
      const params = new URLSearchParams();
      if (q) params.set('q', q);
      if (category) params.set('category', category);
      return fetchJson<any[]>(`/products/search?${params}`);
    },
  };

  return { loading, error, orders, products };
}
