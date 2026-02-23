import api from '../api/axios';
import type { Pedido, PedidoItem } from '../types';
import { 
  fromBackendOrderList, 
  fromBackendOrderSingle,
  type BackendOperationResponse,
  type BackendOrderResponse,
  type BackendOrderItemResponse
} from '../mappers/orderMapper';

/**
 * Tipos de petición para pedidos
 */

// Request para crear un pedido desde el checkout
export interface CreateOrderRequest {
  direccion: string;
  telefono: string;
  distanciaKm?: number;
  notas?: string;
  items: {
    productoId: number;
    cantidad: number;
  }[];
}

// Request para actualizar el estado de un pedido
export interface UpdateOrderStatusRequest {
  estado: string;
}

// Request para cancelar un pedido
export interface CancelOrderRequest {
  razon?: string;
}

/**
 * Tipos de respuesta del backend
 */
interface BackendCreateOrderItemRequest {
  ProductId: number;
  Cantidad: number;
}

interface BackendCreateOrderRequest {
  DireccionEnvio: string;
  Telefono: string;
  DistanceKm: number;
  Notas?: string;
  Items: BackendCreateOrderItemRequest[];
}

interface BackendUpdateStatusRequest {
  Estado: string;
}

interface BackendCancelOrderRequest {
  Razon?: string;
}

/**
 * Servicio de pedidos
 * Se integra con el OrdersController del backend
 */
export const orderService = {
  /**
   * Obtiene todos los pedidos (Admin)
   * GET /api/pedidos
   */
  getAllOrders: async (): Promise<Pedido[]> => {
    const response = await api.get<BackendOperationResponse<BackendOrderResponse[]>>('/pedidos');
    return fromBackendOrderList(response.data);
  },

  /**
   * Obtiene los pedidos del cliente actual
   * GET /api/pedidos/mis-pedidos
   */
  getMyOrders: async (): Promise<Pedido[]> => {
    const response = await api.get<BackendOperationResponse<BackendOrderResponse[]>>('/pedidos/mis-pedidos');
    return fromBackendOrderList(response.data);
  },

  /**
   * Obtiene un pedido por su ID
   * GET /api/pedidos/{id}
   */
  getOrderById: async (orderId: number): Promise<Pedido | null> => {
    const response = await api.get<BackendOperationResponse<BackendOrderResponse>>(`/pedidos/${orderId}`);
    return fromBackendOrderSingle(response.data);
  },

  /**
   * Crea un nuevo pedido (checkout)
   * POST /api/pedidos
   */
  createOrder: async (request: CreateOrderRequest): Promise<Pedido> => {
    const payload: BackendCreateOrderRequest = {
      DireccionEnvio: request.direccion,
      Telefono: request.telefono,
      DistanceKm: request.distanciaKm || 1,
      Notas: request.notas,
      Items: request.items.map(item => ({
        ProductId: item.productoId,
        Cantidad: item.cantidad
      }))
    };
    
    const response = await api.post<BackendOperationResponse<BackendOrderResponse>>('/pedidos', payload);
    return fromBackendOrderSingle(response.data) as Pedido;
  },

  /**
   * Actualiza el estado de un pedido (Admin)
   * PUT /api/pedidos/{id}/estado
   */
  updateStatus: async (orderId: number, newStatus: string): Promise<Pedido> => {
    const payload: BackendUpdateStatusRequest = {
      Estado: newStatus
    };
    
    const response = await api.put<BackendOperationResponse<BackendOrderResponse>>(`/pedidos/${orderId}/estado`, payload);
    return fromBackendOrderSingle(response.data) as Pedido;
  },

  /**
   * Cancela un pedido
   * POST /api/pedidos/{id}/cancelar
   */
  cancelOrder: async (orderId: number, reason?: string): Promise<Pedido> => {
    const payload: BackendCancelOrderRequest = {
      Razon: reason
    };
    
    const response = await api.post<BackendOperationResponse<BackendOrderResponse>>(`/pedidos/${orderId}/cancelar`, payload);
    return fromBackendOrderSingle(response.data) as Pedido;
  }
};

// Re-exportar tipos para compatibilidad
export type { Pedido, PedidoItem };
