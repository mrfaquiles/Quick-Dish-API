<script setup lang="ts">
import { ref, reactive } from 'vue';
import api from '@/plugins/axios';
import { useErrorStore } from '@/stores/error';
import { useSnackbarStore } from '@/stores/snackbar';
import { useRouter } from 'vue-router';
import { useAuthStore } from '@/stores/auth';
import { useI18n } from 'vue-i18n';

interface Table {
  id: number;
  number: number;
  capacity: number;
}

interface ReservationForm {
  guests_count: number | null;
  reservation_date: string;
  start_time: string;
  end_time: string;
  table_id: number | null;
  notes: string;
}

const errorStore = useErrorStore();
const snackbarStore = useSnackbarStore();
const authStore = useAuthStore();
const router = useRouter();
const { t } = useI18n();

const form = reactive<ReservationForm>({
  guests_count: null,
  reservation_date: new Date().toISOString().split('T')[0],
  start_time: '19:00',
  end_time: '21:00',
  table_id: null,
  notes: ''
});

const availableTables = ref<Table[]>([]);
const loadingTables = ref(false);
const submitting = ref(false);

const time24hRegex = /^([01]\d|2[0-3]):([0-5]\d)$/;

function to24h(time: string): string | null {
  if (!time) return null;
  const trimmed = time.trim().toUpperCase();
  // Already 24h?
  if (time24hRegex.test(trimmed)) return trimmed;

  // Try parsing AM/PM (e.g., 10:00 PM, 12 PM)
  const match = trimmed.match(/^(\d{1,2})(?::(\d{2}))?\s*(AM|PM)$/);
  if (!match) return null;
  let hours = Number(match[1]);
  const minutes = Number(match[2] ?? '00');
  const period = match[3];
  if (hours === 12) hours = 0;
  if (period === 'PM') hours += 12;
  const hh = hours.toString().padStart(2, '0');
  const mm = minutes.toString().padStart(2, '0');
  return `${hh}:${mm}`;
}

function toMinutes(time: string): number {
  const [h, m] = time.split(':').map(Number);
  return h * 60 + m;
}

function validateTimeRange(): boolean {
  const start24 = to24h(form.start_time);
  const end24 = to24h(form.end_time);
  if (!start24 || !end24) {
    snackbarStore.error(t('snackbar.reservationInvalidTime'));
    return false;
  }
  // Normalize form values to 24h
  form.start_time = start24;
  form.end_time = end24;

  const start = toMinutes(start24);
  const end = toMinutes(end24);
  if (end <= start) {
    snackbarStore.error(t('snackbar.reservationEndBeforeStart'));
    return false;
  }
  return true;
}

async function checkAvailability() {
  if (!validateTimeRange()) return;
  loadingTables.value = true;
  form.table_id = null;
  availableTables.value = [];
  try {
    const params = {
      guests_count: form.guests_count,
      reservation_date: form.reservation_date,
      start_time: form.start_time,
      end_time: form.end_time
    };
    const response = await api.get('/available-tables', { params });
    availableTables.value = response.data.data;
    if (availableTables.value.length === 0) {
      snackbarStore.warning(t('snackbar.reservationNoTables'));
    }
  } catch (error) {
    errorStore.handle(error);
  } finally {
    loadingTables.value = false;
  }
}

async function submitReservation() {
  if (!validateTimeRange()) return;
  if (!form.table_id) {
    snackbarStore.error(t('snackbar.reservationSelectTable'));
    return;
  }
  submitting.value = true;
  try {
    const payload = { ...form, user_id: authStore.user?.id };
    const response = await api.post('/reservations', payload);
    snackbarStore.success(response.data.message || t('snackbar.reservationSuccess'));
    router.push('/my-account');
  } catch (error) {
    errorStore.handle(error);
  } finally {
    submitting.value = false;
  }
}
</script>

<template>
  <v-container>
    <v-row justify="center">
      <v-col cols="12" md="8" lg="6">
        <v-card>
          <v-card-title class="title text-h5 pa-4">{{ t('reservation.title') }}</v-card-title>
          <v-divider></v-divider>
          <v-card-text>
            <p class="text color-subtitle mb-6">{{ t('reservation.lead') }}</p>
            <v-row>
              <v-col cols="12" sm="6">
                <v-text-field v-model="form.guests_count" :label="t('reservation.guestsLabel')" type="number" min="1" prepend-inner-icon="mdi-account-group"></v-text-field>
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field v-model="form.reservation_date" :label="t('reservation.dateLabel')" type="date"></v-text-field>
              </v-col>
            </v-row>
            <v-row>
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model="form.start_time"
                  :label="t('reservation.startLabel')"
                  type="text"
                  inputmode="numeric"
                  placeholder="22:00"
                  :hint="t('reservation.startHint')"
                  persistent-hint
                ></v-text-field>
              </v-col>
              <v-col cols="12" sm="6">
                <v-text-field
                  v-model="form.end_time"
                  :label="t('reservation.endLabel')"
                  type="text"
                  inputmode="numeric"
                  placeholder="23:30"
                  :hint="t('reservation.endHint')"
                  persistent-hint
                ></v-text-field>
              </v-col>
            </v-row>
            <v-btn block @click="checkAvailability" :loading="loadingTables" class="my-4"> {{ t('reservation.checkAvailability') }} </v-btn>

            <div v-if="availableTables.length > 0">
              <v-divider class="my-4"></v-divider>
              <p class="subtitle mb-2">{{ t('reservation.availableTitle') }}</p>
              <v-select v-model="form.table_id" :items="availableTables" item-title="number" item-value="id" :label="t('reservation.selectTable')">
                <template v-slot:item="{ props, item }">
                  <v-list-item v-bind="props" :title="t('reservation.tableLabel', { number: item.raw.number })" :subtitle="t('reservation.tableSubtitle', { capacity: item.raw.capacity })"></v-list-item>
                </template>
              </v-select>
              <v-textarea v-model="form.notes" :label="t('reservation.notesLabel')" class="mt-4"></v-textarea>
            </div>
          </v-card-text>
          <v-card-actions class="pa-4">
            <v-spacer></v-spacer>
            <v-btn size="large" @click="submitReservation" :disabled="!form.table_id" :loading="submitting"> {{ t('reservation.confirm') }} </v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
