<script setup>
import { computed } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { clearAuth, getCurrentUser } from './api';

const route = useRoute();
const router = useRouter();

const user = computed(() => {
  void route.fullPath; 
  return getCurrentUser();
});

const roleLabel = computed(() => {
  const r = (user.value?.role || '').trim().toLowerCase();
  if (r === 'администратор' || r === 'admin') return 'Администратор';
  if (r === 'диспетчер' || r === 'dispatcher') return 'Диспетчер';
  return user.value?.role || 'Гость';
});

const isAdmin = computed(() => {
  const r = (user.value?.role || '').trim().toLowerCase();
  return r === 'администратор' || r === 'admin';
});

function logout() {
  clearAuth();
  router.push('/login');
}
</script>

<template>
  <div class="app">
    <header v-if="route.path !== '/login'" class="topbar">
      <div class="brand">
        <strong>ООО «Матрикс Айти»</strong>
        <span>Диспетчеризация оборудования</span>
      </div>

      <nav class="nav">
        <router-link to="/">Мониторинг</router-link>
        <router-link to="/accidents">Аварии</router-link>
        <router-link to="/events">Журнал событий</router-link>
        <router-link v-if="isAdmin" to="/admin">Администрирование</router-link>
      </nav>

      <div class="user-box" v-if="user">
        <span>{{ user.fullName }} ({{ user.role }})</span>
        <button @click="logout">Выйти</button>
      </div>
    </header>

    <main class="content">
      <router-view />
    </main>
  </div>
</template>

<style scoped>
.topbar {
  display: flex;
  justify-content: space-between;
  align-items: center;
  gap: 16px;
  padding: 12px 20px;
  background: #1e293b;
  color: #fff;
}
.brand span {
  display: block;
  font-size: 12px;
  color: #94a3b8;
}
.nav {
  display: flex;
  gap: 14px;
}
.nav a {
  color: #cbd5e1;
  text-decoration: none;
}
.nav a.router-link-active {
  color: #fff;
  font-weight: 600;
}
.user-box {
  display: flex;
  align-items: center;
  gap: 10px;
  font-size: 14px;
}
.content {
  padding: 20px;
  max-width: 1200px;
  margin: 0 auto;
}
</style>