import api from '../api/axios';
import type { Categoria } from '../types';
import { 
  fromBackendCategoryList, 
  fromBackendCategorySingle,
  type BackendOperationResponse,
  type BackendCategoryResponse
} from '../mappers/categoryMapper';

/**
 * Tipos de petición para categorías
 */

// Request para crear una categoría
export interface CreateCategoryRequest {
  nombre: string;
  descripcion?: string;
  imagenUrl?: string;
  ordenDisplay?: number;
}

// Request para actualizar una categoría
export interface UpdateCategoryRequest {
  nombre: string;
  descripcion?: string;
  imagenUrl?: string;
  ordenDisplay?: number;
}

// Tipos del backend
interface BackendCreateCategoryRequest {
  Nombre: string;
  Descripcion?: string;
  ImagenUrl?: string;
  OrdenDisplay: number;
}

interface BackendUpdateCategoryRequest {
  Nombre: string;
  Descripcion?: string;
  ImagenUrl?: string;
  OrdenDisplay: number;
}

/**
 * Servicio de categorías
 * Se integra con el CategoriesController del backend
 */
export const categoryService = {
  /**
   * Obtiene todas las categorías
   * GET /api/categorias
   */
  getAll: async (): Promise<Categoria[]> => {
    const response = await api.get<BackendOperationResponse<BackendCategoryResponse[]>>('/categorias');
    return fromBackendCategoryList(response.data);
  },

  /**
   * Obtiene una categoría por su ID
   * GET /api/categorias/{id}
   */
  getById: async (categoryId: number): Promise<Categoria | null> => {
    const response = await api.get<BackendOperationResponse<BackendCategoryResponse>>(`/categorias/${categoryId}`);
    return fromBackendCategorySingle(response.data);
  },

  /**
   * Crea una nueva categoría (Admin)
   * POST /api/categorias
   */
  create: async (request: CreateCategoryRequest): Promise<Categoria> => {
    const payload: BackendCreateCategoryRequest = {
      Nombre: request.nombre,
      Descripcion: request.descripcion,
      ImagenUrl: request.imagenUrl,
      OrdenDisplay: request.ordenDisplay || 0
    };
    
    const response = await api.post<BackendOperationResponse<BackendCategoryResponse>>('/categorias', payload);
    return fromBackendCategorySingle(response.data) as Categoria;
  },

  /**
   * Actualiza una categoría (Admin)
   * PUT /api/categorias/{id}
   */
  update: async (categoryId: number, request: UpdateCategoryRequest): Promise<Categoria> => {
    const payload: BackendUpdateCategoryRequest = {
      Nombre: request.nombre,
      Descripcion: request.descripcion,
      ImagenUrl: request.imagenUrl,
      OrdenDisplay: request.ordenDisplay || 0
    };
    
    const response = await api.put<BackendOperationResponse<BackendCategoryResponse>>(`/categorias/${categoryId}`, payload);
    return fromBackendCategorySingle(response.data) as Categoria;
  },

  /**
   * Elimina una categoría (Admin)
   * DELETE /api/categorias/{id}
   */
  delete: async (categoryId: number): Promise<void> => {
    await api.delete(`/categorias/${categoryId}`);
  }
};
