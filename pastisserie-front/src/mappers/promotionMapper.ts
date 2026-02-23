import type { Promocion } from '../types';

/**
 * Mapper para convertir la respuesta del backend (PromotionsController) al formato del frontend
 * El backend usa PascalCase, el frontend usa camelCase
 */

// Tipos del backend
export interface BackendPromotionResponse {
  Id: number;
  Nombre: string;
  Descripcion?: string;
  ProductoId: number;
  ProductoNombre?: string;
  PorcentajeDescuento: number;
  PrecioEspecial?: number;
  FechaInicio: string;
  FechaFin?: string;
  MaxComprasPorUsuario: number;
  StockLimitado?: number;
  StockUsado: number;
  EstaActiva: boolean;
  FechaCreacion: string;
  PrecioOriginal: number;
  PrecioConDescuento: number;
}

// Respuesta del backend (OperationResponse<T>)
export interface BackendOperationResponse<T> {
  Success: boolean;
  Data: T;
  Message: string;
}

/**
 * Convierte una promoción del formato backend al formato del frontend
 */
export const fromBackendPromotion = (promotion: BackendPromotionResponse): Promocion => ({
  id: promotion.Id,
  nombre: promotion.Nombre,
  descripcion: promotion.Descripcion,
  productoId: promotion.ProductoId,
  productoNombre: promotion.ProductoNombre,
  porcentajeDescuento: promotion.PorcentajeDescuento,
  precioEspecial: promotion.PrecioEspecial,
  fechaInicio: promotion.FechaInicio,
  fechaFin: promotion.FechaFin,
  maxComprasPorUsuario: promotion.MaxComprasPorUsuario,
  stockLimitado: promotion.StockLimitado,
  stockUsado: promotion.StockUsado,
  estaActiva: promotion.EstaActiva,
  fechaCreacion: promotion.FechaCreacion,
  precioOriginal: promotion.PrecioOriginal,
  precioConDescuento: promotion.PrecioConDescuento
});

/**
 * Convierte una lista de promociones del backend al formato del frontend
 */
export const fromBackendPromotionList = (response: BackendOperationResponse<BackendPromotionResponse[]>): Promocion[] => {
  if (!response.Data || !Array.isArray(response.Data)) {
    return [];
  }
  return response.Data.map(fromBackendPromotion);
};

/**
 * Convierte una promoción individual del backend al formato del frontend
 */
export const fromBackendPromotionSingle = (response: BackendOperationResponse<BackendPromotionResponse>): Promocion | null => {
  if (!response.Data) {
    return null;
  }
  return fromBackendPromotion(response.Data);
};
