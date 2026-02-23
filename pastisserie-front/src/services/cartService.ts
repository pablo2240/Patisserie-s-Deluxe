import api from '../api/axios';
import type { Carrito } from '../types';
import { 
  fromBackendCart, 
  fromBackendStringResponse,
  type BackendOperationResponse,
  type BackendCartResponse 
} from '../mappers/cartMapper';

/**
 * Tipos de petición para el carrito
 */

// Request para agregar un item al carrito
export interface AddToCartRequest {
  productoId: number;
  cantidad: number;
}

// Request para actualizar la cantidad de un item
export interface UpdateCartItemRequest {
  cantidad: number;
}

/**
 * Servicio de carrito de compras
 * Se integra con el CartController del backend
 */
export const cartService = {
  /**
   * Obtiene el carrito del usuario actual
   * GET /api/carrito
   */
  getCart: async (): Promise<Carrito> => {
    const response = await api.get<BackendOperationResponse<BackendCartResponse>>('/carrito');
    return fromBackendCart(response.data);
  },

  /**
   * Agrega un item al carrito
   * POST /api/carrito/items
   */
  addToCart: async (item: AddToCartRequest): Promise<Carrito> => {
    // El backend espera ProductoId y Cantidad (PascalCase)
    const payload = {
      ProductoId: item.productoId,
      Cantidad: item.cantidad
    };
    
    const response = await api.post<BackendOperationResponse<BackendCartResponse>>('/carrito/items', payload);
    return fromBackendCart(response.data);
  },

  /**
   * Actualiza la cantidad de un item en el carrito
   * PUT /api/carrito/items/{id}
   */
  updateCartItem: async (itemId: number, data: UpdateCartItemRequest): Promise<Carrito> => {
    // El backend espera Cantidad (PascalCase)
    const payload = {
      Cantidad: data.cantidad
    };
    
    const response = await api.put<BackendOperationResponse<BackendCartResponse>>(`/carrito/items/${itemId}`, payload);
    return fromBackendCart(response.data);
  },

  /**
   * Elimina un item del carrito
   * DELETE /api/carrito/items/{id}
   */
  removeFromCart: async (itemId: number): Promise<string> => {
    const response = await api.delete<BackendOperationResponse<string>>(`/carrito/items/${itemId}`);
    return fromBackendStringResponse(response.data);
  },

  /**
   * Vacía el carrito completamente
   * DELETE /api/carrito/clear
   */
  clearCart: async (): Promise<string> => {
    const response = await api.delete<BackendOperationResponse<string>>('/carrito/clear');
    return fromBackendStringResponse(response.data);
  }
};
