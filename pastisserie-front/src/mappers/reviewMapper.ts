import type { Resena } from '../types';

/**
 * Mapper para convertir la respuesta del backend (ReviewsController) al formato del frontend
 * El backend usa PascalCase, el frontend usa camelCase
 */

// Tipos del backend
export interface BackendReviewResponse {
  Id: number;
  ProductoId: number;
  ProductoNombre?: string;
  UsuarioId: number;
  UsuarioNombre: string;
  Calificacion: number;
  Comentario?: string;
  FechaCreacion: string;
  EstaAprobada: boolean;
}

// Respuesta del backend (OperationResponse<T>)
export interface BackendOperationResponse<T> {
  Success: boolean;
  Data: T;
  Message: string;
}

/**
 * Convierte una reseña del formato backend al formato del frontend
 */
export const fromBackendReview = (review: BackendReviewResponse): Resena => ({
  id: review.Id,
  productoId: review.ProductoId,
  productoNombre: review.ProductoNombre,
  usuarioId: review.UsuarioId,
  usuarioNombre: review.UsuarioNombre,
  calificacion: review.Calificacion,
  comentario: review.Comentario,
  fechaCreacion: review.FechaCreacion,
  aprobada: review.EstaAprobada
});

/**
 * Convierte una lista de reseñas del backend al formato del frontend
 */
export const fromBackendReviewList = (response: BackendOperationResponse<BackendReviewResponse[]>): Resena[] => {
  if (!response.Data || !Array.isArray(response.Data)) {
    return [];
  }
  return response.Data.map(fromBackendReview);
};

/**
 * Convierte una reseña individual del backend al formato del frontend
 */
export const fromBackendReviewSingle = (response: BackendOperationResponse<BackendReviewResponse>): Resena | null => {
  if (!response.Data) {
    return null;
  }
  return fromBackendReview(response.Data);
};
