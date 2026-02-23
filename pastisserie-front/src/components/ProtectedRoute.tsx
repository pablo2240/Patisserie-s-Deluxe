import type { ReactNode } from 'react';
import { Navigate, Outlet, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import type { UserRole } from '../context/AuthContext';

interface ProtectedRouteProps {
  /** Roles permitidos. Si no se especifica, solo requiere autenticación */
  allowedRoles?: UserRole[];
  /** Redirigir a esta ruta si no tiene acceso (default: /login) */
  redirectTo?: string;
  /** Contenido hijo del componente */
  children?: ReactNode;
}

const ProtectedRoute = ({ allowedRoles, redirectTo = '/login', children }: ProtectedRouteProps) => {
  const { isAuthenticated, isLoading, hasRole, isAdmin } = useAuth();
  const location = useLocation();

  // Mostrar loading mientras se verifica la autenticación
  if (isLoading) {
    return (
      <div className="min-h-screen flex items-center justify-center bg-gray-50">
        <div className="text-center">
          <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-[#7D2121] mx-auto mb-4"></div>
          <p className="text-gray-500">Verificando sesión...</p>
        </div>
      </div>
    );
  }

  // Verificar autenticación básica
  if (!isAuthenticated) {
    return <Navigate to="/login" state={{ from: location }} replace />;
  }

  // Si hay roles específicos permitidos, verificar
  if (allowedRoles && allowedRoles.length > 0) {
    if (!hasRole(allowedRoles)) {
      // El usuario está autenticado pero no tiene el rol requerido
      // Redirigir al dashboard o página de acceso denegado
      console.warn(`Acceso denegado. Roles requeridos: ${allowedRoles.join(', ')}`);
      
      // Redirigir según el rol del usuario
      if (isAdmin) {
        return <Navigate to="/admin" replace />;
      }
      return <Navigate to="/" replace />;
    }
  }

  // Si hay children, renderizarlos; si no, renderizar Outlet
  return children ? <>{children}</> : <Outlet />;
};

export default ProtectedRoute;
