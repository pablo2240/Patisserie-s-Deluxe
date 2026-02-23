import api from '../api/axios';
import type { Producto } from '../types';
import { toBackendProduct, fromBackendProduct, fromBackendProductList } from '../mappers/productMapper';

export const productService = {
  // --- PÚBLICO ---
  getAll: async (): Promise<Producto[]> => {
    const response = await api.get('/productos');
    // El backend puede devolver: { data: [...] } o directamente [...]
    const rawData = response.data?.data || response.data || [];
    return fromBackendProductList(rawData);
  },

  getById: async (id: string | number): Promise<Producto | null> => {
    const response = await api.get(`/productos/${id}`);
    const rawData = response.data?.data || response.data;
    return rawData ? fromBackendProduct(rawData) : null;
  },

  // --- ADMIN (Gestión) ---
  create: async (producto: Omit<Producto, 'id'>): Promise<Producto> => {
    const payload = toBackendProduct(producto);
    const response = await api.post('/productos', payload);
    return fromBackendProduct(response.data);
  },

  update: async (id: number, producto: Partial<Producto>): Promise<Producto> => {
    const payload = toBackendProduct(producto);
    const response = await api.put(`/productos/${id}`, payload);
    return fromBackendProduct(response.data);
  },

  delete: async (id: number): Promise<void> => {
    await api.delete(`/productos/${id}`);
  }
};