<script setup>
import { onMounted, ref } from 'vue';
import { apiRequest } from '../api';

const accidents = ref([]);
const equipmentList = ref([]);

const filterStatus = ref('');
const filterSeverity = ref('');
const filterEquipmentId = ref('');

// Новая авария
const newEquipmentId = ref('');
const newSeverity = ref('Средняя');
const newDescription = ref('');

// Закрытие аварии с комментарием
const closingId = ref(null);
const closeComment = ref('');

const message = ref('');
const error = ref('');

const severities = ['Низкая', 'Средняя', 'Высокая', 'Критическая'];

async function loadData() {
  error.value = '';
  try {
    const params = new URLSearchParams();
    if (filterStatus.value) params.set('status', filterStatus.value);
    if (filterSeverity.value) params.set('severity', filterSeverity.value);
    if (filterEquipmentId.value) params.set('equipmentId', filterEquipmentId.value);

    const [accData, eqData] = await Promise.all([
      apiRequest(`/accident/list?${params.toString()}`),
      apiRequest('/equipment/list'),
    ]);

    accidents.value = accData;
    equipmentList.value = eqData;
    if (!newEquipmentId.value && eqData.length) {
      newEquipmentId.value = eqData[0].id;
    }
  } catch (e) {
    error.value = e.message;
  }
}

async function createAccident() {
  message.value = '';
  error.value = '';
  try {
    const res = await apiRequest('/accident/add', {
      method: 'POST',
      body: JSON.stringify({
        equipmentId: Number(newEquipmentId.value),
        severity: newSeverity.value,
        description: newDescription.value,
      }),
    });
    message.value = res.message || 'Авария зарегистрирована';
    newDescription.value = '';
    await loadData();
  } catch (e) {
    error.value = e.message;
  }
}

async function setInProgress(id) {
  message.value = '';
  error.value = '';
  try {
    const res = await apiRequest('/accident/status', {
      method: 'POST',
      body: JSON.stringify({ id, status: 'В работе' }),
    });
    message.value = res.message;
    await loadData();
  } catch (e) {
    error.value = e.message;
  }
}

function openCloseModal(id) {
  closingId.value = id;
  closeComment.value = '';
}

async function confirmResolve() {
  message.value = '';
  error.value = '';
  try {
    const res = await apiRequest('/accident/status', {
      method: 'POST',
      body: JSON.stringify({
        id: closingId.value,
        status: 'Устранена',
        comment: closeComment.value || null,
      }),
    });
    message.value = res.message;
    closingId.value = null;
    await loadData();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(loadData);
</script>

<template>
  <div>
    <h2>Регистрация и учёт аварий</h2>

    <p v-if="message" class="ok">{{ message }}</p>
    <p v-if="error" class="err">{{ error }}</p>

    <!-- Регистрация аварии -->
    <form class="box" @submit.prevent="createAccident">
      <h3>Зарегистрировать аварию</h3>
      <div class="row">
        <select v-model="newEquipmentId" required>
          <option v-for="eq in equipmentList" :key="eq.id" :value="eq.id">
            {{ eq.code }} — {{ eq.name }}
          </option>
        </select>

        <select v-model="newSeverity">
          <option v-for="sev in severities" :key="sev" :value="sev">{{ sev }}</option>
        </select>

        <input v-model="newDescription" placeholder="Описание аварии" required />
        <button type="submit">Зарегистрировать</button>
      </div>
    </form>

    <!-- Комментарий при устранении -->
    <div v-if="closingId" class="box">
      <h3>Устранение аварии #{{ closingId }}</h3>
      <div class="row">
        <input v-model="closeComment" placeholder="Комментарий об устранении (необязательно)" />
        <button @click="confirmResolve">Подтвердить устранение</button>
        <button @click="closingId = null">Отмена</button>
      </div>
    </div>

    <!-- Фильтры списка -->
    <div class="row">
      <select v-model="filterStatus" @change="loadData">
        <option value="">Все статусы</option>
        <option value="Открыта">Открыта</option>
        <option value="В работе">В работе</option>
        <option value="Устранена">Устранена</option>
      </select>

      <select v-model="filterSeverity" @change="loadData">
        <option value="">Любая критичность</option>
        <option v-for="sev in severities" :key="sev" :value="sev">{{ sev }}</option>
      </select>

      <select v-model="filterEquipmentId" @change="loadData">
        <option value="">Всё оборудование</option>
        <option v-for="eq in equipmentList" :key="eq.id" :value="eq.id">
          {{ eq.code }} — {{ eq.name }}
        </option>
      </select>
    </div>

    <!-- Таблица аварий -->
    <table class="table">
      <thead>
        <tr>
          <th>ID</th>
          <th>Оборудование</th>
          <th>Описание</th>
          <th>Критичность</th>
          <th>Статус</th>
          <th>Зарегистрировал</th>
          <th>Дата</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="acc in accidents" :key="acc.id">
          <td>{{ acc.id }}</td>
          <td>{{ acc.equipmentCode }} — {{ acc.equipment }}</td>
          <td>{{ acc.description }}</td>
          <td>{{ acc.severity }}</td>
          <td><strong>{{ acc.status }}</strong></td>
          <td>{{ acc.registeredBy }}</td>
          <td>{{ new Date(acc.registeredAt).toLocaleString('ru-RU') }}</td>
          <td>
            <button v-if="acc.status === 'Открыта'" @click="setInProgress(acc.id)">
              В работу
            </button>
            <button v-if="acc.status !== 'Устранена'" @click="openCloseModal(acc.id)">
              Устранена
            </button>
            <span v-else>Закрыта</span>
          </td>
        </tr>
      </tbody>
    </table>
  </div>
</template>

<style scoped>
.box {
  border: 1px solid #94a3b8;
  border-radius: 6px;
  padding: 14px;
  margin-bottom: 16px;
  background: #f8fafc;
}
.row {
  display: flex;
  flex-wrap: wrap;
  gap: 10px;
  margin-bottom: 14px;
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
.ok { color: #15803d; }
.err { color: #b91c1c; }
</style>