<script setup lang="ts">
import { ref, onMounted, computed, nextTick } from 'vue';
import api from '@/plugins/axios';
import { useErrorStore } from '@/stores/error';
import { useSnackbarStore } from '@/stores/snackbar';
import { useCatalogStore } from '@/stores/catalog';
import { useI18n } from 'vue-i18n';

interface Ingredient {
  id: number;
  name: string;
}

interface ProductIngredient {
  id: number;
  quantity: number | string;
  // O backend aninha os dados do pivô assim
  pivot?: {
    quantity: number | string;
  };
}

interface Product {
  id: number;
  name: string;
  description: string;
  price: string | number;
  promotional_price: string | number | null;
  category_id: number;
  image_path?: string | null;
  image_base64?: string | null;
  ingredients: ProductIngredient[];
}

interface ProductForm {
  name: string;
  description: string;
  price: number | null;
  promotional_price: number | null;
  category_id: number | null;
  ingredient_ids: number[];
  ingredient_quantities: Record<number, number | null>;
  image_base64: string;
}

const errorStore = useErrorStore();
const snackbarStore = useSnackbarStore();
const catalogStore = useCatalogStore();
const { t, locale } = useI18n();

const products = ref<Product[]>([]);
const ingredients = ref<Ingredient[]>([]);
const loading = ref(false);
const dialog = ref(false);
const deleteDialog = ref(false);
const editedItem = ref<Product | null>(null);
const itemToDelete = ref<Product | null>(null);

const formDefault: ProductForm = {
  name: '', description: '', price: null, promotional_price: null,
  category_id: null, ingredient_ids: [], ingredient_quantities: {}, image_base64: ''
};
const form = ref<ProductForm>({ ...formDefault });
const imagePreview = ref<string>('');

const formTitle = computed(() => (editedItem.value ? `${t('common.edit')} ${t('adminProducts.tabProducts')}` : `${t('common.add')} ${t('adminProducts.tabProducts')}`));

const selectedIngredients = computed(() => {
    return ingredients.value.filter(ing => form.value.ingredient_ids.includes(ing.id));
});

const headers = computed(() => [
  { title: t('common.name'), key: 'name' },
  { title: t('fields.price'), key: 'price' },
  { title: t('common.actions'), key: 'actions', sortable: false, align: 'end' },
] as const);

async function fetchProducts() {
  loading.value = true;
  try {
    const response = await api.get('/products');
    const raw = response.data.data || [];
    products.value = raw.map((p: any) => ({
      ...p,
      ingredients: (p.product_ingredients || p.ingredients || []).map((pi: any) => {
        const qty = pi.quantity ?? pi.pivot?.quantity ?? 1;
        const ingId = pi.ingredient_id ?? pi.id ?? pi.ingredient?.id;
        return {
          id: ingId,
          name: pi.ingredient?.name,
          quantity: qty,
          pivot: { quantity: qty }
        };
      })
    }));
  } catch (error) { errorStore.handle(error); }
  finally { loading.value = false; }
}

async function fetchIngredients() {
  try {
    const response = await api.get('/ingredients');
    ingredients.value = response.data.data;
  } catch (error) { errorStore.handle(error); }
}

function openNewDialog() {
  editedItem.value = null;
  form.value = { ...formDefault };
  imagePreview.value = '';
  dialog.value = true;
}

function openEditDialog(item: Product) {
  editedItem.value = { ...item };
  imagePreview.value = item.image_path || '';

  const quantities: Record<number, number | null> = {};
  (item.ingredients || []).forEach((ing) => {
    const qty = (ing.pivot && ing.pivot.quantity) ?? ing.quantity ?? 1;
    quantities[ing.id] = Number(qty);
  });

  form.value = {
    name: item.name,
    description: item.description,
    price: Number(item.price),
    promotional_price: item.promotional_price ? Number(item.promotional_price) : null,
    category_id: item.category_id,
    ingredient_ids: (item.ingredients || []).map((ing) => ing.id),
    ingredient_quantities: quantities,
    image_base64: '',
  };
  dialog.value = true;
}

function openDeleteDialog(item: Product) {
    itemToDelete.value = item;
    deleteDialog.value = true;
}

function closeDialog() {
  dialog.value = false;
  nextTick(() => {
    editedItem.value = null;
    form.value = { ...formDefault };
    imagePreview.value = '';
  });
}

function closeDeleteDialog() {
    deleteDialog.value = false;
    nextTick(() => {
        itemToDelete.value = null;
    });
}

async function save() {
    try {
        const payload = {
            id: editedItem.value?.id,
            name: form.value.name,
            description: form.value.description,
            price: form.value.price,
            promotional_price: form.value.promotional_price,
            category_id: form.value.category_id,
            image_base64: form.value.image_base64 || undefined,
            product_ingredients: form.value.ingredient_ids.map(id => ({
                ingredient_id: id,
                quantity: form.value.ingredient_quantities[id] || 1
            }))
        };

        if (editedItem.value) {
            await api.put(`/products/${editedItem.value.id}`, payload);
        } else {
            await api.post('/products', payload);
        }

        snackbarStore.success(t('adminProducts.saved'));
        fetchProducts();
        closeDialog();
    } catch(error) {
        errorStore.handle(error);
    }
}

async function deleteItemConfirm() {
    if (!itemToDelete.value) return;
    try {
        await api.delete(`/products/${itemToDelete.value.id}`);
        snackbarStore.success(t('adminProducts.deleted'));
        fetchProducts();
        closeDeleteDialog();
    } catch (error) {
        errorStore.handle(error);
    }
}

onMounted(() => {
  fetchProducts();
  catalogStore.fetchCategories();
  fetchIngredients();
});

function fileToBase64(file: File): Promise<string> {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => resolve(reader.result as string);
    reader.onerror = reject;
    reader.readAsDataURL(file);
  });
}

async function handleImageChange(files: File[] | File | undefined) {
  if (!files) return;
  const file = Array.isArray(files) ? files[0] : files;
  if (!file) return;
  const base64 = await fileToBase64(file);
  form.value.image_base64 = base64;
  imagePreview.value = base64;
}
</script>

<template>
  <v-card flat>
    <v-card-title class="d-flex justify-space-between align-center">
      <span class="subtitle">{{ t('adminProducts.tabProducts') }}</span>
      <v-btn prepend-icon="mdi-plus" @click="openNewDialog">{{ t('common.add') }}</v-btn>
    </v-card-title>

    <v-card-text>
      <v-data-table :headers="headers" :items="products" :loading="loading" class="text" :no-data-text="t('adminProducts.noData')">
        <template v-slot:item.price="{ item }">
          R$ {{ Number(item.price).toFixed(2) }}
        </template>
        <template v-slot:item.actions="{ item }">
            <v-icon icon="mdi-pencil" size="small" class="mr-2" @click="openEditDialog(item)"></v-icon>
            <v-icon icon="mdi-delete" size="small" @click="openDeleteDialog(item)"></v-icon>
        </template>
      </v-data-table>
    </v-card-text>

    <v-dialog v-model="dialog" max-width="700px" persistent>
      <v-card>
        <v-card-title class="subtitle">{{ formTitle }}</v-card-title>
        <v-card-text class="py-4">
          <v-text-field v-model="form.name" :label="t('common.name')" class="mb-4" />
          <v-select
            v-model="form.category_id"
            :items="catalogStore.categoryList"
            item-title="name"
            item-value="id"
            :label="t('fields.category')"
            class="mb-4"
          />
          <v-textarea v-model="form.description" :label="t('fields.description')" class="mb-4" />
          <v-row>
            <v-col cols="6"><v-text-field v-model="form.price" :label="t('fields.price')" type="number" prefix="R$" /></v-col>
            <v-col cols="6"><v-text-field v-model="form.promotional_price" :label="t('fields.promotionalPrice')" type="number" prefix="R$" /></v-col>
          </v-row>
          <v-row>
            <v-col cols="12">
              <v-file-input :label="t('fields.image')" accept="image/*" @update:modelValue="handleImageChange"></v-file-input>
              <v-img v-if="imagePreview" :src="imagePreview" max-height="200" contain class="mt-2"></v-img>
            </v-col>
          </v-row>

          <v-divider class="my-4"></v-divider>
          <p class="subtitle mb-2">{{ t('fields.ingredients') }}</p>

          <v-autocomplete
            v-model="form.ingredient_ids"
            :items="ingredients"
            item-title="name"
            item-value="id"
            :label="t('fields.ingredients')"
            multiple
            chips
            closable-chips
          />

          <v-list v-if="form.ingredient_ids.length > 0" lines="two" class="mt-4">
            <v-list-item
              v-for="ingredient in selectedIngredients"
              :key="ingredient.id"
              class="px-0"
            >
              <v-list-item-title class="text">{{ ingredient.name }}</v-list-item-title>
              <template #append>
                <v-text-field
                  v-model="form.ingredient_quantities[ingredient.id]"
                  :label="t('fields.quantity')"
                  type="number"
                  density="compact"
                  style="width: 150px"
                  hide-details
                />
              </template>
            </v-list-item>
          </v-list>

        </v-card-text>
        <v-card-actions>
          <v-spacer />
          <v-btn color="text" variant="text" @click="closeDialog">{{ t('common.cancel') }}</v-btn>
          <v-btn @click="save">{{ t('common.save') }}</v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>

    <v-dialog v-model="deleteDialog" max-width="500px">
        <v-card>
            <v-card-title class="text-h5 subtitle">{{ t('common.confirmDelete') }}</v-card-title>
            <v-card-text class="text" v-html="t('common.deleteQuestion', { item: itemToDelete?.name ?? '' })"></v-card-text>
            <v-card-actions>
                <v-spacer></v-spacer>
                <v-btn color="text" variant="text" @click="closeDeleteDialog">{{ t('common.cancel') }}</v-btn>
                <v-btn color="error" variant="elevated" @click="deleteItemConfirm">{{ t('common.delete') }}</v-btn>
                <v-spacer></v-spacer>
            </v-card-actions>
        </v-card>
    </v-dialog>

  </v-card>
</template>
