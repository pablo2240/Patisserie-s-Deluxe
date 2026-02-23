import type { Carrito, CarritoItem } from '../types';

/**
 * Mapper para convertir la respuesta del backend (CartController) al formato del frontend
 * El backend usa PascalCase, el frontend usa camelCase
 */

// Tipos del backend
export interface BackendCartResponse {
  Id: number;
  UsuarioId: number;
  Items: BackendCartItemResponse[];
  Total: number;
  TotalItems: number;
}

export interface BackendCartItemResponse {
  Id: number;
  ProductoId: number;
  NombreProducto: string;
  PrecioUnitario: number;
  Cantidad: number;
  Subtotal: number;
  ImagenUrl?: string;
}

// Respuesta del backend (OperationResponse<T>)
export interface BackendOperationResponse<T> {
  Success: boolean;
  Data: T;
  Message: string;
}

/**
 * Convierte un item del carrito del formato backend al frontend
 */
const mapCartItem = (item: BackendCartItemResponse): CarritoItem => ({
  id: item.Id,
  productoId: item.ProductoId,
  nombreProducto: item.NombreProducto,
  precioUnitario: item.PrecioUnitario,
  cantidad: item.Cantidad,
  subtotal: item.Subtotal,
  imagenUrl: item.ImagenUrl
});

/**
 * Convierte la respuesta del carrito del backend al formato del frontend
 */
export const fromBackendCart = (response: BackendOperationResponse<BackendCartResponse>): Carrito => {
  if (!response.Data) {
    return {
      id: 0,
      usuarioId: 0,
      items: [],
      total: 0,
      totalItems: 0
    };
  }

  return {
    id: response.Data.Id,
    usuarioId: response.Data.UsuarioId,
    items: response.Data.Items.map(mapCartItem),
    total: response.Data.Total,
    totalItems: response.Data.TotalItems
  };
};

/**
 * Convierte la respuesta de string del backend
 */
export const fromBackendStringResponse = (response: BackendOperationResponse<string>): string => {
  return response.Message || response.Data || '';
};
