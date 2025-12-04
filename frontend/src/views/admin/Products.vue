<script setup lang="ts">
import { ref } from 'vue';
import ProductsManager from '@/views/admin/catalog/ProductsManager.vue';
import CategoriesManager from '@/views/admin/catalog/CategoriesManager.vue';
import { useI18n } from 'vue-i18n';

const tab = ref('products');
const { t } = useI18n();
</script>
<template>
  <v-container fluid>
    <h1 class="title text-h4 mb-2">{{ t('adminProducts.title') }}</h1>
    <p class="text text-body-1 color-subtitle mb-6">{{ t('adminProducts.subtitle') }}</p>

    <v-tabs v-model="tab" color="primary" grow>
      <v-tab value="products" class="text">{{ t('adminProducts.tabProducts') }}</v-tab>
      <v-tab value="categories" class="text">{{ t('adminProducts.tabCategories') }}</v-tab>
    </v-tabs>

    <v-window v-model="tab" class="mt-5">
      <v-window-item value="products">
        <ProductsManager />
      </v-window-item>
      <v-window-item value="categories">
        <CategoriesManager />
      </v-window-item>
    </v-window>
  </v-container>
</template>
