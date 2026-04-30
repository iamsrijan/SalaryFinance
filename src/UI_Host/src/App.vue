<template>
  <div id="app">
    <!-- Host-native Vue 2 navigation -->
    <nav class="host-nav">
      <div class="nav-inner">
        <span class="nav-brand">UI_Host (Vue 2)</span>
        <div class="nav-links">
          <router-link to="/">Home</router-link>
          <router-link to="/hybrid">Hybrid Page</router-link>
          <router-link to="/remote">Remote Page</router-link>
        </div>
      </div>
    </nav>

    <main class="host-main">
      <router-view />
    </main>
  </div>
</template>

<script>
export default {
  name: 'App',
};
</script>

<style>
/* Host-native styling — completely isolated from Web Component Shadow DOM */
* {
  margin: 0;
  padding: 0;
  box-sizing: border-box;
}

body {
  font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, sans-serif;
  background-color: #f8fafc;
  color: #1e293b;
}

.host-nav {
  background: #1e293b;
  color: white;
  padding: 0 1rem;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.nav-inner {
  max-width: 1200px;
  margin: 0 auto;
  display: flex;
  align-items: center;
  justify-content: space-between;
  height: 56px;
}

.nav-brand {
  font-weight: 700;
  font-size: 1.1rem;
}

.nav-links {
  display: flex;
  gap: 1.5rem;
}

.nav-links a {
  color: #94a3b8;
  text-decoration: none;
  font-size: 0.9rem;
  transition: color 0.15s;
}

.nav-links a:hover,
.nav-links a.router-link-active {
  color: white;
}

.host-main {
  max-width: 1200px;
  margin: 0 auto;
  padding: 2rem 1rem;
}
</style>
