import { useEffect, useState } from 'react';
import { useAuth } from '../context/AuthContext';
import { orderService } from '../services/orderService';
import { type Pedido } from '../types';
import { FiUser, FiPackage, FiClock, FiCheckCircle, FiXCircle } from 'react-icons/fi';

const Perfil = () => {
  const { user, logout } = useAuth();
  const [pedidos, setPedidos] = useState<Pedido[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchOrders = async () => {
      try {
        const response = await orderService.getMyOrders();
        if (response.succeeded) {
          // Ordenamos por fecha descendente (más reciente primero)
          const sortedOrders = response.data.sort((a, b) => 
            new Date(b.fechaPedido).getTime() - new Date(a.fechaPedido).getTime()
          );
          setPedidos(sortedOrders);
        }
      } catch (error) {
        console.error('Error fetching orders', error);
      } finally {
        setLoading(false);
      }
    };

    fetchOrders();
  }, []);

  // Función para obtener color según estado
  const getStatusColor = (estado: string) => {
    switch (estado) {
      case 'Pendiente': return 'bg-yellow-100 text-yellow-800';
      case 'Entregado': return 'bg-green-100 text-green-800';
      case 'Cancelado': return 'bg-red-100 text-red-800';
      default: return 'bg-blue-100 text-blue-800';
    }
  };

  // Función para obtener icono según estado
  const getStatusIcon = (estado: string) => {
    switch (estado) {
      case 'Entregado': return <FiCheckCircle />;
      case 'Cancelado': return <FiXCircle />;
      default: return <FiClock />;
    }
  };

  return (
    <div className="pt-28 pb-12 min-h-screen animate-fade-in bg-gray-50">
      <div className="container mx-auto px-4">
        <h1 className="text-3xl font-serif font-bold mb-8">Mi Cuenta</h1>

        <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
          
          {/* Tarjeta de Perfil */}
          <div className="md:col-span-1">
            <div className="bg-white p-6 rounded-xl shadow-sm border border-gray-100 sticky top-28">
              <div className="flex flex-col items-center text-center mb-6">
                <div className="w-24 h-24 bg-patisserie-cream rounded-full flex items-center justify-center text-patisserie-red mb-4 border-2 border-patisserie-red">
                  <FiUser size={40} />
                </div>
                <h2 className="text-xl font-bold">{user?.nombre}</h2>
                <p className="text-gray-500 text-sm">{user?.email}</p>
                <p className="text-xs text-gray-400 mt-1">Miembro desde {new Date(user?.fechaRegistro || '').getFullYear()}</p>
              </div>
              
              <div className="space-y-2">
                <button className="w-full text-left px-4 py-2 rounded hover:bg-gray-50 text-gray-700 font-medium border-l-4 border-patisserie-red bg-gray-50">
                  Historial de Pedidos
                </button>
                <button className="w-full text-left px-4 py-2 rounded hover:bg-gray-50 text-gray-700 font-medium border-l-4 border-transparent">
                  Direcciones Guardadas
                </button>
              </div>

              <button 
                onClick={logout}
                className="w-full mt-8 border border-red-200 text-red-500 py-2 rounded hover:bg-red-50 transition-colors"
              >
                Cerrar Sesión
              </button>
            </div>
          </div>

          {/* Lista de Pedidos */}
          <div className="md:col-span-2">
            <h2 className="text-xl font-bold mb-6 flex items-center gap-2">
              <FiPackage /> Historial de Pedidos
            </h2>

            {loading ? (
              <div className="text-center py-8">Cargando pedidos...</div>
            ) : pedidos.length === 0 ? (
              <div className="bg-white p-8 rounded-xl text-center border border-gray-100">
                <p className="text-gray-500">Aún no has realizado ningún pedido.</p>
              </div>
            ) : (
              <div className="space-y-4">
                {pedidos.map((pedido) => (
                  <div key={pedido.id} className="bg-white p-6 rounded-xl shadow-sm border border-gray-100 hover:shadow-md transition-shadow">
                    <div className="flex flex-col sm:flex-row justify-between sm:items-center gap-4 mb-4 pb-4 border-b border-gray-50">
                      <div>
                        <span className="text-sm text-gray-400">Pedido #{pedido.id}</span>
                        <p className="font-bold text-lg">
                          {new Date(pedido.fechaPedido).toLocaleDateString()}
                        </p>
                      </div>
                      <div className={`px-3 py-1 rounded-full text-sm font-bold flex items-center gap-2 w-fit ${getStatusColor(pedido.estado)}`}>
                        {getStatusIcon(pedido.estado)} {pedido.estado}
                      </div>
                    </div>

                    <div className="space-y-2 mb-4">
                      {pedido.items.map((item) => (
                        <div key={item.id} className="flex justify-between text-sm text-gray-600">
                          <span>{item.cantidad}x {item.nombreProducto}</span>
                          <span>${item.subtotal.toFixed(2)}</span>
                        </div>
                      ))}
                    </div>

                    <div className="flex justify-between items-center pt-2">
                      <span className="font-bold text-gray-400 text-sm">Total</span>
                      <span className="font-bold text-xl text-patisserie-dark">${pedido.total.toFixed(2)}</span>
                    </div>
                  </div>
                ))}
              </div>
            )}
          </div>

        </div>
      </div>
    </div>
  );
};

export default Perfil;