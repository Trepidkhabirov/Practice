<script setup>
import { onMounted, ref } from 'vue';
import { apiRequest } from '../api';

const equipmentList = ref([]);
const users = ref([]);
const roles = ref([]);

// Форма оборудования (добавление / редактирование)
const eqForm = ref({ id: 0, code: '', name: '', location: '' });
const isEditingEq = ref(false);

// Создание пользователя
const newUser = ref({ login: '', password: '', fullName: '', roleId: '' });

const message = ref('');
const error = ref('');

async function loadAdminData() {
  error.value = '';
  try {
    const [eqData, userData, roleData] = await Promise.all([
      apiRequest('/equipment/list'),
      apiRequest('/user/list'),
      apiRequest('/role/list'),
    ]);
    equipmentList.value = eqData;
    users.value = userData;
    roles.value = roleData;
    if (!newUser.value.roleId && roleData.length) {
      newUser.value.roleId = roleData[0].id;
    }
  } catch (e) {
    error.value = e.message;
  }
}

function startEditEq(item) {
  isEditingEq.value = true;
  eqForm.value = {
    id: item.id,
    code: item.code,
    name: item.name,
    location: item.location,
  };
}

function cancelEditEq() {
  isEditingEq.value = false;
  eqForm.value = { id: 0, code: '', name: '', location: '' };
}

async function saveEquipment() {
  message.value = '';
  error.value = '';
  try {
    const endpoint = isEditingEq.value ? '/equipment/update' : '/equipment/add';
    const res = await apiRequest(endpoint, {
      method: 'POST',
      body: JSON.stringify(eqForm.value),
    });
    message.value = res.message;
    cancelEditEq();
    await loadAdminData();
  } catch (e) {
    error.value = e.message;
  }
}

async function deleteEquipment(id) {
  message.value = '';
  error.value = '';
  try {
    const res = await apiRequest(`/equipment/delete?id=${id}`, { method: 'POST' });
    message.value = res.message;
    await loadAdminData();
  } catch (e) {
    error.value = e.message;
  }
}

async function registerUser() {
  message.value = '';
  error.value = '';
  try {
    const res = await apiRequest('/user/register', {
      method: 'POST',
      body: JSON.stringify({
        ...newUser.value,
        roleId: Number(newUser.value.roleId),
      }),
    });
    message.value = typeof res === 'string' ? res : 'Пользователь создан';
    newUser.value.login = '';
    newUser.value.password = '';
    newUser.value.fullName = '';
    await loadAdminData();
  } catch (e) {
    error.value = e.message;
  }
}

async function updateUserRole(u) {
  message.value = '';
  error.value = '';
  try {
    const res = await apiRequest('/user/update', {
      method: 'POST',
      body: JSON.stringify({ id: u.id, roleId: Number(u.roleId) }),
    });
    message.value = res.message;
    await loadAdminData();
  } catch (e) {
    error.value = e.message;
  }
}

onMounted(loadAdminData);
</script>

<template>
  <div>
    <h2>Администрирование</h2>
    <p v-if="message" class="ok">{{ message }}</p>
    <p v-if="error" class="err">{{ error }}</p>

    <!-- Оборудование -->
    <div class="box">
      <h3>{{ isEditingEq ? 'Редактировать оборудование' : 'Добавить оборудование' }}</h3>
      <form class="row" @submit.prevent="saveEquipment">
        <input v-model="eqForm.code" placeholder="Код (до 30)" required />
        <input v-model="eqForm.name" placeholder="Название (до 150)" required />
        <input v-model="eqForm.location" placeholder="Место установки (до 150)" required />
        <button type="submit">{{ isEditingEq ? 'Сохранить' : 'Добавить' }}</button>
        <button v-if="isEditingEq" type="button" @click="cancelEditEq">Отмена</button>
      </form>

      <table class="table">
        <thead>
          <tr>
            <th>Код</th>
            <th>Название</th>
            <th>Место</th>
            <th>Состояние</th>
            <th>Действия</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="eq in equipmentList" :key="eq.id">
            <td>{{ eq.code }}</td>
            <td>{{ eq.name }}</td>
            <td>{{ eq.location }}</td>
            <td>{{ eq.state }}</td>
            <td>
              <button @click="startEditEq(eq)">Изменить</button>
              <button @click="deleteEquipment(eq.id)">Удалить</button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Пользователи -->
    <div class="box">
      <h3>Новый пользователь</h3>
      <form class="row" @submit.prevent="registerUser">
        <input v-model="newUser.login" placeholder="Логин" required />
        <input v-model="newUser.password" type="password" placeholder="Пароль (от 4 символов)" required />
        <input v-model="newUser.fullName" placeholder="ФИО" required />
        <select v-model="newUser.roleId">
          <option v-for="r in roles" :key="r.id" :value="r.id">{{ r.name }}</option>
        </select>
        <button type="submit">Создать</button>
      </form>

      <h3>Список пользователей</h3>
      <table class="table">
        <thead>
          <tr>
            <th>ID</th>
            <th>Логин</th>
            <th>ФИО</th>
            <th>Роль</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="u in users" :key="u.id">
            <td>{{ u.id }}</td>
            <td>{{ u.login }}</td>
            <td>{{ u.fullName }}</td>
            <td>
              <select v-model="u.roleId" @change="updateUserRole(u)">
                <option v-for="r in roles" :key="r.id" :value="r.id">{{ r.name }}</option>
              </select>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style scoped>
.box {
  border: 1px solid #94a3b8;
  border-radius: 6px;
  padding: 14px;
  margin-bottom: 18px;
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