import type { Categoria } from '../types';

/**
 * Mapper para convertir la respuesta del backend (CategoriesController) al formato del frontend
 * El backend usa PascalCase, el frontend usa camelCase
 */

// Tipos del backend
export interface BackendCategoryResponse {
  Id: number;
  Nombre: string;
  Descripcion?: string;
  ImagenUrl?: string;
  OrdenDisplay: number;
  EstaActiva: boolean;
  FechaCreacion: string;
  FechaActualizacion?: string;
  CantidadProductos: number;
}

// Respuesta del backend (OperationResponse<T>)
export interface BackendOperationResponse<T> {
  Success: boolean;
  Data: T;
  Message: string;
}

/**
 * Convierte una categoría del formato backend al formato del frontend
 */
export const fromBackendCategory = (category: BackendCategoryResponse): Categoria => ({
  id: category.Id,
  nombre: category.Nombre,
  descripcion: category.Descripcion,
  imagenUrl: category.ImagenUrl,
  ordenDisplay: category.OrdenDisplay,
  estaActiva: category.EstaActiva,
  fechaCreacion: category.FechaCreacion,
  cantidadProductos: category.CantidadProductos
});

/**
 * Convierte una lista de categorías del backend al formato del frontend
 */
export const fromBackendCategoryList = (response: BackendOperationResponse<BackendCategoryResponse[]>): Categoria[] => {
  if (!response.Data || !Array.isArray(response.Data)) {
    return [];
  }
  return response.Data.map(fromBackendCategory);
};

/**
 * Convierte una categoría individual del backend al formato del frontend
 */
export const fromBackendCategorySingle = (response: BackendOperationResponse<BackendCategoryResponse>): Categoria | null => {
  if (!response.Data) {
    return null;
  }
  return fromBackendCategory(response.Data);
};
