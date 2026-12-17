<script setup>
import { ref } from 'vue';
import { useRouter } from 'vue-router';
import { apiRequest, setAuth } from '../api';

const router = useRouter();
const login = ref('');
const password = ref('');
const error = ref('');
const loading = ref(false);

async function handleLogin() {
  error.value = '';
  loading.value = true;
  try {
    const data = await apiRequest('/user/auth', {
      method: 'POST',
      body: JSON.stringify({
        login: login.value,
        password: password.value,
      }),
    });
    setAuth(data.token, data.user);
    router.push('/');
  } catch (e) {
    error.value = e.message;
  } finally {
    loading.value = false;
  }
}
</script>

<template>
  <div class="login-page">
    <form class="login-card" @submit.prevent="handleLogin">
      <h2>Вход в систему</h2>
      <p class="subtitle">ООО «Матрикс Айти» — АСУ диспетчеризации</p>

      <p v-if="error" class="error">{{ error }}</p>

      <label>Логин</label>
      <input v-model="login" type="text" required />

      <label>Пароль</label>
      <input v-model="password" type="password" required />

      <button type="submit" :disabled="loading">
        {{ loading ? 'Вход...' : 'Войти' }}
      </button>
    </form>
  </div>
</template>

<style scoped>
.login-page {
  min-height: 80vh;
  display: grid;
  place-items: center;
}
.login-card {
  width: 340px;
  display: flex;
  flex-direction: column;
  gap: 10px;
  padding: 24px;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
}
.subtitle {
  margin: 0 0 8px;
  color: #64748b;
  font-size: 13px;
}
.error {
  color: #b91c1c;
  margin: 0;
  font-size: 14px;
}
input, button {
  padding: 8px 10px;
}
</style>