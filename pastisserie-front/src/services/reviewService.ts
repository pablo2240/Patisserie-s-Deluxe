import api from '../api/axios';
import type { Resena } from '../types';
import { 
  fromBackendReviewList, 
  fromBackendReviewSingle,
  type BackendOperationResponse,
  type BackendReviewResponse
} from '../mappers/reviewMapper';

/**
 * Tipos de petición para reseñas
 */

// Request para crear una reseña
export interface CreateReviewRequest {
  productoId: number;
  pedidoId?: number;
  calificacion: number;
  comentario?: string;
}

// Tipos del backend
interface BackendCreateReviewRequest {
  ProductId: number;
  PedidoId: number;
  Calificacion: number;
  Comentario?: string;
}

/**
 * Servicio de reseñas
 * Se integra con el ReviewsController del backend
 */
export const reviewService = {
  /**
   * Obtiene las reseñas de un producto
   * GET /api/resenas/producto/{productId}
   */
  getByProduct: async (productoId: number): Promise<Resena[]> => {
    const response = await api.get<BackendOperationResponse<BackendReviewResponse[]>>(`/resenas/producto/${productoId}`);
    return fromBackendReviewList(response.data);
  },

  /**
   * Obtiene las reseñas pendientes de aprobación (Admin)
   * GET /api/resenas/pendientes
   */
  getPending: async (): Promise<Resena[]> => {
    const response = await api.get<BackendOperationResponse<BackendReviewResponse[]>>('/resenas/pendientes');
    return fromBackendReviewList(response.data);
  },

  /**
   * Crea una nueva reseña
   * POST /api/resenas
   */
  create: async (request: CreateReviewRequest): Promise<Resena> => {
    const payload: BackendCreateReviewRequest = {
      ProductId: request.productoId,
      PedidoId: request.pedidoId || 0,
      Calificacion: request.calificacion,
      Comentario: request.comentario
    };
    
    const response = await api.post<BackendOperationResponse<BackendReviewResponse>>('/resenas', payload);
    return fromBackendReviewSingle(response.data) as Resena;
  },

  /**
   * Aprueba una reseña (Admin)
   * PUT /api/resenas/{id}/aprobar
   */
  approve: async (reviewId: number): Promise<Resena> => {
    const response = await api.put<BackendOperationResponse<BackendReviewResponse>>(`/resenas/${reviewId}/aprobar`);
    return fromBackendReviewSingle(response.data) as Resena;
  },

  /**
   * Elimina una reseña (Admin)
   * DELETE /api/resenas/{id}
   */
  delete: async (reviewId: number): Promise<void> => {
    await api.delete(`/resenas/${reviewId}`);
  }
};

// Re-exportar tipo para compatibilidad
export type { Resena };
