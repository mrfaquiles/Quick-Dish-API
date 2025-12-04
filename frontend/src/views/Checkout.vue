<script setup lang="ts">
import { ref, onMounted } from 'vue';
import { useCartStore } from '@/stores/cart';
import { useRouter } from 'vue-router';
import api from '@/plugins/axios';
import { useErrorStore } from '@/stores/error';
import { useAuthStore } from '@/stores/auth';
import { useI18n } from 'vue-i18n';

interface Table {
  id: number;
  number: number;
  capacity: number;
}
interface Address {
  id: number;
  street: string;
  number: string;
  city: string;
}

const cartStore = useCartStore();
const errorStore = useErrorStore();
const authStore = useAuthStore();
const router = useRouter();
const { t } = useI18n();

const orderType = ref('takeout');
const tables = ref<Table[]>([]);
const addresses = ref<Address[]>([]);

const selectedTableId = ref<number | null>(null);
const selectedAddressId = ref<number | null>(null);
const couponCode = ref('');
const notes = ref('');

if (cartStore.isEmpty) {
  router.push('/menu');
}

async function fetchTables() {
  try {
    const response = await api.get('/tables');
    tables.value = response.data.data;
  } catch (error) {
    errorStore.handle(error);
  }
}

async function fetchAddresses() {
  try {
    if (!authStore.user) {
      addresses.value = [];
      return;
    }
    const response = await api.get('/addresses', { params: { user_id: authStore.user.id } });
    addresses.value = response.data.data;
  } catch (error) {
    errorStore.handle(error);
  }
}

function finalizeOrder() {
  if (orderType.value === 'dine-in' && !selectedTableId.value) {
    errorStore.handle({ response: { data: { message: t('checkout.needTable') } } });
    return;
  }
  if (orderType.value === 'delivery' && !selectedAddressId.value) {
    errorStore.handle({ response: { data: { message: t('checkout.needAddress') } } });
    return;
  }

  cartStore.submitOrder({
    order_type: orderType.value,
    table_id: selectedTableId.value ?? undefined,
    delivery_id: selectedAddressId.value ?? undefined,
    coupon_code: couponCode.value,
    notes: notes.value
  });
}

onMounted(() => {
  fetchTables();
  fetchAddresses();
});
</script>

<template>
  <v-container>
    <h1 class="title text-h4 mt-4 mb-8">{{ t('checkout.title') }}</h1>
    <v-row>
      <v-col cols="12" md="7">
        <v-card variant="outlined" class="mb-4">
          <v-card-title class="subtitle">{{ t('checkout.summary') }}</v-card-title>
          <v-list>
            <v-list-item v-for="item in cartStore.items" :key="item.cartItemId">
              <v-list-item-title class="text">{{ item.product.name }} ({{ item.quantity }}x)</v-list-item-title>
              <template #append>
                <span class="text">R$ {{ (Number(item.product.price) * item.quantity).toFixed(2) }}</span>
              </template>
            </v-list-item>
          </v-list>
          <v-divider></v-divider>
          <v-card-text class="d-flex justify-space-between">
            <span class="subtitle">{{ t('checkout.subtotal') }}</span>
            <span class="subtitle">R$ {{ cartStore.subtotal.toFixed(2) }}</span>
          </v-card-text>
        </v-card>
      </v-col>
      <v-col cols="12" md="5">
        <v-card variant="outlined">
          <v-card-title class="subtitle">{{ t('checkout.details') }}</v-card-title>
          <v-card-text>
            <v-radio-group v-model="orderType" inline :label="t('checkout.orderType')" class="mb-4">
              <v-radio :label="t('checkout.takeout')" value="takeout" class="text"></v-radio>
              <v-radio :label="t('checkout.dineIn')" value="dine-in" class="text"></v-radio>
              <v-radio :label="t('checkout.delivery')" value="delivery" class="text"></v-radio>
            </v-radio-group>

              <v-select v-if="orderType === 'dine-in'" v-model="selectedTableId" :items="tables" item-title="number" item-value="id" :label="t('checkout.selectTable')">
              <template v-slot:item="{ props, item }">
                <v-list-item
                  v-bind="props"
                  :title="t('reservation.tableLabel', { number: item.raw.number })"
                  :subtitle="t('reservation.tableSubtitle', { capacity: item.raw.capacity })"
                ></v-list-item>
              </template>
            </v-select>

            <v-select v-if="orderType === 'delivery'" v-model="selectedAddressId" :items="addresses" item-title="street" item-value="id" :label="t('checkout.selectAddress')">
              <template v-slot:item="{ props, item }">
                <v-list-item v-bind="props" :title="`${item.raw.street}, ${item.raw.number}`" :subtitle="item.raw.city"></v-list-item>
              </template>
            </v-select>

            <v-text-field v-model="couponCode" :label="t('checkout.coupon')" :placeholder="t('checkout.couponPlaceholder')" class="mt-4" />
            <v-textarea v-model="notes" :label="t('checkout.notes')" />
          </v-card-text>
        </v-card>
        <v-btn @click="finalizeOrder" block class="mt-4" size="large">{{ t('checkout.confirm') }}</v-btn>
      </v-col>
    </v-row>
  </v-container>
</template>
