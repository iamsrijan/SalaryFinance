// https://nuxt.com/docs/api/configuration/nuxt-config
export default defineNuxtConfig({
  devtools: { enabled: true },

  modules: ['@nuxtjs/tailwindcss'],

  // Enable Vue custom elements mode for Web Components output
  vue: {
    compilerOptions: {
      // Treat tags with 'uix-' prefix as custom elements (Web Components)
      isCustomElement: (tag: string) => tag.startsWith('uix-'),
    },
  },

  // API proxy for development (points to the .NET API)
  nitro: {
    devProxy: {
      '/api': {
        target: 'https://localhost:7100/api',
        changeOrigin: true,
        secure: false,
      },
    },
  },

  // TypeScript config
  typescript: {
    strict: true,
  },

  compatibilityDate: '2024-01-01',
});
