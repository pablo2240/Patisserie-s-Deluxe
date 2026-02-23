import { Routes, Route } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext';
import { CartProvider } from './context/CartContext';
import { ROLES } from './context/AuthContext';

// --- Páginas Públicas ---
import Home from './pages/home';
import Catalogo from './pages/catalogo';
import ProductDetail from './pages/productDetail';
import Promociones from './pages/promociones';
import Contacto from './pages/contacto';
import Login from './pages/login';
import Register from './pages/register';
import Carrito from './pages/carrito';

// --- Páginas Protegidas (Cliente) ---
import Checkout from './pages/checkout'; 
import Perfil from './pages/perfil';

// --- Layouts y Componentes ---
import Layout from './components/Layout';
import ProtectedRoute from './components/ProtectedRoute';

// --- Páginas de Administración ---
import AdminLayout from './layouts/AdminLayout';
import Dashboard from './pages/admin/dashboard';
import ProductosAdmin from './pages/admin/productosAdmin';
import AdminOrders from './pages/admin/adminOrders'; 

function App() {
  return (
    <AuthProvider>
      <CartProvider>
        <Routes>
          
          {/* =========================================
              RUTAS DE LA TIENDA (CLIENTE)
             ========================================= */}
          <Route path="/" element={<Layout />}>
            {/* Rutas Públicas */}
            <Route index element={<Home />} />
            <Route path="productos" element={<Catalogo />} />
            <Route path="productos/:id" element={<ProductDetail />} />
            <Route path="promociones" element={<Promociones />} />
            <Route path="contacto" element={<Contacto />} />
            <Route path="login" element={<Login />} />
            <Route path="registro" element={<Register />} />
            <Route path="carrito" element={<Carrito />} />
            
            {/* Rutas Protegidas (Requieren Login) */}
            <Route element={<ProtectedRoute allowedRoles={[ROLES.CLIENT, ROLES.ADMIN, ROLES.DELIVERY]}>}>
              <Route path="checkout" element={<Checkout />} />
              <Route path="perfil" element={<Perfil />} />
            </Route>
          </Route>

          {/* =========================================
              RUTAS DE ADMINISTRADOR
             ========================================= */}
          {/* 
            Protegemos las rutas de admin con ProtectedRoute 
            usando allowedRoles para verificar que sea administrador 
          */}
          <Route element={<ProtectedRoute allowedRoles={[ROLES.ADMIN]} redirectTo="/">}>
            <Route path="/admin" element={<AdminLayout />}>
              <Route index element={<Dashboard />} />
              <Route path="productos" element={<ProductosAdmin />} />
              <Route path="pedidos" element={<AdminOrders />} />
              {/* Rutas futuras de admin */}
              {/* 
              <Route path="categorias" element={<CategoriasAdmin />} />
              <Route path="usuarios" element={<UsuariosAdmin />} />
              <Route path="promociones" element={<PromocionesAdmin />} />
              */}
            </Route>
          </Route>

          {/* =========================================
              RUTAS DE ACCESO DENEGADO
             ========================================= */}
          <Route path="/access-denied" element={
            <div className="min-h-screen flex items-center justify-center bg-gray-50">
              <div className="text-center">
                <h1 className="text-4xl font-bold text-red-600 mb-4">403</h1>
                <p className="text-gray-600 mb-4">No tienes acceso a esta página</p>
                <a href="/" className="text-[#7D2121] hover:underline">Volver al inicio</a>
              </div>
            </div>
          } />

          {/* =========================================
              RUTA 404
             ========================================= */}
          <Route path="*" element={
            <div className="min-h-screen flex items-center justify-center bg-gray-50">
              <div className="text-center">
                <h1 className="text-4xl font-bold text-gray-800 mb-4">404</h1>
                <p className="text-gray-600 mb-4">Página no encontrada</p>
                <a href="/" className="text-[#7D2121] hover:underline">Volver al inicio</a>
              </div>
            </div>
          } />

        </Routes>
      </CartProvider>
    </AuthProvider>
  );
}

export default App;
