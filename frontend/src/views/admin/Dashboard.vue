<script setup lang="ts">
import { PhPackage, PhLeaf, PhUsers, PhCreditCard, PhReceipt, PhCalendarCheck } from '@phosphor-icons/vue';
import { useI18n } from 'vue-i18n';

interface DashboardCard {
  icon: any;
  titleKey: string;
  descriptionKey: string;
  to: string;
  color: string;
}

const { t } = useI18n();

const cards: DashboardCard[] = [
  { icon: PhPackage, titleKey: 'adminDashboard.productsTitle', descriptionKey: 'adminDashboard.productsDescription', to: '/admin/products', color: 'primary' },
  { icon: PhLeaf, titleKey: 'adminDashboard.ingredientsTitle', descriptionKey: 'adminDashboard.ingredientsDescription', to: '/admin/ingredients', color: 'success' },
  { icon: PhUsers, titleKey: 'adminDashboard.usersTitle', descriptionKey: 'adminDashboard.usersDescription', to: '/admin/users', color: 'indigo-darken-2' },
  { icon: PhCreditCard, titleKey: 'adminDashboard.paymentsTitle', descriptionKey: 'adminDashboard.paymentsDescription', to: '/admin/payment', color: 'deep-purple-darken-1' },
  { icon: PhReceipt, titleKey: 'adminDashboard.ordersTitle', descriptionKey: 'adminDashboard.ordersDescription', to: '/admin/orders', color: 'blue-darken-2' },
  { icon: PhCalendarCheck, titleKey: 'adminDashboard.reservationsTitle', descriptionKey: 'adminDashboard.reservationsDescription', to: '/admin/reservations', color: 'brown-darken-2' }
];
</script>

<template>
  <v-container fluid>
    <h1 class="title text-h4 mb-2">{{ t('adminDashboard.title') }}</h1>
    <p class="text text-body-1 color-subtitle mb-8">{{ t('adminDashboard.subtitle') }}</p>

    <v-row>
      <v-col v-for="card in cards" :key="card.titleKey" cols="12" sm="6" lg="4">
        <v-card :to="card.to" hover class="d-flex flex-column fill-height pa-2" variant="outlined">
          <v-card-item class="flex-grow-0">
            <template #prepend>
              <v-avatar :color="card.color" size="48" class="mr-2">
                <component :is="card.icon" :size="26" color="white" weight="bold" />
              </v-avatar>
            </template>
            <v-card-title class="subtitle pa-0">{{ t(card.titleKey) }}</v-card-title>
          </v-card-item>
          <v-card-text class="text flex-grow-1 py-3">{{ t(card.descriptionKey) }}</v-card-text>
          <v-card-actions>
            <v-spacer></v-spacer>
            <v-btn :color="card.color" variant="text" append-icon="mdi-arrow-right">{{ t('adminDashboard.access') }}</v-btn>
          </v-card-actions>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>
