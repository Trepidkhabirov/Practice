import { createRouter, createWebHistory } from 'vue-router';
import { getCurrentUser } from './api';
import LoginView from './views/LoginView.vue';
import DashboardView from './views/DashboardView.vue';
import AccidentsView from './views/AccidentsView.vue';
import EventLogView from './views/EventLogView.vue';
import AdminView from './views/AdminView.vue';

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/login', component: LoginView, meta: { guest: true } },
    { path: '/', component: DashboardView },
    { path: '/accidents', component: AccidentsView },
    { path: '/events', component: EventLogView },
    { path: '/admin', component: AdminView, meta: { adminOnly: true } },
  ],
});

router.beforeEach((to) => {
  const user = getCurrentUser();

  if (!to.meta.guest && !user) {
    return '/login';
  }
  if (to.path === '/login' && user) {
    return '/';
  }
  if (to.meta.adminOnly && user?.role !== 'Администратор') {
    return '/';
  }
});

export default router;