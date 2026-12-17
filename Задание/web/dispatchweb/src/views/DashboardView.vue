<script setup>
import { onMounted, ref } from 'vue';
import { apiRequest } from '../api';

const stats = ref(null);
const states = ref([]);
const equipmentList = ref([]);

const stateFilter = ref('');
const locationFilter = ref('');
const searchFilter = ref('');

// Форма смены состояния для выбранной единицы
const selectedId = ref('');
const nextStateId = ref('');
const stateComment = ref('');

const message = ref('');
const error = ref('');

async function loadAll() {
  error.value = '';
  try {
    const params = new URLSearchParams();
    if (stateFilter.value) params.set('stateId', stateFilter.value);
    if (locationFilter.value.trim()) params.set('location', locationFilter.value.trim());
    if (searchFilter.value.trim()) params.set('search', searchFilter.value.trim());

    const [statsData, statesData, eqData] = await Promise.all([
      apiRequest('/stats/get'),
      apiRequest('/states/list'),
      apiRequest(`/equipment/list?${params.toString()}`),
    ]);

    stats.value = statsData;
    states.value = statesData;
    equipmentList.value = eqData;
  } catch (e) {
    error.value = e.message;
  }
}

// Состояния, доступные для ручной смены (без "Авария")
function manualStates() {
  return states.value.filter((s) => s.name !== 'Авария');
}

function openChangeForm(item) {
  message.value = '';
  error.value = '';
  selectedId.value = item.id;
  const available = manualStates().find((s) => s.id !== item.stateId);
  nextStateId.value = available ? available.id : '';
  stateComment.value = '';
}

async function submitStateChange() {
  message.value = '';
  error.value = '';
  try {
    const res = await apiRequest('/equipment/changestate', {
      method: 'POST',
      body: JSON.stringify({
        id: Number(selectedId.value),
        stateId: Number(nextStateId.value),
        description: stateComment.value || null,
      }),
    });
    message.value = res.message || 'Состояние обновлено';
    selectedId.value = '';
    await loadAll();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(loadAll);
</script>

<template>
  <div>
    <h2>Мониторинг состояния оборудования</h2>

    <p v-if="message" class="ok">{{ message }}</p>
    <p v-if="error" class="err">{{ error }}</p>

    <!-- Карточки статистики -->
    <div v-if="stats" class="stats-grid">
      <div class="stat-card">
        <span>Всего единиц</span>
        <strong>{{ stats.totalEquipment }}</strong>
      </div>
      <div class="stat-card">
        <span>Открытых аварий</span>
        <strong>{{ stats.openAccidentsTotal }}</strong>
      </div>
      <div class="stat-card" v-for="s in stats.byState" :key="s.stateId">
        <span>{{ s.state }}</span>
        <strong>{{ s.count }}</strong>
      </div>
    </div>

    <!-- Фильтры -->
    <div class="filters">
      <input v-model="searchFilter" placeholder="Поиск по коду или названию" @keyup.enter="loadAll" />
      <input v-model="locationFilter" placeholder="Место установки" @keyup.enter="loadAll" />
      <select v-model="stateFilter" @change="loadAll">
        <option value="">Все состояния</option>
        <option v-for="s in states" :key="s.id" :value="s.id">{{ s.name }}</option>
      </select>
      <button @click="loadAll">Обновить</button>
    </div>

    <!-- Форма управления состоянием -->
    <div v-if="selectedId" class="box">
      <h3>Управление состоянием (ID: {{ selectedId }})</h3>
      <div class="row">
        <select v-model="nextStateId">
          <option v-for="s in manualStates()" :key="s.id" :value="s.id">
            {{ s.name }}
          </option>
        </select>
        <input v-model="stateComment" placeholder="Комментарий / причина (необязательно)" />
        <button @click="submitStateChange">Сохранить</button>
        <button @click="selectedId = ''">Отмена</button>
      </div>
    </div>

    <!-- Таблица оборудования -->
    <table class="table">
      <thead>
        <tr>
          <th>Код</th>
          <th>Наименование</th>
          <th>Место</th>
          <th>Состояние</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in equipmentList" :key="item.id">
          <td>{{ item.code }}</td>
          <td>{{ item.name }}</td>
          <td>{{ item.location }}</td>
          <td><strong>{{ item.state }}</strong></td>
          <td>
            <button @click="openChangeForm(item)">Сменить состояние</button>
          </td>
        </tr>
      </tbody>
    </table>

    <!-- Последние 5 событий -->
    <div v-if="stats?.lastEvents?.length" class="box">
      <h3>Последние события</h3>
      <ul>
        <li v-for="ev in stats.lastEvents" :key="ev.id">
          {{ new Date(ev.createdAt).toLocaleString('ru-RU') }} —
          <strong>{{ ev.equipment }}</strong>: {{ ev.eventType }} ({{ ev.user }})
        </li>
      </ul>
    </div>
  </div>
</template>

<style scoped>
.stats-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 12px;
  margin-bottom: 16px;
}
.stat-card {
  border: 1px solid #cbd5e1;
  border-radius: 6px;
  padding: 12px;
  display: flex;
  flex-direction: column;
  gap: 4px;
}
.stat-card strong { font-size: 22px; }
.filters, .row {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-bottom: 16px;
}
.box {
  border: 1px solid #94a3b8;
  border-radius: 6px;
  padding: 14px;
  margin-bottom: 16px;
  background: #f8fafc;
}
.table {
  width: 100%;
  border-collapse: collapse;
  margin-bottom: 20px;
}
.table th, .table td {
  border: 1px solid #cbd5e1;
  padding: 8px 10px;
  text-align: left;
}
.ok { color: #15803d; }
.err { color: #b91c1c; }
</style>