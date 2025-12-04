import { defineStore } from 'pinia';
import { ref, computed } from 'vue';
import { useI18n } from 'vue-i18n';
import { useSnackbarStore } from './snackbar';
import { useErrorStore } from './error';
import api from '@/plugins/axios';
import router from '@/router';

export interface AuthData {
  id: number;
  name: string;
  email: string;
  phone: string;
  status: number;
  avatar: string | null;
  deleted_at: string | null;
  updated_at: string;
  created_at: string;
  is_employee?: boolean;
}

export interface LoginData {
  email: string;
  password: string;
}

export interface RegisterData {
  name: string;
  email: string;
  phone: string;
  password: string;
  profile_id?: number;
}

export const useAuthStore = defineStore('auth', () => {
  const { t } = useI18n();
  const snackbar = useSnackbarStore();
  const errorStore = useErrorStore();

  const user = ref<AuthData | null>(null);
  const isLoading = ref(true);

  const isAuthenticated = computed(() => !!user.value);

  const resetState = (): void => {
    user.value = null;
    localStorage.removeItem('qd_user');
  };

  const setUser = (userData: AuthData): void => {
    user.value = { ...user.value, ...userData };
    localStorage.setItem('qd_user', JSON.stringify(userData));
  };

  const getUserSession = async (): Promise<void> => {
    if (user.value) return;
    const cached = localStorage.getItem('qd_user');
    if (cached) user.value = JSON.parse(cached);
  };

  const initializeAuth = async (): Promise<void> => {
    isLoading.value = true;
    try {
      await getUserSession();
    } catch (error) {
      //
    } finally {
      isLoading.value = false;
    }
  };

  const register = async (data: RegisterData): Promise<void> => {
    try {
      const response = await api.post('/auth/register', data);
      setUser(response.data.data.user || response.data.data);
      snackbar.success(response.data.message || t('snackbar.registrationSuccessful'));
      router.push('/');
    } catch (error) {
      errorStore.handle(error);
    }
  };

  const login = async (credentials: LoginData): Promise<void> => {
    try {
      const response = await api.post('/auth/login', credentials);
      setUser(response.data.data.user || response.data.data);
      snackbar.success(response.data.message || t('snackbar.loginSuccessful'));
      router.push('/');
    } catch (error) {
      errorStore.handle(error);
    }
  };

  const logout = async (): Promise<void> => {
    try {
      await api.post('/auth/logout');
    } catch {
      // ignore
    } finally {
      resetState();
      router.push('/');
      snackbar.success(t('snackbar.logoutSuccessful'));
    }
  };

  const refreshUser = async (): Promise<void> => {
    if (!user.value?.id) return;
    try {
      const response = await api.get(`/auth/me/${user.value.id}`);
      setUser(response.data.data?.user || response.data.data);
    } catch (error) {
      // swallow, keep existing session if refresh fails
    }
  };

  return {
    user,
    isLoading,
    isAuthenticated,
    resetState,
    initializeAuth,
    register,
    login,
    logout,
    getUserSession,
    setUser,
    refreshUser
  };
});
