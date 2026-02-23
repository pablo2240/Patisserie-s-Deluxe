import { useState, useEffect } from 'react';
import { 
  FiTrendingUp, FiShoppingCart, FiBox, FiTag 
} from 'react-icons/fi';
import { 
  AreaChart, Area, XAxis, YAxis, CartesianGrid, Tooltip as RechartsTooltip, ResponsiveContainer,
  BarChart, Bar
} from 'recharts';

// Servicios y Tipos
import { orderService } from '../../services/orderService';
import type { Pedido, PedidoItem } from '../../types';

const Dashboard = () => {
  const [orders, setOrders] = useState<Pedido[]>([]);
  const [loading, setLoading] = useState(true);

  // Definimos la estructura de las estadísticas
  const [stats, setStats] = useState({
    totalVentas: 0,
    totalPedidos: 0,
    productosVendidos: 0,
    promocionesActivas: 0,
    chartData: [] as { name: string; ventas: number }[],
    topProducts: [] as { name: string; cantidad: number }[]
  });

  useEffect(() => {
    const loadData = async () => {
      try {
        setLoading(true);
        
        // 👇 CORRECCIÓN FINAL DE TYPESCRIPT: 
        // Le decimos explícitamente que esto es una lista de Pedidos
        const allOrders: Pedido[] = await orderService.getAllOrders();
        
        console.log("Datos del Dashboard:", allOrders);

        // ---------------------------------------------------
        // 1. FILTRO: VENTAS REALES (Solo Entregados)
        // ---------------------------------------------------
        // Como ya tipamos 'allOrders' arriba, aquí NO dará error
        const ordenesEntregadas = allOrders.filter(o => o.estado === 'Entregado');

        // Sumar dinero (Solo de lo entregado)
        const totalMoney = ordenesEntregadas.reduce((sum, order) => sum + (order.total || 0), 0);
        
        // Contar pedidos totales (Histórico completo)
        const countOrders = allOrders.length;

        // Contar productos (Excluyendo cancelados para no falsear stock)
        const ordersToCountProducts = allOrders.filter(o => o.estado !== 'Cancelado'); 
        
        const countProducts = ordersToCountProducts.reduce((acc, order) => {
             const itemsCount = order.items?.reduce((sum, item) => sum + item.cantidad, 0) || 0;
             return acc + itemsCount;
        }, 0);

        // ---------------------------------------------------
        // 2. GRÁFICA DE LÍNEAS (Ventas por día de la semana)
        // ---------------------------------------------------
        const daysMap: { [key: string]: number } = { 
            'Lun': 0, 'Mar': 0, 'Mié': 0, 'Jue': 0, 'Vie': 0, 'Sáb': 0, 'Dom': 0 
        };

        // Solo graficamos dinero que ya entró (Entregado)
        ordenesEntregadas.forEach(order => {
            if (!order.fechaPedido) return;
            const date = new Date(order.fechaPedido);
            if (isNaN(date.getTime())) return;

            const dayIndex = date.getDay(); // 0 = Domingo
            const dayNames = ['Dom', 'Lun', 'Mar', 'Mié', 'Jue', 'Vie', 'Sáb'];
            const dayName = dayNames[dayIndex];
            
            if (daysMap[dayName] !== undefined) {
                daysMap[dayName] += order.total;
            }
        });

        const salesChartData = [
            { name: 'Lun', ventas: daysMap['Lun'] },
            { name: 'Mar', ventas: daysMap['Mar'] },
            { name: 'Mié', ventas: daysMap['Mié'] },
            { name: 'Jue', ventas: daysMap['Jue'] },
            { name: 'Vie', ventas: daysMap['Vie'] },
            { name: 'Sáb', ventas: daysMap['Sáb'] },
            { name: 'Dom', ventas: daysMap['Dom'] },
        ];

        // ---------------------------------------------------
        // 3. GRÁFICA DE BARRAS (Top Productos)
        // ---------------------------------------------------
        const productCountMap: { [key: string]: number } = {};

        ordersToCountProducts.forEach(order => {
            if (order.items && Array.isArray(order.items)) {
                order.items.forEach(item => {
                    // Usamos el nombre del producto o un fallback
                    const name = item.nombreProducto || "Producto";
                    productCountMap[name] = (productCountMap[name] || 0) + item.cantidad;
                });
            }
        });

        // Convertir a array, ordenar de mayor a menor y coger el Top 5
        const topProductsReal = Object.entries(productCountMap)
            .map(([name, cantidad]) => ({ name, cantidad }))
            .sort((a, b) => b.cantidad - a.cantidad)
            .slice(0, 5);

        // ---------------------------------------------------
        // 4. ACTUALIZAR ESTADO
        // ---------------------------------------------------
        const sortedOrders = allOrders.sort((a, b) => b.id - a.id);
        
        setOrders(sortedOrders);
        setStats({
          totalVentas: totalMoney,
          totalPedidos: countOrders,
          productosVendidos: countProducts,
          promocionesActivas: 0,
          chartData: salesChartData,
          topProducts: topProductsReal
        });

      } catch (error) {
        console.error("Error cargando dashboard:", error);
      } finally {
        setLoading(false);
      }
    };

    loadData();
  }, []);

  const getStatusColor = (status: string) => {
    switch (status) {
      case 'Entregado': return 'bg-green-100 text-green-700';
      case 'En preparación': return 'bg-yellow-100 text-yellow-700';
      case 'Pendiente': return 'bg-red-100 text-red-700';
      case 'Enviado': return 'bg-blue-100 text-blue-700';
      case 'Cancelado': return 'bg-gray-100 text-gray-500';
      default: return 'bg-gray-100 text-gray-600';
    }
  };

  const getClientName = (pedido: Pedido) => {
      if (pedido.usuario?.nombre) return pedido.usuario.nombre;
      if (pedido.nombreUsuario) return pedido.nombreUsuario;
      if (pedido.usuario?.email) return pedido.usuario.email.split('@')[0];
      return 'Cliente Web';
  };

  if (loading) return <div className="p-10 text-center text-gray-400 animate-pulse">Cargando datos...</div>;

  return (
    <div className="animate-fade-in space-y-6">
      <div className="mb-2">
        <h1 className="text-2xl font-bold text-gray-800">Dashboard</h1>
        <p className="text-gray-500 text-sm">Resumen general de tu panadería</p>
      </div>

      {/* KPI CARDS */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        
        {/* Ventas Totales (Solo Entregados) */}
        <div className="bg-white p-6 rounded-2xl shadow-sm border border-gray-100 flex justify-between items-start">
          <div>
            <p className="text-gray-500 text-sm font-medium mb-1">Ventas Totales</p>
            <h3 className="text-2xl font-bold text-gray-800 mb-1">${stats.totalVentas.toLocaleString()}</h3>
            <span className="text-xs font-semibold text-green-500">Confirmadas</span>
          </div>
          <div className="p-3 rounded-xl bg-red-900 text-white shadow-md shadow-red-900/20">
            <FiTrendingUp size={20} />
          </div>
        </div>

        {/* Total Pedidos (Histórico) */}
        <div className="bg-white p-6 rounded-2xl shadow-sm border border-gray-100 flex justify-between items-start">
          <div>
            <p className="text-gray-500 text-sm font-medium mb-1">Total Pedidos</p>
            <h3 className="text-2xl font-bold text-gray-800 mb-1">{stats.totalPedidos}</h3>
            <span className="text-xs font-semibold text-blue-500">Histórico</span>
          </div>
          <div className="p-3 rounded-xl bg-[#EBCfa8] text-[#7D2121]">
            <FiShoppingCart size={20} />
          </div>
        </div>

        {/* Productos Vendidos */}
        <div className="bg-white p-6 rounded-2xl shadow-sm border border-gray-100 flex justify-between items-start">
          <div>
            <p className="text-gray-500 text-sm font-medium mb-1">Productos Vendidos</p>
            <h3 className="text-2xl font-bold text-gray-800 mb-1">{stats.productosVendidos}</h3>
            <span className="text-xs font-semibold text-orange-500">Unidades</span>
          </div>
          <div className="p-3 rounded-xl bg-orange-100 text-orange-600">
            <FiBox size={20} />
          </div>
        </div>

        {/* Promociones (Fijo en 0 por ahora o dinámico si tienes endpoint) */}
        <div className="bg-white p-6 rounded-2xl shadow-sm border border-gray-100 flex justify-between items-start">
          <div>
            <p className="text-gray-500 text-sm font-medium mb-1">Promociones</p>
            <h3 className="text-2xl font-bold text-gray-800 mb-1">{stats.promocionesActivas}</h3>
            <span className="text-xs font-semibold text-gray-400">Activas</span>
          </div>
          <div className="p-3 rounded-xl bg-gray-100 text-gray-500">
            <FiTag size={20} />
          </div>
        </div>
      </div>

      {/* GRÁFICAS */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        
        {/* Gráfica Ventas Semanales */}
        <div className="bg-white p-6 rounded-2xl shadow-sm border border-gray-100 h-[350px] flex flex-col">
          <h3 className="font-bold text-gray-800 mb-4">Ventas Semanales (Entregado)</h3>
          <div className="flex-1 w-full min-h-0">
            <ResponsiveContainer width="100%" height="100%">
              <AreaChart data={stats.chartData} margin={{ top: 10, right: 10, left: -20, bottom: 0 }}>
                <defs>
                  <linearGradient id="colorVentas" x1="0" y1="0" x2="0" y2="1">
                    <stop offset="5%" stopColor="#7D2121" stopOpacity={0.1}/>
                    <stop offset="95%" stopColor="#7D2121" stopOpacity={0}/>
                  </linearGradient>
                </defs>
                <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#f0f0f0" />
                <XAxis dataKey="name" axisLine={false} tickLine={false} tick={{fill: '#9ca3af', fontSize: 12}} dy={10} />
                <YAxis axisLine={false} tickLine={false} tick={{fill: '#9ca3af', fontSize: 12}} />
                <RechartsTooltip 
                    formatter={(value: any) => [`$${Number(value).toLocaleString()}`, 'Ventas']}
                    contentStyle={{ borderRadius: '8px', border: 'none', boxShadow: '0 4px 10px rgba(0,0,0,0.1)' }} 
                />
                <Area type="monotone" dataKey="ventas" stroke="#7D2121" strokeWidth={3} fillOpacity={1} fill="url(#colorVentas)" dot={{ r: 4, fill: "#7D2121", strokeWidth: 2, stroke: "#fff" }} />
              </AreaChart>
            </ResponsiveContainer>
          </div>
        </div>

        {/* Gráfica Top Productos (BARRAS GRUESAS ROJAS) */}
        <div className="bg-white p-6 rounded-2xl shadow-sm border border-gray-100 h-[350px] flex flex-col">
          <h3 className="font-bold text-gray-800 mb-4">Productos Más Vendidos</h3>
          <div className="flex-1 w-full min-h-0">
            {stats.topProducts.length === 0 ? (
                <div className="h-full flex items-center justify-center text-gray-400 bg-gray-50 rounded-xl border border-dashed border-gray-200">
                    <div className="text-center">
                        <FiBox className="mx-auto mb-2 text-gray-300" size={24} />
                        <p>No hay datos suficientes aún</p>
                    </div>
                </div>
            ) : (
                <ResponsiveContainer width="100%" height="100%">
                <BarChart data={stats.topProducts} margin={{ top: 10, right: 0, left: -20, bottom: 0 }}>
                    <CartesianGrid strokeDasharray="3 3" vertical={false} stroke="#f0f0f0" />
                    <XAxis dataKey="name" axisLine={false} tickLine={false} tick={{fill: '#9ca3af', fontSize: 11}} dy={10} interval={0} />
                    <YAxis axisLine={false} tickLine={false} tick={{fill: '#9ca3af', fontSize: 12}} allowDecimals={false} />
                    <RechartsTooltip cursor={{fill: 'transparent'}} contentStyle={{ borderRadius: '8px' }} />
                    <Bar dataKey="cantidad" fill="#7D2121" radius={[6, 6, 0, 0]} barSize={50} />
                </BarChart>
                </ResponsiveContainer>
            )}
          </div>
        </div>
      </div>

      {/* TABLA DE PEDIDOS RECIENTES */}
      <div className="bg-white rounded-2xl shadow-sm border border-gray-100 overflow-hidden">
        <div className="p-6 border-b border-gray-50 flex justify-between items-center">
           <h3 className="font-bold text-gray-800">Últimos Pedidos</h3>
        </div>
        
        <div className="overflow-x-auto">
           {orders.length === 0 ? (
              <div className="text-center text-gray-400 py-12">
                 <p>No hay pedidos registrados aún.</p>
              </div>
           ) : (
              <table className="w-full text-left border-collapse">
                <thead>
                  <tr className="text-xs text-gray-400 uppercase border-b border-gray-100">
                    <th className="p-4 pl-6 font-semibold">ID</th>
                    <th className="p-4 font-semibold">Cliente</th>
                    <th className="p-4 font-semibold">Fecha</th>
                    <th className="p-4 font-semibold">Total</th>
                    <th className="p-4 font-semibold">Estado</th>
                  </tr>
                </thead>
                <tbody className="divide-y divide-gray-50">
                  {orders.slice(0, 5).map(pedido => (
                    <tr key={pedido.id} className="hover:bg-gray-50 transition-colors">
                      <td className="p-4 pl-6 font-bold text-[#7D2121]">#{pedido.id}</td>
                      <td className="p-4">
                         <div className="font-medium text-gray-800 capitalize">
                            {getClientName(pedido)}
                         </div>
                      </td>
                      <td className="p-4 text-gray-500 text-sm">
                          {new Date(pedido.fechaPedido).toLocaleDateString()}
                      </td>
                      <td className="p-4 font-bold text-gray-800">${pedido.total.toLocaleString()}</td>
                      <td className="p-4">
                        <span className={`px-3 py-1 rounded-full text-xs font-bold ${getStatusColor(pedido.estado)}`}>
                           {pedido.estado}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
           )}
        </div>
      </div>
    </div>
  );
};

export default Dashboard;