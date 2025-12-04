<script setup lang="ts">
import { ref } from 'vue';
import IngredientsManager from '@/views/admin/inventory/IngredientsManager.vue';
import SuppliersManager from '@/views/admin/inventory/SuppliersManager.vue';
import UnitMeasuresManager from '@/views/admin/inventory/UnitMeasuresManager.vue';
import { useI18n } from 'vue-i18n';

const tab = ref('ingredients');
const { t } = useI18n();
</script>

<template>
  <v-container fluid>
    <h1 class="title text-h4 mb-2">{{ t('adminIngredients.title') }}</h1>
    <p class="text text-body-1 color-subtitle mb-6">{{ t('adminIngredients.subtitle') }}</p>

    <v-tabs v-model="tab" color="primary" grow>
      <v-tab value="ingredients" class="text">{{ t('adminIngredients.tabIngredients') }}</v-tab>
      <v-tab value="suppliers" class="text">{{ t('adminIngredients.tabSuppliers') }}</v-tab>
      <v-tab value="unit-measures" class="text">{{ t('adminIngredients.tabUnits') }}</v-tab>
    </v-tabs>

    <v-window v-model="tab" class="mt-5">
      <v-window-item value="ingredients">
        <IngredientsManager />
      </v-window-item>

      <v-window-item value="suppliers">
        <SuppliersManager />
      </v-window-item>

      <v-window-item value="unit-measures">
        <UnitMeasuresManager />
      </v-window-item>
    </v-window>
  </v-container>
</template>
