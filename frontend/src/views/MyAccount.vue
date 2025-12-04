<script setup lang="ts">
import { ref } from 'vue';
import UserOrders from '@/views/account/UserOrders.vue';
import UserReservations from '@/views/account/UserReservations.vue';
import { useI18n } from 'vue-i18n';

const tab = ref('orders');
const { t } = useI18n();
</script>

<template>
  <v-container>
    <h1 class="title text-h4 mt-4 mb-8">{{ t('myAccount.title') }}</h1>
    <v-tabs v-model="tab" color="primary" class="mb-6">
      <v-tab value="orders" class="text">{{ t('myAccount.ordersTab') }}</v-tab>
      <v-tab value="reservations" class="text">{{ t('myAccount.reservationsTab') }}</v-tab>
    </v-tabs>

    <v-window v-model="tab">
      <v-window-item value="orders">
        <UserOrders />
      </v-window-item>
      <v-window-item value="reservations">
        <UserReservations />
      </v-window-item>
    </v-window>
  </v-container>
</template>
