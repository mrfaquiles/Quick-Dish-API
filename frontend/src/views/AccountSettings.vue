<script setup lang="ts">
import ProfileManager from '@/views/account-settings/ProfileManager.vue';
import AddressManager from '@/views/account-settings/AddressManager.vue';
import { useI18n } from 'vue-i18n';

const { t } = useI18n();
</script>

<template>
  <v-container>
    <h1 class="title text-h4 mt-4 mb-8">{{ t('accountSettings.title') }}</h1>

    <ProfileManager />

    <v-divider class="my-8"></v-divider>

    <AddressManager />
  </v-container>
</template>
