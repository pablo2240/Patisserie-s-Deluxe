import type { Pedido, PedidoItem } from '../types';

/**
 * Mapper para convertir la respuesta del backend (OrdersController) al formato del frontend
 * El backend usa PascalCase, el frontend usa camelCase
 */

// Tipos del backend
export interface BackendOrderResponse {
  Id: number;
  OrderCode: string;
  ClienteId: number;
  ClienteName?: string;
  DomiciliarioId?: number;
  DomiciliarioName?: string;
  Status: string;
  StatusDescription: string;
  Subtotal: number;
  ShippingCost: number;
  Total: number;
  DistanceKm: number;
  DeliveryAddress: string;
  ClientPhone: string;
  TransactionId?: string;
  PaymentUrl?: string;
  Notes?: string;
  Items: BackendOrderItemResponse[];
  CreatedAt: string;
  UpdatedAt: string;
}

export interface BackendOrderItemResponse {
  Id: number;
  ProductId: number;
  ProductName: string;
  ProductImageUrl?: string;
  Quantity: number;
  UnitPrice: number;
  Subtotal: number;
}

// Respuesta del backend (OperationResponse<T>)
export interface BackendOperationResponse<T> {
  Success: boolean;
  Data: T;
  Message: string;
}

/**
 * Convierte un item del pedido del formato backend al frontend
 */
const mapOrderItem = (item: BackendOrderItemResponse): PedidoItem => ({
  id: item.Id,
  productoId: item.ProductId,
  nombreProducto: item.ProductName,
  cantidad: item.Quantity,
  precioUnitario: item.UnitPrice,
  subtotal: item.Subtotal
});

/**
 * Convierte un pedido del formato backend al formato del frontend
 */
export const fromBackendOrder = (order: BackendOrderResponse): Pedido => ({
  id: order.Id,
  usuarioId: order.ClienteId,
  nombreUsuario: order.ClienteName || 'Cliente',
  fechaPedido: order.CreatedAt,
  estado: order.StatusDescription,
  subtotal: order.Subtotal,
  iva: order.Subtotal * 0.19, // Calculamos IVA (19%)
  costoEnvio: order.ShippingCost,
  total: order.Total,
  esPersonalizado: false,
  aprobado: true,
  items: order.Items.map(mapOrderItem),
  direccionEnvio: {
    id: 0,
    nombreCompleto: order.ClienteName || '',
    direccion: order.DeliveryAddress,
    telefono: order.ClientPhone,
    esPredeterminada: false
  }
});

/**
 * Convierte una lista de pedidos del backend al formato del frontend
 */
export const fromBackendOrderList = (response: BackendOperationResponse<BackendOrderResponse[]>): Pedido[] => {
  if (!response.Data || !Array.isArray(response.Data)) {
    return [];
  }
  return response.Data.map(fromBackendOrder);
};

/**
 * Convierte un solo pedido del backend al formato del frontend
 */
export const fromBackendOrderSingle = (response: BackendOperationResponse<BackendOrderResponse>): Pedido | null => {
  if (!response.Data) {
    return null;
  }
  return fromBackendOrder(response.Data);
};
