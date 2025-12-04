<script setup lang="ts">
import { ref } from 'vue';
import ReservationsManager from '@/views/admin/reservation/ReservationsManager.vue';
import TablesManager from '@/views/admin/reservation/TablesManager.vue';
import { useI18n } from 'vue-i18n';

const tab = ref('reservations');
const { t } = useI18n();
</script>

<template>
  <v-container fluid>
    <h1 class="title text-h4 mb-2">{{ t('adminReservations.title') }}</h1>
    <p class="text text-body-1 color-subtitle mb-6">{{ t('adminReservations.subtitle') }}</p>

    <v-tabs v-model="tab" color="primary" grow>
      <v-tab value="reservations" class="text">{{ t('adminReservations.tabReservations') }}</v-tab>
      <v-tab value="tables" class="text">{{ t('adminReservations.tabTables') }}</v-tab>
    </v-tabs>

    <v-window v-model="tab" class="mt-5">
      <v-window-item value="reservations">
        <ReservationsManager />
      </v-window-item>
      <v-window-item value="tables">
        <TablesManager />
      </v-window-item>
    </v-window>
  </v-container>
</template>
