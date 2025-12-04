import { createApp } from 'vue';
import App from './App.vue';
import router from './router';
import { createPinia } from 'pinia';
import vuetify from './plugins/vuetify';
import { createI18n } from 'vue-i18n';
import { defaultLocale, locales, type Languages } from '@/locales/i18n';
import './styles/index.scss';

const savedLocale = (localStorage.getItem('qd_locale') as Languages | null) ?? defaultLocale;

const i18n = createI18n({
  legacy: false,
  locale: savedLocale,
  fallbackLocale: defaultLocale,
  messages: locales
});

const app = createApp(App);
app.use(createPinia());
app.use(router);
app.use(i18n);
app.use(vuetify);
app.mount('#app');
