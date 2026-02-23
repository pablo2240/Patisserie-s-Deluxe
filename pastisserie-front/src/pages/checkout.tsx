import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useCart } from '../context/CartContext';
import { orderService } from '../services/orderService';
import { paymentService } from '../services/paymentService';
import toast from 'react-hot-toast';
import { FiCheckCircle, FiMapPin, FiPhone, FiCreditCard, FiShoppingBag } from 'react-icons/fi';

const Checkout = () => {
  const { carrito, totalItems, clearCart } = useCart();
  const navigate = useNavigate();
  const [loading, setLoading] = useState(false);
  const [paymentMethod, setPaymentMethod] = useState('MercadoPago');
  
  // Formulario simple
  const [formData, setFormData] = useState({
    direccion: '',
    ciudad: '',
    telefono: '',
    distanciaKm: 1,
    notas: ''
  });

  const total = carrito?.total || 0;

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    
    if (!carrito || carrito.items.length === 0) {
        toast.error("Tu carrito está vacío");
        return;
    }

    setLoading(true);
    try {
      // Unimos dirección y ciudad para enviar un solo string
      const direccionCompleta = `${formData.direccion}, ${formData.ciudad}`;

      // 1. Crear el pedido primero
      const order = await orderService.createOrder({
        direccion: direccionCompleta,
        telefono: formData.telefono,
        distanciaKm: formData.distanciaKm,
        notas: formData.notas,
        items: carrito.items.map(item => ({
          productoId: item.productoId,
          cantidad: item.cantidad
        }))
      });

      toast.success("¡Pedido creado! Ahora serás redirigido al pago.");

      // 2. Si选择了 MercadoPago, crear el pago y redirigir
      if (paymentMethod === 'MercadoPago') {
        const paymentResponse = await paymentService.createPayment({
          orderId: order.id,
          amount: Number(order.total),
          currency: 'COP',
          description: `Pago orden ${order.id}`
        });

        if (paymentResponse.success && paymentResponse.paymentUrl) {
          // 3. Redirigir a MercadoPago
          paymentService.redirectToPayment(paymentResponse.paymentUrl);
        } else {
          // Si no hay URL de pago, mostrar mensaje
          toast.success("Pedido creado. Te contactaremos para confirmar el pago.");
          await clearCart();
          navigate('/perfil');
        }
      } else {
        // Para otros métodos de pago, simplemente limpiar el carrito
        toast.success("¡Pedido realizado con éxito! Te contactaremos para confirmar la entrega.");
        await clearCart();
        navigate('/perfil');
      }

    } catch (error: any) {
      console.error(error);
      // Mostrar mensaje de error más específico
      const errorMessage = error?.response?.data?.Message || 
                          error?.message || 
                          "Error al procesar el pedido. Intenta nuevamente.";
      toast.error(errorMessage);
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement | HTMLTextAreaElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  if (totalItems === 0) {
      return (
        <div className="min-h-screen pt-32 text-center px-4">
          <div className="bg-white p-8 rounded-xl shadow-sm max-w-md mx-auto">
            <FiShoppingBag className="mx-auto text-6xl text-gray-300 mb-4" />
            <h2 className="text-2xl font-bold text-gray-800 mb-2">Tu carrito está vacío</h2>
            <p className="text-gray-600 mb-6">Agrega algunos productos deliciosos para continuar</p>
            <button 
              onClick={() => navigate('/catalogo')}
              className="bg-patisserie-red text-white px-6 py-3 rounded-lg font-bold hover:bg-red-800 transition-colors"
            >
              Ver Catálogo
            </button>
          </div>
        </div>
      );
  }

  return (
    <div className="min-h-screen bg-gray-50 pt-28 pb-12 px-4 animate-fade-in">
      <div className="container mx-auto max-w-4xl">
        <h1 className="text-3xl font-serif font-bold text-gray-900 mb-8 flex items-center gap-2">
            <FiCheckCircle className="text-patisserie-red" /> Finalizar Compra
        </h1>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-8">
            
            {/* FORMULARIO DE ENVÍO */}
            <div className="bg-white p-6 rounded-xl shadow-sm border border-gray-100 h-fit">
                <h2 className="text-xl font-bold mb-6 text-gray-800">Datos de Envío</h2>
                <form id="checkout-form" onSubmit={handleSubmit} className="space-y-4">
                    
                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Dirección de Entrega</label>
                        <div className="relative">
                            <FiMapPin className="absolute left-3 top-3 text-gray-400" />
                            <input 
                                type="text" 
                                name="direccion"
                                required
                                placeholder="Ej: Av. Siempre Viva 123"
                                className="w-full pl-10 p-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-patisserie-red/20 outline-none"
                                value={formData.direccion}
                                onChange={handleChange}
                            />
                        </div>
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Ciudad / Barrio</label>
                        <input 
                            type="text" 
                            name="ciudad"
                            required
                            placeholder="Ej: Chapinero, Bogotá"
                            className="w-full p-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-patisserie-red/20 outline-none"
                            value={formData.ciudad}
                            onChange={handleChange}
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Teléfono de Contacto</label>
                        <div className="relative">
                            <FiPhone className="absolute left-3 top-3 text-gray-400" />
                            <input 
                                type="tel" 
                                name="telefono"
                                required
                                placeholder="Para coordinar la entrega"
                                className="w-full pl-10 p-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-patisserie-red/20 outline-none"
                                value={formData.telefono}
                                onChange={handleChange}
                            />
                        </div>
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Notas adicionales</label>
                        <textarea 
                            name="notas"
                            placeholder="Instrucciones especiales de entrega..."
                            className="w-full p-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-patisserie-red/20 outline-none h-20 resize-none"
                            value={formData.notas}
                            onChange={handleChange}
                        />
                    </div>

                    <div>
                        <label className="block text-sm font-medium text-gray-700 mb-1">Método de Pago</label>
                        <div className="relative">
                            <FiCreditCard className="absolute left-3 top-3 text-gray-400" />
                            <select 
                                name="metodoPago"
                                className="w-full pl-10 p-2 border border-gray-300 rounded-lg focus:ring-2 focus:ring-patisserie-red/20 outline-none bg-white"
                                value={paymentMethod}
                                onChange={(e) => setPaymentMethod(e.target.value)}
                            >
                                <option value="MercadoPago">MercadoPago (Tarjeta, PSE, Efectivo)</option>
                                <option value="ContraEntrega">Pago contra entrega</option>
                            </select>
                        </div>
                    </div>

                </form>
            </div>

            {/* RESUMEN DEL PEDIDO */}
            <div className="bg-gray-100 p-6 rounded-xl h-fit">
                <h2 className="text-xl font-bold mb-6 text-gray-800">Resumen</h2>
                <div className="space-y-3 mb-6 max-h-60 overflow-y-auto pr-2">
                    {carrito?.items.map((item) => (
                        <div key={item.id} className="flex justify-between text-sm">
                            <span className="text-gray-600">{item.cantidad}x {item.nombreProducto}</span>
                            <span className="font-bold">${(item.precioUnitario * item.cantidad).toLocaleString('es-CO')}</span>
                        </div>
                    ))}
                </div>
                
                <div className="border-t border-gray-300 pt-4 mt-4">
                    <div className="flex justify-between items-center text-xl font-bold text-gray-900">
                        <span>Total a Pagar</span>
                        <span>${total.toLocaleString('es-CO')}</span>
                    </div>
                </div>

                <div className="bg-blue-50 p-3 rounded-lg mt-4">
                  <p className="text-xs text-blue-700">
                    {paymentMethod === 'MercadoPago' 
                      ? '⚡ Serás redirigido a MercadoPago para completar el pago de forma segura'
                      : '💵 Pagarás cuando recibas tu pedido en la dirección indicada'}
                  </p>
                </div>

                <button 
                    type="submit" 
                    form="checkout-form"
                    disabled={loading}
                    className="w-full mt-4 bg-patisserie-red text-white font-bold py-3 rounded-xl hover:bg-red-800 transition-all shadow-lg disabled:opacity-50 flex justify-center items-center gap-2"
                >
                    {loading ? (
                      <>Procesando...</>
                    ) : (
                      <>
                        {paymentMethod === 'MercadoPago' ? 'Pagar con MercadoPago' : 'Confirmar Pedido'}
                      </>
                    )}
                </button>
            </div>

        </div>
      </div>
    </div>
  );
};

export default Checkout;
