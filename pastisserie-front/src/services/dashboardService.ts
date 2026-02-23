import api from '../api/axios';
import type { DashboardData } from '../types';

/**
 * Tipos del backend para dashboard
 */
interface BackendDashboardStatsResponse {
  TotalVentas: number;
  PedidosHoy: number;
  ProductosVendidos: number;
  PromocionesActivas: number;
  VentasSemanales: BackendDailySalesResponse[];
  TopProductos: BackendTopProductResponse[];
}

interface BackendDailySalesResponse {
  Dia: string;
  Fecha: string;
  Monto: number;
}

interface BackendTopProductResponse {
  ProductoId: number;
  Nombre: string;
  Cantidad: number;
}

interface BackendOperationResponse<T> {
  Success: boolean;
  Data: T;
  Message: string;
}

/**
 * Mapper para convertir datos del backend
 */
const mapDailySales = (data: BackendDailySalesResponse[]) => {
  return data.map(item => ({
    name: item.Dia,
    ventas: item.Monto
  }));
};

const mapTopProducts = (data: BackendTopProductResponse[]) => {
  return data.map(item => ({
    name: item.Nombre,
    cantidad: item.Cantidad
  }));
};

/**
 * Servicio de dashboard
 * Se integra con el DashboardController del backend
 */
export const dashboardService = {
  /**
   * Obtiene las estadísticas principales del dashboard
   * GET /api/dashboard/estadisticas
   */
  getStats: async (): Promise<Omit<DashboardData, 'recentOrders'>> => {
    try {
      const response = await api.get<BackendOperationResponse<BackendDashboardStatsResponse>>('/dashboard/estadisticas');
      
      if (response.data.Success && response.data.Data) {
        const stats = response.data.Data;
        
        return {
          kpis: [
            { 
              label: 'Total de Ventas', 
              value: `$${stats.TotalVentas.toLocaleString('es-CO')}`, 
              change: stats.TotalVentas > 0 ? '+' : '',
              isPositive: true, 
              icon: 'sales' 
            },
            { 
              label: 'Pedidos del Día', 
              value: stats.PedidosHoy.toString(), 
              change: 'hoy',
              isPositive: true, 
              icon: 'orders' 
            },
            { 
              label: 'Productos Vendidos', 
              value: stats.ProductosVendidos.toString(), 
              change: 'total',
              isPositive: true, 
              icon: 'products' 
            },
            { 
              label: 'Promociones Activas', 
              value: stats.PromocionesActivas.toString(), 
              change: '',
              isPositive: true, 
              icon: 'promos' 
            },
          ],
          salesData: mapDailySales(stats.VentasSemanales),
          topProducts: mapTopProducts(stats.TopProductos)
        };
      }
      
      // Si hay error, retornar datos por defecto
      return getDefaultStats();
    } catch (error) {
      console.error('Error fetching dashboard stats:', error);
      return getDefaultStats();
    }
  },

  /**
   * Obtiene las ventas de los últimos 7 días
   * GET /api/dashboard/ventas-semana
   */
  getWeeklySales: async (): Promise<{ name: string; ventas: number }[]> => {
    try {
      const response = await api.get<BackendOperationResponse<BackendDailySalesResponse[]>>('/dashboard/ventas-semana');
      
      if (response.data.Success && response.data.Data) {
        return mapDailySales(response.data.Data);
      }
      
      return getDefaultSalesData();
    } catch (error) {
      console.error('Error fetching weekly sales:', error);
      return getDefaultSalesData();
    }
  },

  /**
   * Obtiene los productos más vendidos
   * GET /api/dashboard/top-productos
   */
  getTopProducts: async (): Promise<{ name: string; cantidad: number }[]> => {
    try {
      const response = await api.get<BackendOperationResponse<BackendTopProductResponse[]>>('/dashboard/top-productos');
      
      if (response.data.Success && response.data.Data) {
        return mapTopProducts(response.data.Data);
      }
      
      return getDefaultTopProducts();
    } catch (error) {
      console.error('Error fetching top products:', error);
      return getDefaultTopProducts();
    }
  }
};

// Funciones helper para datos por defecto
function getDefaultStats() {
  return {
    kpis: [
      { label: 'Total de Ventas', value: '$0', change: 'Sin datos', isPositive: true, icon: 'sales' as const },
      { label: 'Pedidos del Día', value: '0', change: '0%', isPositive: true, icon: 'orders' as const },
      { label: 'Productos Vendidos', value: '0', change: '0%', isPositive: true, icon: 'products' as const },
      { label: 'Promociones Activas', value: '0', change: '0%', isPositive: true, icon: 'promos' as const },
    ],
    salesData: getDefaultSalesData(),
    topProducts: getDefaultTopProducts()
  };
}

function getDefaultSalesData() {
  return [
    { name: 'Lun', ventas: 0 },
    { name: 'Mar', ventas: 0 },
    { name: 'Mié', ventas: 0 },
    { name: 'Jue', ventas: 0 },
    { name: 'Vie', ventas: 0 },
    { name: 'Sáb', ventas: 0 },
    { name: 'Dom', ventas: 0 },
  ];
}

function getDefaultTopProducts() {
  return [
    { name: 'Sin datos', cantidad: 0 },
  ];
}
