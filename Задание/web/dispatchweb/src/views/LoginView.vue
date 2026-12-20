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
    setAuth(data.user);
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
      <div class="card-head">
        <h2>Вход в систему</h2>
        <p class="subtitle">ООО «Матрикс Айти» — АСУ диспетчеризации</p>
      </div>

      <p v-if="error" class="error" role="alert">{{ error }}</p>

      <div class="field">
        <label for="login-input">Логин</label>
        <input
          id="login-input"
          v-model="login"
          type="text"
          autocomplete="username"
          placeholder="Введите логин"
          required
        />
      </div>

      <div class="field">
        <label for="password-input">Пароль</label>
        <input
          id="password-input"
          v-model="password"
          type="password"
          autocomplete="current-password"
          placeholder="Введите пароль"
          required
        />
      </div>

      <button type="submit" class="submit-btn" :disabled="loading">
        {{ loading ? 'Вход...' : 'Войти' }}
      </button>
    </form>
  </div>
</template>

<style scoped>
.login-page {
  min-height: 82vh;
  display: grid;
  place-items: center;
  padding: 24px;
}

.login-card {
  width: 100%;
  max-width: 380px;
  display: flex;
  flex-direction: column;
  gap: 14px;
  padding: 28px;
  background: #ffffff;
  border: 1px solid #cbd5e1;
  border-radius: 12px;
  box-shadow: 0 12px 30px -14px rgba(15, 23, 42, 0.22);
}
.card-head h2 {
  margin: 0;
  font-size: 22px;
  font-weight: 700;
  color: #0f172a;
}

.subtitle {
  margin: 6px 0 0;
  color: #64748b;
  font-size: 13px;
  line-height: 1.4;
}

.field {
  display: flex;
  flex-direction: column;
  gap: 6px;
}

.field label {
  font-size: 13px;
  font-weight: 600;
  color: #334155;
}

.field input {
  padding: 10px 12px;
  font-size: 14px;
  color: #0f172a;
  background: #f8fafc;
  border: 1px solid #cbd5e1;
  border-radius: 8px;
  outline: none;
  transition: border-color 0.15s ease, box-shadow 0.15s ease, background-color 0.15s ease;
}

.field input:focus {
  background: #ffffff;
  border-color: #1e293b;
  box-shadow: 0 0 0 3px rgba(30, 41, 59, 0.14);
}

.error {
  margin: 0;
  padding: 10px 12px;
  font-size: 13px;
  color: #991b1b;
  background: #fef2f2;
  border: 1px solid #fecaca;
  border-radius: 8px;
}

.submit-btn {
  margin-top: 4px;
  padding: 11px 14px;
  font-size: 14px;
  font-weight: 600;
  color: #ffffff;
  background: #1e293b;
  border: none;
  border-radius: 8px;
  cursor: pointer;
  transition: background-color 0.15s ease, transform 0.08s ease;
}

.submit-btn:hover:not(:disabled) {
  background: #0f172a;
}

.submit-btn:active:not(:disabled) {
  transform: translateY(1px);
}

.submit-btn:disabled {
  opacity: 0.65;
  cursor: not-allowed;
}
</style>