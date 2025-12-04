<script setup lang="ts">
import { ref } from 'vue';
import PaymentTypesManager from '@/views/admin/payment/PaymentTypesManager.vue';
import CouponsManager from '@/views/admin/payment/CouponsManager.vue';
import { useI18n } from 'vue-i18n';

const tab = ref('payment-types');
const { t } = useI18n();
</script>
<template>
  <v-container fluid>
    <h1 class="title text-h4 mb-2">{{ t('adminPayments.title') }}</h1>
    <p class="text text-body-1 color-subtitle mb-6">{{ t('adminPayments.subtitle') }}</p>

    <v-tabs v-model="tab" color="primary" grow>
      <v-tab value="payment-types" class="text">{{ t('adminPayments.tabPaymentTypes') }}</v-tab>
      <v-tab value="coupons" class="text">{{ t('adminPayments.tabCoupons') }}</v-tab>
    </v-tabs>

    <v-window v-model="tab" class="mt-5">
      <v-window-item value="payment-types">
        <PaymentTypesManager />
      </v-window-item>
      <v-window-item value="coupons">
        <CouponsManager />
      </v-window-item>
    </v-window>
  </v-container>
</template>
