import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';
import { resolve } from 'path';

/**
 * Vite config specifically for building the Web Components bundle.
 * Run with: npm run build:wc
 *
 * Outputs:
 * - dist/uix-components.js  (ES module)
 * - dist/uix-components.umd.js  (UMD for script tag usage)
 *
 * The bundle includes Vue runtime and Tailwind styles inside Shadow DOM,
 * ensuring zero CSS/JS leak when consumed by UI_Host (Vue 2).
 */
export default defineConfig({
  plugins: [
    vue({
      customElement: true, // Enable custom element mode globally for this build
    }),
  ],
  build: {
    lib: {
      entry: resolve(__dirname, 'web-components/entry.ts'),
      name: 'UIXComponents',
      fileName: 'uix-components',
      formats: ['es', 'umd'],
    },
    outDir: 'dist',
    rollupOptions: {
      // Do NOT externalize Vue — bundle it so the host doesn't need Vue 3
      external: [],
    },
    cssCodeSplit: false, // Bundle all CSS into the JS (for Shadow DOM)
  },
  resolve: {
    alias: {
      '~': resolve(__dirname, '.'),
      '@': resolve(__dirname, '.'),
    },
  },
});
