<script setup lang="ts">
import { useI18n } from 'vue-i18n';
import { ref } from 'vue';
import { useSnackbarStore } from '@/stores/snackbar';
import createRules from '@/utils/rules';
import { useAuthStore } from '@/stores/auth';

const { t } = useI18n();
const rules = createRules(t);
const snackbar = useSnackbarStore();
const auth = useAuthStore();

const email = ref<string>('');
const password = ref<string>('');
const showPassword = ref<boolean>(false);
const form = ref<boolean>(false);

const login = async (): Promise<void> => {
  if (!form.value || !email.value.trim() || !password.value.trim()) {
    snackbar.error(t('snackbar.pleaseFillOutAllRequiredFields'));
    return;
  }

  await auth.login({
    email: email.value,
    password: password.value
  });
};
</script>

<template>
  <div class="w-100 h-100 d-flex justify-center align-center main-window-container">
    <v-form v-model="form" style="width: 430px" class="d-flex flex-column justify-center align-start">
      <h3 class="title font-32 bold">{{ t('login.login') }}</h3>
      <h4 class="subtitle font-20 semibold">{{ t('login.welcomeBack') }}</h4>

      <v-text-field v-model="email" :label="t('fields.email')" :rules="[rules.required, rules.email]" required class="w-100" />

      <v-text-field v-model="password" :label="t('fields.password')" :rules="[rules.required]" required :type="showPassword ? 'text' : 'password'" :append-icon="showPassword ? 'mdi-eye' : 'mdi-eye-off'" @click:append="showPassword = !showPassword" class="w-100" />

      <v-btn :disabled="!form" @click="login" class="w-100 btn-xl">
        {{ t('login.login') }}
      </v-btn>
    </v-form>
  </div>
</template>

<style lang="scss"></style>
