import { createContext, useContext, useState, useEffect, type ReactNode } from 'react';
import { cartService, type AddToCartRequest } from '../services/cartService';
import type { Carrito } from '../types';
import toast from 'react-hot-toast';
import { useAuth } from './AuthContext';

interface CartContextType {
  carrito: Carrito | null;
  totalItems: number;
  cartTotal: number;
  isLoading: boolean;
  addToCart: (productoId: number, cantidad?: number) => Promise<void>;
  updateCartItem: (itemId: number, cantidad: number) => Promise<void>;
  removeFromCart: (itemId: number) => Promise<void>;
  clearCart: () => Promise<void>;
}

const CartContext = createContext<CartContextType | undefined>(undefined);

export const CartProvider = ({ children }: { children: ReactNode }) => {
  const [carrito, setCarrito] = useState<Carrito | null>(null);
  const [isLoading, setIsLoading] = useState(false);
  const { isAuthenticated } = useAuth();

  // Cargar carrito al iniciar o al loguearse
  useEffect(() => {
    if (isAuthenticated) {
      loadCart();
    } else {
      setCarrito(null);
    }
  }, [isAuthenticated]);

  const loadCart = async () => {
    try {
      // El servicio ahora retorna directamente el Carrito mapeado
      const cartData = await cartService.getCart();
      // Solo actualizamos si hay items en el carrito
      if (cartData && cartData.items && cartData.items.length > 0) {
        setCarrito(cartData);
      } else {
        // Carrito vacío - inicializamos con estructura vacía
        setCarrito({
          id: cartData?.id || 0,
          usuarioId: cartData?.usuarioId || 0,
          items: [],
          total: 0,
          totalItems: 0
        });
      }
    } catch (error) {
      console.error('Error cargando carrito:', error);
      // Inicializamos con carrito vacío en caso de error
      setCarrito(null);
    }
  };

  // Calculamos totales
  const totalItems = carrito?.items?.reduce((acc, item) => acc + item.cantidad, 0) || 0;
  const cartTotal = carrito?.total || 0;

  // 1. Agregar al carrito
  const addToCart = async (productoId: number, cantidad: number = 1) => {
    if (!isAuthenticated) {
      toast.error('Debes iniciar sesión para comprar');
      return;
    }
    
    setIsLoading(true);
    try {
      const request: AddToCartRequest = { productoId, cantidad };
      // El servicio retorna directamente el Carrito mapeado
      const updatedCart = await cartService.addToCart(request);
      
      toast.success('Agregado al carrito 🛒');
      setCarrito(updatedCart);
    } catch (error) {
      console.error(error);
      toast.error('Error al agregar producto');
    } finally {
      setIsLoading(false);
    }
  };

  // 2. Actualizar cantidad
  const updateCartItem = async (itemId: number, cantidad: number) => {
    if (cantidad <= 0) {
      await removeFromCart(itemId);
      return;
    }
    
    setIsLoading(true);
    try {
      const updatedCart = await cartService.updateCartItem(itemId, { cantidad });
      setCarrito(updatedCart);
    } catch (error) {
      console.error(error);
      toast.error('Error al actualizar cantidad');
    } finally {
      setIsLoading(false);
    }
  };

  // 3. Eliminar ítem
  const removeFromCart = async (itemId: number) => {
    setIsLoading(true);
    try {
      await cartService.removeFromCart(itemId);
      toast.success('Producto eliminado');
      // Recargamos el carrito para mantener consistencia
      await loadCart();
    } catch (error) {
      console.error(error);
      toast.error('Error al eliminar producto');
    } finally {
      setIsLoading(false);
    }
  };

  // 4. Vaciar carrito completo
  const clearCart = async () => {
    setIsLoading(true);
    try {
      await cartService.clearCart();
      // Inicializamos con carrito vacío
      setCarrito({
        id: 0,
        usuarioId: 0,
        items: [],
        total: 0,
        totalItems: 0
      });
      toast.success('Carrito vaciado');
    } catch (error) {
      console.error(error);
      toast.error('Error al vaciar el carrito');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <CartContext.Provider value={{
      carrito,
      totalItems,
      cartTotal,
      isLoading,
      addToCart,
      updateCartItem,
      removeFromCart,
      clearCart
    }}>
      {children}
    </CartContext.Provider>
  );
};

export const useCart = () => {
  const context = useContext(CartContext);
  if (context === undefined) {
    throw new Error('useCart debe usarse dentro de un CartProvider');
  }
  return context;
};
