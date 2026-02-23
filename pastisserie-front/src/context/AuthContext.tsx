import { createContext, useContext, useState, useEffect, ReactNode } from 'react';
import { type User } from '../types';
import { authService, type LoginRequest, type RegisterRequest } from '../services/authService';
import toast from 'react-hot-toast';

// ============================================
// TIPOS Y CONSTANTES DE ROLES
// ============================================

export type UserRole = 'Administrador' | 'Cliente' | 'Domiciliario';

export const ROLES = {
  ADMIN: 'Administrador',
  CLIENT: 'Cliente',
  DELIVERY: 'Domiciliario'
} as const;

interface AuthContextType {
  user: User | null;
  token: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  isAdmin: boolean;
  isClient: boolean;
  isDeliveryPerson: boolean;
  login: (data: LoginRequest) => Promise<void>;
  register: (data: RegisterRequest) => Promise<void>;
  logout: () => void;
  hasRole: (roles: UserRole | UserRole[]) => boolean;
}

const AuthContext = createContext<AuthContextType | undefined>(undefined);

// ============================================
// FUNCIONES AUXILIARES PARA JWT
// ============================================

/**
 * Decodifica un token JWT sin necesidad de librerías externas
 */
const decodeJWT = (token: string): Record<string, unknown> => {
  try {
    const base64Url = token.split('.')[1];
    if (!base64Url) return {};
    
    const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
    const jsonPayload = decodeURIComponent(
      window.atob(base64)
        .split('')
        .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
        .join('')
    );
    
    return JSON.parse(jsonPayload);
  } catch (error) {
    console.error("Error al decodificar token:", error);
    return {};
  }
};

/**
 * Normaliza el nombre del rol a los valores válidos del sistema
 * Maneja variaciones como "Admin", "Administrator", etc.
 */
const normalizeRole = (role: string): UserRole | null => {
  if (!role) return null;
  
  const normalizedRole = role.trim().toLowerCase();
  
  // Mapeo de variaciones de nombres de rol
  const roleMappings: Record<string, UserRole> = {
    // Administrador
    'administrador': ROLES.ADMIN,
    'admin': ROLES.ADMIN,
    'administrator': ROLES.ADMIN,
    'root': ROLES.ADMIN,
    // Cliente
    'cliente': ROLES.CLIENT,
    'client': ROLES.CLIENT,
    'customer': ROLES.CLIENT,
    'user': ROLES.CLIENT,
    // Domiciliario
    'domiciliario': ROLES.DELIVERY,
    'delivery': ROLES.DELIVERY,
    'deliveryperson': ROLES.DELIVERY,
    'repartidor': ROLES.DELIVERY
  };
  
  return roleMappings[normalizedRole] || null;
};

/**
 * Extrae el rol del token JWT de manera robusta
 * Maneja múltiples formatos de claims que puede usar .NET
 */
const getRoleFromToken = (token: string): UserRole => {
  try {
    const payload = decodeJWT(token);
    
    // Intentar múltiples ubicaciones donde .NET puede guardar el rol
    const roleClaimKeys = [
      "http://schemas.microsoft.com/ws/2008/06/identity/claims/role",
      "role",
      "Role",
      "roles",
      "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/role"
    ];
    
    for (const key of roleClaimKeys) {
      const value = payload[key];
      
      if (value) {
        // Si es un array, tomar el primer elemento
        const roleValue = Array.isArray(value) ? value[0] : value;
        
        // Normalizar el rol encontrado
        const normalizedRole = normalizeRole(String(roleValue));
        if (normalizedRole) {
          return normalizedRole;
        }
      }
    }
    
    // Si no encuentra rol, verificar si hay otros claims de identidad
    const nameIdentifier = payload["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"];
    if (!nameIdentifier) {
      console.warn("Token sin información de rol, usando rol por defecto: Cliente");
    }
    
    return ROLES.CLIENT;
  } catch (error) {
    console.error("Error al extraer rol del token:", error);
    return ROLES.CLIENT;
  }
};

/**
 * Verifica si un token ha expirado
 */
const isTokenExpired = (token: string): boolean => {
  try {
    const payload = decodeJWT(token);
    const exp = payload["exp"];
    
    if (!exp) return false; // Si no tiene exp, considerar válido
    
    const expirationDate = new Date(Number(exp) * 1000);
    return expirationDate <= new Date();
  } catch {
    return true; // Si no se puede verificar, considerar expirado
  }
};

export const AuthProvider = ({ children }: { children: ReactNode }) => {
  const [user, setUser] = useState<User | null>(null);
  const [token, setToken] = useState<string | null>(null);
  const [isAuthenticated, setIsAuthenticated] = useState(false);
  const [isLoading, setIsLoading] = useState(true);
  const [currentRole, setCurrentRole] = useState<UserRole>(ROLES.CLIENT);

  // 1. CARGAR SESIÓN
  useEffect(() => {
    const checkAuth = () => {
      try {
        const storedToken = localStorage.getItem('token');
        const storedUser = localStorage.getItem('user');

        if (storedToken && storedUser) {
          // Verificar si el token ha expirado
          if (isTokenExpired(storedToken)) {
            console.warn("Token expirado, limpiando sesión");
            localStorage.clear();
            setIsLoading(false);
            return;
          }
          
          setToken(storedToken);
          const userData = JSON.parse(storedUser);
          
          // RE-VERIFICAR ROL DESDE EL TOKEN GUARDADO (Por seguridad)
          const realRole = getRoleFromToken(storedToken);
          userData.rol = realRole; 
          setCurrentRole(realRole);
          
          setUser(userData);
          setIsAuthenticated(true);
        }
      } catch (error) {
        console.error("Error al cargar sesión:", error);
        localStorage.clear();
      } finally {
        setIsLoading(false);
      }
    };
    checkAuth();
  }, []);

  // 2. HELPER PARA VERIFICAR ROLES
  const hasRole = (roles: UserRole | UserRole[]): boolean => {
    if (!isAuthenticated || !currentRole) return false;
    
    const rolesToCheck = Array.isArray(roles) ? roles : [roles];
    return rolesToCheck.includes(currentRole);
  };

  // Propiedades derivadas del rol
  const isAdmin = hasRole(ROLES.ADMIN);
  const isClient = hasRole(ROLES.CLIENT);
  const isDeliveryPerson = hasRole(ROLES.DELIVERY);

  // 3. LOGIN ROBUSTO
  const login = async (data: LoginRequest) => {
    setIsLoading(true);
    try {
      const response = await authService.login(data);
      const res = response as any;
      const exito = res.success || res.succeeded || res.Success;

      if (exito) {
        const responseData = res.data || res;
        const tokenRecibido = responseData.token || responseData.Token || responseData.jwt;

        if (!tokenRecibido) {
            toast.error(" recibido.");
            returnError: Token no;
        }

        // Extraemos el rol real del token
        const rolReal = getRoleFromToken(tokenRecibido);
        console.log("🕵️ ROL DETECTADO EN TOKEN:", rolReal);
        
        setCurrentRole(rolReal);

        // Guardamos Token
        setToken(tokenRecibido);
        localStorage.setItem('token', tokenRecibido);

        // Creamos objeto usuario con el ROL CORRECTO
        const userData: User = {
            id: responseData.id || responseData.Id || 0,
            nombre: responseData.nombre || responseData.Nombre || responseData.user?.nombre || 'Usuario',
            email: responseData.email || responseData.Email || data.email,
            rol: rolReal
        };

        setUser(userData);
        localStorage.setItem('user', JSON.stringify(userData));
        
        setIsAuthenticated(true);
        
        // Mensaje personalizado según el rol
        const rolMensaje = rolReal === ROLES.ADMIN ? 'Administrador' : 
                          rolReal === ROLES.DELIVERY ? 'Repartidor' : '';
        toast.success(`Bienvenido ${rolMensaje} ${userData.nombre}`);
      } else {
        toast.error(res.message || 'Credenciales incorrectas');
      }
    } catch (error) {
      console.error(error);
      toast.error('Error de conexión');
    } finally {
      setIsLoading(false);
    }
  };

  const register = async (data: RegisterRequest) => {
    setIsLoading(true);
    try {
      const response = await authService.register(data);
      const res = response as any;
      if (res.succeeded || res.success) {
        toast.success('Cuenta creada. Inicia sesión.');
      } else {
        toast.error(res.message || 'Error al registrarse');
      }
    } catch (error) {
      toast.error('Error en el registro');
    } finally {
      setIsLoading(false);
    }
  };

  const logout = () => {
    localStorage.clear();
    setUser(null);
    setToken(null);
    setCurrentRole(ROLES.CLIENT);
    setIsAuthenticated(false);
    toast.success('Sesión cerrada');
    window.location.href = '/login';
  };

  return (
    <AuthContext.Provider value={{ 
      user, 
      token, 
      isAuthenticated, 
      isLoading,
      isAdmin,
      isClient,
      isDeliveryPerson,
      login, 
      register, 
      logout,
      hasRole 
    }}>
      {children}
    </AuthContext.Provider>
  );
};

export const useAuth = () => {
  const context = useContext(AuthContext);
  if (context === undefined) throw new Error('useAuth debe usarse dentro de un AuthProvider');
  return context;
};

/**
 * Hook para verificar roles específicos
 * Uso: const canAccess = useRole(['Administrador', 'Cliente']);
 */
export const useRole = (allowedRoles: UserRole | UserRole[]) => {
  const { hasRole, isAuthenticated, isLoading } = useAuth();
  
  return {
    canAccess: !isLoading && isAuthenticated && hasRole(allowedRoles),
    isLoading
  };
};
