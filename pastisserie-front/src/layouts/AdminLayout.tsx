import { useEffect } from 'react';
import { Outlet, Link, useNavigate, useLocation } from 'react-router-dom';
import { useAuth, ROLES } from '../context/AuthContext';
import { 
  FiGrid, FiBox, FiShoppingBag, FiTag, 
  FiUsers, FiSettings, FiLogOut, FiSearch, FiBell 
} from 'react-icons/fi';

const AdminLayout = () => {
  const { user, logout, isAdmin, isAuthenticated, isLoading } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  // Verificar que el usuario sea administrador
  useEffect(() => {
    if (!isLoading && (!isAuthenticated || !isAdmin)) {
      console.warn("Acceso denegado al panel de administración");
      navigate('/login', { state: { from: location } });
    }
  }, [isAuthenticated, isAdmin, isLoading, navigate, location]);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const isActive = (path: string) => location.pathname === path 
    ? "bg-white/10 text-white border-l-4 border-white" 
    : "text-white/70 hover:bg-white/5 hover:text-white";

  // Mostrar loading mientras se verifica
  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-gray-50">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-[#7D2121] mx-auto mb-4"></div>
          <p className="text-gray-500">Verificando acceso...</p>
        </div>
      </div>
    );
  }

  // Si no es admin, no mostrar el layout
  if (!isAdmin) {
    return null;
  }

  return (
    <div className="flex h-screen bg-gray-50 font-sans">
      
      {/* Sidebar - Color Vino */}
      <aside className="w-64 bg-[#7D2121] text-white flex flex-col shadow-xl">
        <div className="p-6 flex items-center gap-3">
            <div className="bg-[#EBCfa8] p-2 rounded-full text-[#7D2121]">
                <FiBox size={20} />
            </div>
            <div>
                <h1 className="font-serif font-bold text-lg leading-tight">Patisseries Deluxe</h1>
                <p className="text-xs text-white/60">Panel Admin</p>
            </div>
        </div>

        <nav className="flex-1 mt-6 px-4 space-y-2">
            <p className="text-xs text-white/40 uppercase font-bold px-4 mb-2">Menu</p>
            
            <Link to="/admin" className={`flex items-center gap-3 px-4 py-3 rounded-lg transition-all ${isActive('/admin')}`}>
                <FiGrid /> Dashboard
            </Link>
            <Link to="/admin/productos" className={`flex items-center gap-3 px-4 py-3 rounded-lg transition-all ${isActive('/admin/productos')}`}>
                <FiBox /> Productos
            </Link>
            <Link to="/admin/pedidos" className={`flex items-center gap-3 px-4 py-3 rounded-lg transition-all ${isActive('/admin/pedidos')}`}>
                <FiShoppingBag /> Pedidos
            </Link>
            <Link to="/admin/promociones" className={`flex items-center gap-3 px-4 py-3 rounded-lg transition-all ${isActive('/admin/promociones')}`}>
                <FiTag /> Promociones
            </Link>
            <Link to="/admin/usuarios" className={`flex items-center gap-3 px-4 py-3 rounded-lg transition-all ${isActive('/admin/usuarios')}`}>
                <FiUsers /> Usuarios
            </Link>
        </nav>

        <div className="p-4 border-t border-white/10">
            <Link to="/admin/configuracion" className="flex items-center gap-3 px-4 py-3 text-white/70 hover:text-white rounded-lg mb-2">
                <FiSettings /> Configuración
            </Link>
            <button onClick={handleLogout} className="flex items-center gap-3 px-4 py-3 text-white/70 hover:text-white hover:bg-white/10 w-full rounded-lg transition-all text-left">
                <FiLogOut /> Cerrar sesión
            </button>
        </div>
      </aside>

      {/* Main Content */}
      <main className="flex-1 overflow-y-auto">
        {/* Top Header */}
        <header className="bg-white h-16 shadow-sm flex items-center justify-between px-8 sticky top-0 z-10">
            {/* Search */}
            <div className="relative w-96">
                <FiSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
                <input 
                    type="text" 
                    placeholder="Buscar en el panel..." 
                    className="w-full pl-10 pr-4 py-2 bg-gray-100 rounded-full text-sm outline-none focus:ring-2 focus:ring-[#7D2121]/20"
                />
            </div>

            {/* User Profile */}
            <div className="flex items-center gap-4">
                <button className="relative p-2 text-gray-500 hover:bg-gray-100 rounded-full">
                    <FiBell size={20} />
                    <span className="absolute top-2 right-2 w-2 h-2 bg-red-500 rounded-full"></span>
                </button>
                <div className="flex items-center gap-3 pl-4 border-l">
                    <div className="text-right hidden md:block">
                        <p className="text-sm font-bold text-gray-800">{user?.nombre || 'Administrador'}</p>
                        <p className="text-xs text-gray-500">{ROLES.ADMIN}</p>
                    </div>
                    <div className="w-10 h-10 bg-[#7D2121] text-white rounded-full flex items-center justify-center font-bold">
                        {user?.nombre?.substring(0,2).toUpperCase() || 'AD'}
                    </div>
                </div>
            </div>
        </header>

        {/* Content Area */}
        <div className="p-8">
            <Outlet />
        </div>
      </main>
    </div>
  );
};

export default AdminLayout;
