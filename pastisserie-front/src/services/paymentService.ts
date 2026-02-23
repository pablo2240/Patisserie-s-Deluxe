import api from '../api/axios';
import type { Pago, PaymentResponse } from '../types';
import { 
  fromBackendPaymentResponse, 
  fromBackendPaymentDetail,
  fromBackendPaymentStatus,
  type BackendPaymentOperationResponse,
  type BackendPaymentDetailResponse,
  type BackendPaymentStatusResponse
} from '../mappers/paymentMapper';

/**
 * Tipos de petición para pagos
 */

// Request para crear un pago
export interface CreatePaymentRequest {
  orderId: number;
  amount: number;
  currency?: string;
  description?: string;
}

// Tipos del backend
interface BackendCreatePaymentRequest {
  OrderId: number;
  Amount: number;
  Currency?: string;
  Description?: string;
}

interface BackendConfirmPaymentRequest {
  PaymentId: number;
  TransactionId: string;
}

/**
 * Servicio de pagos con MercadoPago
 * Se integra con el PaymentsController del backend
 */
export const paymentService = {
  /**
   * Crea un nuevo pago en MercadoPago
   * POST /api/payments
   */
  createPayment: async (request: CreatePaymentRequest): Promise<PaymentResponse> => {
    const payload: BackendCreatePaymentRequest = {
      OrderId: request.orderId,
      Amount: request.amount,
      Currency: request.currency || 'COP',
      Description: request.description
    };
    
    const response = await api.post<BackendPaymentOperationResponse>('/payments', payload);
    return fromBackendPaymentResponse(response.data);
  },

  /**
   * Obtiene el pago asociado a una orden
   * GET /api/payments/order/{orderId}
   */
  getPaymentByOrder: async (orderId: number): Promise<Pago | null> => {
    try {
      const response = await api.get<BackendPaymentDetailResponse>(`/payments/order/${orderId}`);
      return fromBackendPaymentDetail(response.data);
    } catch (error) {
      return null;
    }
  },

  /**
   * Obtiene un pago por su ID
   * GET /api/payments/{id}
   */
  getPaymentById: async (paymentId: number): Promise<Pago | null> => {
    try {
      const response = await api.get<BackendPaymentDetailResponse>(`/payments/${paymentId}`);
      return fromBackendPaymentDetail(response.data);
    } catch (error) {
      return null;
    }
  },

  /**
   * Consulta el estado de un pago en MercadoPago
   * GET /api/payments/{paymentId}/status
   */
  getPaymentStatus: async (paymentId: number) => {
    const response = await api.get<BackendPaymentStatusResponse>(`/payments/${paymentId}/status`);
    return fromBackendPaymentStatus(response.data);
  },

  /**
   * Confirma manualmente un pago (para casos de prueba o recovery)
   * POST /api/payments/confirm
   */
  confirmPayment: async (paymentId: number, transactionId: string): Promise<PaymentResponse> => {
    const payload: BackendConfirmPaymentRequest = {
      PaymentId: paymentId,
      TransactionId: transactionId
    };
    
    const response = await api.post<BackendPaymentOperationResponse>('/payments/confirm', payload);
    return fromBackendPaymentResponse(response.data);
  },

  /**
   * Redirige al usuario a la URL de pago de MercadoPago
   */
  redirectToPayment: (paymentUrl: string) => {
    if (paymentUrl) {
      window.location.href = paymentUrl;
    }
  }
};
