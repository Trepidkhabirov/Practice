<script setup>
import { computed, onMounted, ref } from 'vue';
import { apiRequest, getCurrentUser } from '../api';

const isAdmin = computed(() => getCurrentUser()?.role === 'Администратор');

const logs = ref([]);
const equipmentList = ref([]);
const users = ref([]);

const dateFrom = ref('');
const dateTo = ref('');
const equipmentId = ref('');
const eventType = ref('');
const userId = ref('');
const limit = ref(100);

const error = ref('');

async function loadLogs() {
  error.value = '';
  try {
    const params = new URLSearchParams();
    if (dateFrom.value) params.set('dateFrom', dateFrom.value);
    if (dateTo.value) params.set('dateTo', dateTo.value);
    if (equipmentId.value) params.set('equipmentId', equipmentId.value);
    if (eventType.value) params.set('eventType', eventType.value);
    if (userId.value) params.set('userId', userId.value);
    if (limit.value) params.set('limit', String(limit.value));

    logs.value = await apiRequest(`/event/list?${params.toString()}`);
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(async () => {
  equipmentList.value = await apiRequest('/equipment/list');
  if (isAdmin.value) {
    users.value = await apiRequest('/user/list');
  }
  await loadLogs();
});
</script>

<template>
  <div>
    <h2>Журнал событий</h2>
    <p v-if="error" class="err">{{ error }}</p>

    <div class="filters">
      <label>С: <input type="date" v-model="dateFrom" /></label>
      <label>По: <input type="date" v-model="dateTo" /></label>

      <select v-model="equipmentId">
        <option value="">Всё оборудование</option>
        <option v-for="eq in equipmentList" :key="eq.id" :value="eq.id">
          {{ eq.code }} — {{ eq.name }}
        </option>
      </select>

      <select v-model="eventType">
        <option value="">Все типы событий</option>
        <option value="Смена состояния">Смена состояния</option>
        <option value="Авария зарегистрирована">Авария зарегистрирована</option>
        <option value="Авария закрыта">Авария закрыта</option>
      </select>

      <select v-if="isAdmin" v-model="userId">
        <option value="">Все пользователи</option>
        <option v-for="u in users" :key="u.id" :value="u.id">{{ u.fullName }}</option>
      </select>

      <input type="number" v-model.number="limit" min="1" max="500" style="width: 80px" />
      <button @click="loadLogs">Применить</button>
    </div>

    <table class="table">
      <thead>
        <tr>
          <th>Время</th>
          <th>Оборудование</th>
          <th>Событие</th>
          <th>Состояния</th>
          <th>Описание</th>
          <th>Пользователь</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="l in logs" :key="l.id">
          <td>{{ new Date(l.createdAt).toLocaleString('ru-RU') }}</td>
          <td>{{ l.equipmentCode }} — {{ l.equipment }}</td>
          <td>{{ l.eventType }}</td>
          <td>{{ l.oldState || '—' }} → {{ l.newState || '—' }}</td>
          <td>{{ l.description || '—' }}</td>
          <td>{{ l.user }}</td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.filters {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-bottom: 16px;
  align-items: center;
}
.table {
  width: 100%;
  border-collapse: collapse;
}
.table th, .table td {
  border: 1px solid #cbd5e1;
  padding: 8px 10px;
  text-align: left;
}
.err { color: #b91c1c; }
</style>