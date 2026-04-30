import Vue from 'vue';
import App from './App.vue';
import router from './router';

Vue.config.productionTip = false;

// Tell Vue 2 to ignore custom elements with the 'uix-' prefix.
// This prevents Vue 2 from trying to resolve them as Vue components.
Vue.config.ignoredElements = [/^uix-/];

new Vue({
  router,
  render: (h) => h(App),
}).$mount('#app');
