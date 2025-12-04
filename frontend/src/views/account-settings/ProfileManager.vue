<script setup lang="ts">
import { ref } from 'vue';
import { useAuthStore } from '@/stores/auth';
import { useSnackbarStore } from '@/stores/snackbar';
import { useErrorStore } from '@/stores/error';
import api from '@/plugins/axios';
import { useI18n } from 'vue-i18n';

const authStore = useAuthStore();
const snackbarStore = useSnackbarStore();
const errorStore = useErrorStore();
const { t } = useI18n();

const profileForm = ref({
  name: authStore.user?.name || '',
  email: authStore.user?.email || '',
  avatar_base64: ''
});

const passwordForm = ref({
  current_password: '',
  new_password: '',
  new_password_confirmation: ''
});

async function updateProfile() {
  try {
    const response = await api.put(`/users/${authStore.user?.id}`, profileForm.value);
    await authStore.refreshUser();
    snackbarStore.success(response.data.message || t('snackbar.profileUpdated'));
  } catch (error) {
    errorStore.handle(error);
  }
}

async function changePassword() {
  try {
    const payload = {
      ...passwordForm.value,
      user_id: authStore.user?.id
    };
    const response = await api.post('/auth/change-password', payload);
    snackbarStore.success(response.data.message || t('snackbar.passwordChanged'));
    passwordForm.value = { current_password: '', new_password: '', new_password_confirmation: '' };
  } catch (error) {
    errorStore.handle(error);
  }
}

function fileToBase64(file: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => resolve(reader.result as string);
    reader.onerror = reject;
    reader.readAsDataURL(file);
  });
}

async function handleAvatarChange(files: File[] | File | undefined) {
  if (!files) return;
  const file = Array.isArray(files) ? files[0] : files;
  if (!file) return;
  profileForm.value.avatar_base64 = await fileToBase64(file);
}
</script>

<template>
  <v-row>
    <v-col cols="12" md="6">
      <v-card variant="outlined">
        <v-card-title class="subtitle">{{ t('profile.profileInfo') }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="profileForm.name" :label="t('profile.fullName')"></v-text-field>
          <v-text-field v-model="profileForm.email" :label="t('profile.email')"></v-text-field>
          <v-file-input :label="t('profile.avatar')" accept="image/*" @update:modelValue="handleAvatarChange"></v-file-input>
        </v-card-text>
        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn @click="updateProfile">{{ t('profile.saveChanges') }}</v-btn>
        </v-card-actions>
      </v-card>
    </v-col>
    <v-col cols="12" md="6">
      <v-card variant="outlined">
        <v-card-title class="subtitle">{{ t('profile.changePassword') }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="passwordForm.current_password" :label="t('profile.currentPassword')" type="password"></v-text-field>
          <v-text-field v-model="passwordForm.new_password" :label="t('profile.newPassword')" type="password"></v-text-field>
          <v-text-field v-model="passwordForm.new_password_confirmation" :label="t('profile.confirmNewPassword')" type="password"></v-text-field>
        </v-card-text>
        <v-card-actions class="pa-4">
          <v-spacer></v-spacer>
          <v-btn @click="changePassword">{{ t('profile.changePassword') }}</v-btn>
        </v-card-actions>
      </v-card>
    </v-col>
  </v-row>
</template>
