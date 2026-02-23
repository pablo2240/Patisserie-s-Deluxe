import type { Producto } from '../types';

/**
 * Mapper para convertir entre formato frontend (camelCase) y formato backend (PascalCase)
 * Backend espera: Nombre, Precio, CategoriaId, etc.
 * Frontend usa: nombre, precio, categoriaId, etc.
 */

// Tipo para el payload que espera el backend (Create/Update)
export interface BackendProductPayload {
  Nombre: string;
  Descripcion: string;
  Precio: number;
  Stock: number;
  ImagenUrl: string;
  CategoriaId: number;
}

/**
 * Convierte un producto del frontend al formato del backend
 */
export const toBackendProduct = (product: Partial<Producto>): BackendProductPayload => {
  return {
    Nombre: product.nombre || '',
    Descripcion: product.descripcion || '',
    Precio: Number(product.precio) || 0,
    Stock: Number(product.stock) || 0,
    ImagenUrl: product.imagenUrl || '',
    CategoriaId: Number(product.categoriaId) || 1
  };
};

/**
 * Convierte la respuesta del backend al formato del frontend
 * Maneja ambos formatos: camelCase y PascalCase
 */
export const fromBackendProduct = (data: any): Producto => {
  // El backend puede responder con diferentes formatos
  // Intentamos detectar el formato y normalizarlo
  
  // Categoría puede venir como string (nombre) o como objeto
  let categoria = 'General';
  let categoriaId = 1;
  
  if (typeof data.categoria === 'string') {
    categoria = data.categoria;
  } else if (data.Categoria?.nombre) {
    categoria = data.Categoria.nombre;
  }
  
  if (data.categoriaId) {
    categoriaId = data.categoriaId;
  } else if (data.CategoriaId) {
    categoriaId = data.CategoriaId;
  } else if (data.Categoria?.id) {
    categoriaId = data.Categoria.id;
  }
  
  return {
    id: data.id || 0,
    nombre: data.nombre || data.Nombre || '',
    descripcion: data.descripcion || data.Descripcion || '',
    precio: data.precio || data.Precio || 0,
    stock: data.stock || data.Stock || 0,
    stockMinimo: data.stockMinimo || data.StockMinimo,
    categoria,
    categoriaId,
    imagenUrl: data.imagenUrl || data.ImagenUrl || '',
    esPersonalizable: data.esPersonalizable ?? data.EsPersonalizable ?? false,
    activo: data.activo ?? data.IsActive ?? data.activo ?? true,
    promedioCalificacion: data.promedioCalificacion ?? data.PromedioCalificacion ?? 0,
    totalReviews: data.totalReviews ?? data.TotalReviews ?? 0
  };
};

/**
 * Convierte un array de productos del backend al formato del frontend
 */
export const fromBackendProductList = (data: any[]): Producto[] => {
  if (!Array.isArray(data)) return [];
  return data.map(fromBackendProduct);
};
