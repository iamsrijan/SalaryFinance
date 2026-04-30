const { defineConfig } = require('@vue/cli-service');

module.exports = defineConfig({
  transpileDependencies: true,

  // Tell Vue 2 to ignore custom elements with the 'uix-' prefix
  // so they are treated as Web Components, not Vue components.
  chainWebpack: (config) => {
    config.module
      .rule('vue')
      .use('vue-loader')
      .tap((options) => ({
        ...options,
        compilerOptions: {
          // Treat any tag starting with 'uix-' as a custom element
          isCustomElement: (tag) => tag.startsWith('uix-'),
        },
      }));
  },

  devServer: {
    port: 8080,
    proxy: {
      '/api': {
        target: 'https://localhost:7100',
        changeOrigin: true,
        secure: false,
      },
    },
  },
});
