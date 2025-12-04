<script setup lang="ts">
import { ref, onMounted, computed } from 'vue';
import api from '@/plugins/axios';
import { useErrorStore } from '@/stores/error';
import { useAuthStore } from '@/stores/auth';
import { useI18n } from 'vue-i18n';

interface Reservation {
  id: number;
  status: boolean;
  reservation_date: string;
  start_time: string;
  end_time: string;
  guests_count: number;
  table: { number: number } | null;
}

const errorStore = useErrorStore();
const authStore = useAuthStore();
const reservations = ref<Reservation[]>([]);
const loading = ref(true);
const { t, locale } = useI18n();

async function fetchMyReservations() {
  loading.value = true;
  try {
    if (!authStore.user) {
      reservations.value = [];
      return;
    }
    const response = await api.get(`/reservations/by-user/${authStore.user.id}`);
    reservations.value = response.data.data;
  } catch (error) {
    errorStore.handle(error);
  } finally {
    loading.value = false;
  }
}

const statusMap = computed(
  () =>
    ({
      true: { text: t('reservationStatus.confirmed'), color: 'success' },
      false: { text: t('reservationStatus.cancelled'), color: 'error' }
    }) as { [key: string]: { text: string; color: string } }
);

function formatDate(dateString: string) {
  const options: Intl.DateTimeFormatOptions = { day: '2-digit', month: '2-digit', year: 'numeric' };
  return new Date(dateString).toLocaleDateString(locale.value === 'pt' ? 'pt-BR' : 'en-US', { timeZone: 'UTC' });
}

onMounted(fetchMyReservations);
</script>

<template>
  <div v-if="loading" class="text-center pa-16">
    <v-progress-circular indeterminate color="primary" size="64"></v-progress-circular>
  </div>
  <v-expansion-panels v-else-if="reservations.length > 0" variant="accordion">
      <v-expansion-panel v-for="reservation in reservations" :key="reservation.id">
      <v-expansion-panel-title>
        <v-row no-gutters class="d-flex align-center">
          <v-col cols="4" class="text"> {{ t('reservation.tableLabel', { number: reservation.table?.number || 'N/A' }) }} </v-col>
          <v-col cols="4" class="d-flex justify-center">
            <v-chip :color="statusMap[String(reservation.status)]?.color" size="small" variant="tonal">
              {{ statusMap[String(reservation.status)]?.text }}
            </v-chip>
          </v-col>
          <v-col cols="4" class="text-right subtitle">
            {{ formatDate(reservation.reservation_date) }}
          </v-col>
        </v-row>
      </v-expansion-panel-title>
      <v-expansion-panel-text>
        <p class="text"><strong>{{ t('reservation.startLabel') }} - {{ t('reservation.endLabel') }}:</strong> {{ reservation.start_time }} → {{ reservation.end_time }}</p>
        <p class="text"><strong>{{ t('reservation.guestsLabel') }}:</strong> {{ reservation.guests_count }}</p>
      </v-expansion-panel-text>
    </v-expansion-panel>
  </v-expansion-panels>
  <div v-else class="text-center py-16">
    <v-icon icon="mdi-calendar-remove-outline" size="64" color="grey"></v-icon>
    <p class="text text-h6 color-subtitle mt-4">{{ t('reservation.empty') }}</p>
  </div>
</template>
