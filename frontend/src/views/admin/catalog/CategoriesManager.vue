<script setup lang="ts">
import { ref, onMounted, computed, nextTick } from 'vue';
import { useCatalogStore, type Category } from '@/stores/catalog';
import { useSnackbarStore } from '@/stores/snackbar';
import api from '@/plugins/axios';
import { useErrorStore } from '@/stores/error';
import { useI18n } from 'vue-i18n';

const catalogStore = useCatalogStore();
const snackbarStore = useSnackbarStore();
const errorStore = useErrorStore();
const { t } = useI18n();

const dialog = ref(false);
const deleteDialog = ref(false);
const editedItem = ref<Category | null>(null);
const itemToDelete = ref<Category | null>(null);
const form = ref({ name: '', description: '', image_base64: '' });
const imagePreview = ref<string>('');

const formTitle = computed(() => (editedItem.value ? `${t('common.edit')} ${t('adminProducts.tabCategories')}` : `${t('common.add')} ${t('adminProducts.tabCategories')}`));

const headers = [
  { title: t('common.name'), key: 'name' },
  { title: t('fields.description') ?? 'Description', key: 'description' },
  { title: t('common.actions'), key: 'actions', sortable: false, align: 'end' },
] as const;

function openNewDialog() {
  editedItem.value = null;
  form.value = { name: '', description: '', image_base64: '' };
  imagePreview.value = '';
  dialog.value = true;
}

function openEditDialog(item: Category) {
  editedItem.value = { ...item };
  form.value = {
    name: item.name,
    description: item.description ?? '',
    image_base64: ''
  };
  imagePreview.value = item.image_path || '';
  dialog.value = true;
}

function openDeleteDialog(item: Category) {
  itemToDelete.value = item;
  deleteDialog.value = true;
}

async function save() {
  try {
    if (editedItem.value) {
      const response = await api.put(`/categories/${editedItem.value.id}`, form.value);
      snackbarStore.success(response.data.message);
    } else {
      await catalogStore.createCategory(form.value);
    }
    await catalogStore.fetchCategories();
    closeDialog();
  } catch (error) {
    errorStore.handle(error);
  }
}

async function deleteItemConfirm() {
  if (!itemToDelete.value) return;
  try {
    const response = await api.delete(`/categories/${itemToDelete.value.id}`);
    snackbarStore.success(response.data.message);
    await catalogStore.fetchCategories();
    closeDeleteDialog();
  } catch (error) {
    errorStore.handle(error);
  }
}

function closeDialog() {
  dialog.value = false;
  nextTick(() => {
    editedItem.value = null;
    form.value = { name: '', description: '', image_base64: '' };
    imagePreview.value = '';
  });
}

function closeDeleteDialog() {
  deleteDialog.value = false;
  nextTick(() => {
    itemToDelete.value = null;
  });
}

onMounted(() => {
  catalogStore.fetchCategories();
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
      <span class="subtitle">{{ t('adminProducts.tabCategories') }}</span>
      <v-btn prepend-icon="mdi-plus" @click="openNewDialog">{{ t('common.add') }}</v-btn>
    </v-card-title>

    <v-card-text>
      <v-data-table :headers="headers" :items="catalogStore.categoryList" class="text">
        <template v-slot:item.actions="{ item }">
          <v-icon icon="mdi-pencil" size="small" class="mr-2" @click="openEditDialog(item)"></v-icon>
          <v-icon icon="mdi-delete" size="small" @click="openDeleteDialog(item)"></v-icon>
        </template>
      </v-data-table>
    </v-card-text>

    <v-dialog v-model="dialog" max-width="500px" persistent>
      <v-card>
        <v-card-title class="subtitle">{{ formTitle }}</v-card-title>
        <v-card-text>
          <v-text-field v-model="form.name" :label="t('fields.categoryName') ?? 'Category Name'"></v-text-field>
          <v-text-field v-model="form.description" :label="t('fields.descriptionOptional') ?? 'Description (Optional)'"></v-text-field>
          <v-file-input :label="t('fields.image') ?? 'Image'" accept="image/*" @update:modelValue="handleImageChange"></v-file-input>
          <v-img v-if="imagePreview" :src="imagePreview" max-height="200" contain class="mt-2"></v-img>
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
