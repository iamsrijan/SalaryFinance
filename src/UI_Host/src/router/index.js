import Vue from 'vue';
import VueRouter from 'vue-router';
import HomeView from '../views/HomeView.vue';
import HybridView from '../views/HybridView.vue';
import RemoteView from '../views/RemoteView.vue';

Vue.use(VueRouter);

const routes = [
  {
    path: '/',
    name: 'Home',
    component: HomeView,
  },
  {
    // Page 1 (Hybrid): Mix of native Vue 2 components + UI_X Web Components
    path: '/hybrid',
    name: 'Hybrid',
    component: HybridView,
  },
  {
    // Page 2 (Remote): Entire page content sourced from UI_X Web Components
    path: '/remote',
    name: 'Remote',
    component: RemoteView,
  },
];

const router = new VueRouter({
  mode: 'history',
  base: process.env.BASE_URL,
  routes,
});

export default router;
