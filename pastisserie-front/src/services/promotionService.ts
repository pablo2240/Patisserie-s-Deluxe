import api from '../api/axios';
import type { Promocion } from '../types';
import { 
  fromBackendPromotionList, 
  fromBackendPromotionSingle,
  type BackendOperationResponse,
  type BackendPromotionResponse
} from '../mappers/promotionMapper';

/**
 * Tipos de petición para promociones
 */

// Request para crear una promoción
export interface CreatePromotionRequest {
  nombre: string;
  descripcion?: string;
  productoId: number;
  porcentajeDescuento: number;
  precioEspecial?: number;
  fechaInicio: string;
  fechaFin?: string;
  maxComprasPorUsuario?: number;
  stockLimitado?: number;
}

// Request para actualizar una promoción
export interface UpdatePromotionRequest {
  nombre?: string;
  descripcion?: string;
  porcentajeDescuento?: number;
  precioEspecial?: number;
  fechaFin?: string;
  stockLimitado?: number;
  estaActiva?: boolean;
}

// Tipos del backend
interface BackendCreatePromotionRequest {
  Nombre: string;
  Descripcion?: string;
  ProductId: number;
  PorcentajeDescuento: number;
  PrecioEspecial?: number;
  FechaInicio: string;
  FechaFin?: string;
  MaxComprasPorUsuario: number;
  StockLimitado?: number;
}

interface BackendUpdatePromotionRequest {
  Nombre?: string;
  Descripcion?: string;
  PorcentajeDescuento?: number;
  PrecioEspecial?: number;
  FechaFin?: string;
  StockLimitado?: number;
  EstaActiva?: boolean;
}

/**
 * Servicio de promociones
 * Se integra con el PromotionsController del backend
 */
export const promotionService = {
  /**
   * Obtiene todas las promociones activas
   * GET /api/promociones
   */
  getActive: async (): Promise<Promocion[]> => {
    const response = await api.get<BackendOperationResponse<BackendPromotionResponse[]>>('/promociones');
    return fromBackendPromotionList(response.data);
  },

  /**
   * Obtiene una promoción por su ID
   * GET /api/promociones/{id}
   */
  getById: async (promotionId: number): Promise<Promocion | null> => {
    const response = await api.get<BackendOperationResponse<BackendPromotionResponse>>(`/promociones/${promotionId}`);
    return fromBackendPromotionSingle(response.data);
  },

  /**
   * Crea una nueva promoción (Admin)
   * POST /api/promociones
   */
  create: async (request: CreatePromotionRequest): Promise<Promocion> => {
    const payload: BackendCreatePromotionRequest = {
      Nombre: request.nombre,
      Descripcion: request.descripcion,
      ProductId: request.productoId,
      PorcentajeDescuento: request.porcentajeDescuento,
      PrecioEspecial: request.precioEspecial,
      FechaInicio: request.fechaInicio,
      FechaFin: request.fechaFin,
      MaxComprasPorUsuario: request.maxComprasPorUsuario || 0,
      StockLimitado: request.stockLimitado
    };
    
    const response = await api.post<BackendOperationResponse<BackendPromotionResponse>>('/promociones', payload);
    return fromBackendPromotionSingle(response.data) as Promocion;
  },

  /**
   * Actualiza una promoción (Admin)
   * PUT /api/promociones/{id}
   */
  update: async (promotionId: number, request: UpdatePromotionRequest): Promise<Promocion> => {
    const payload: BackendUpdatePromotionRequest = {
      Nombre: request.nombre,
      Descripcion: request.descripcion,
      PorcentajeDescuento: request.porcentajeDescuento,
      PrecioEspecial: request.precioEspecial,
      FechaFin: request.fechaFin,
      StockLimitado: request.stockLimitado,
      EstaActiva: request.estaActiva
    };
    
    const response = await api.put<BackendOperationResponse<BackendPromotionResponse>>(`/promociones/${promotionId}`, payload);
    return fromBackendPromotionSingle(response.data) as Promocion;
  },

  /**
   * Elimina una promoción (Admin)
   * DELETE /api/promociones/{id}
   */
  delete: async (promotionId: number): Promise<void> => {
    await api.delete(`/promociones/${promotionId}`);
  }
};
