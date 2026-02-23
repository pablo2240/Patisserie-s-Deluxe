import type { Pago, PaymentResponse } from '../types';

/**
 * Mapper para convertir la respuesta del backend (PaymentsController) al formato del frontend
 * El backend usa PascalCase, el frontend usa camelCase
 */

// Tipos del backend
export interface BackendPaymentOperationResponse {
  Success: boolean;
  PaymentId?: number;
  TransactionId?: string;
  PaymentUrl?: string;
  Status?: string;
  Message?: string;
}

export interface BackendPaymentDetailResponse {
  Id: number;
  OrderId: number;
  OrderCode?: string;
  TransactionId: string;
  Status: string;
  StatusMessage?: string;
  Amount: number;
  Currency: string;
  CreatedAt: string;
  UpdatedAt?: string;
}

export interface BackendPaymentStatusResponse {
  Success: boolean;
  TransactionId?: string;
  MercadoPagoStatus?: string;
  Status: string;
  Amount: number;
  Message?: string;
}

/**
 * Convierte la respuesta de creación de pago del backend al formato del frontend
 */
export const fromBackendPaymentResponse = (response: BackendPaymentOperationResponse): PaymentResponse => ({
  success: response.Success,
  paymentId: response.PaymentId,
  transactionId: response.TransactionId,
  paymentUrl: response.PaymentUrl,
  status: response.Status,
  message: response.Message
});

/**
 * Convierte la respuesta de detalle de pago del backend al formato del frontend
 */
export const fromBackendPaymentDetail = (response: BackendPaymentDetailResponse): Pago => ({
  id: response.Id,
  orderId: response.OrderId,
  orderCode: response.OrderCode,
  transactionId: response.TransactionId,
  status: response.Status,
  statusMessage: response.StatusMessage,
  amount: response.Amount,
  currency: response.Currency,
  createdAt: response.CreatedAt,
  updatedAt: response.UpdatedAt
});

/**
 * Convierte la respuesta de estado de pago del backend al formato del frontend
 */
export const fromBackendPaymentStatus = (response: BackendPaymentStatusResponse) => ({
  success: response.Success,
  transactionId: response.TransactionId,
  mercadoPagoStatus: response.MercadoPagoStatus,
  status: response.Status,
  amount: response.Amount,
  message: response.Message
});
