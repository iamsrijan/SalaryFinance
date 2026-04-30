<template>
  <div class="home">
    <h1>Welcome to UI_Host</h1>
    <p class="subtitle">
      This is a <strong>Vue 2</strong> application that consumes
      <strong>Vue 3 Web Components</strong> from the UI_X library.
    </p>

    <div class="cards">
      <div class="info-card">
        <h3>Hybrid Page</h3>
        <p>
          Mixes native Vue 2 components with UI_X Web Components on the same page.
          Demonstrates seamless visual blending and bi-directional data flow.
        </p>
        <router-link to="/hybrid" class="card-link">View Hybrid Page &rarr;</router-link>
      </div>

      <div class="info-card">
        <h3>Remote Page</h3>
        <p>
          The entire page is rendered using UI_X Web Components.
          Demonstrates full page composition from a remote Vue 3 library.
        </p>
        <router-link to="/remote" class="card-link">View Remote Page &rarr;</router-link>
      </div>
    </div>

    <div class="tech-details">
      <h2>Integration Method: Web Components</h2>
      <ul>
        <li><strong>Zero CSS leak:</strong> Shadow DOM encapsulates all Tailwind styles inside each component.</li>
        <li><strong>Zero JS leak:</strong> Vue 3 runtime is bundled inside the Web Components bundle — no global conflicts.</li>
        <li><strong>Bi-directional data:</strong> Props flow in via attributes; CustomEvents flow out to the host.</li>
        <li><strong>Routing:</strong> Vue Router in the host manages page navigation; Web Components render content within each route.</li>
      </ul>
    </div>
  </div>
</template>

<script>
export default {
  name: 'HomeView',
};
</script>

<style scoped>
.home h1 {
  font-size: 1.8rem;
  margin-bottom: 0.5rem;
}

.subtitle {
  color: #64748b;
  margin-bottom: 2rem;
}

.cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 1.5rem;
  margin-bottom: 2rem;
}

.info-card {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 1.5rem;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.06);
}

.info-card h3 {
  font-size: 1.1rem;
  margin-bottom: 0.5rem;
}

.info-card p {
  color: #64748b;
  font-size: 0.9rem;
  margin-bottom: 1rem;
  line-height: 1.5;
}

.card-link {
  color: #2563eb;
  text-decoration: none;
  font-weight: 600;
  font-size: 0.9rem;
}

.card-link:hover {
  text-decoration: underline;
}

.tech-details {
  background: white;
  border: 1px solid #e2e8f0;
  border-radius: 8px;
  padding: 1.5rem;
}

.tech-details h2 {
  font-size: 1.2rem;
  margin-bottom: 1rem;
}

.tech-details ul {
  list-style: none;
  padding: 0;
}

.tech-details li {
  padding: 0.5rem 0;
  border-bottom: 1px solid #f1f5f9;
  font-size: 0.9rem;
  color: #475569;
  line-height: 1.5;
}

.tech-details li:last-child {
  border-bottom: none;
}
</style>
