import { useEffect, useState } from 'react';
import { FiFilter, FiSearch, FiShoppingCart } from 'react-icons/fi';
import { Link } from 'react-router-dom';
import { useCart } from '../context/CartContext';
import toast from 'react-hot-toast';
import { type Producto } from '../types';
import { productService } from '../services/productService';

const Catalogo = () => {
  const [productos, setProductos] = useState<Producto[]>([]);
  const [loading, setLoading] = useState(true);
  const [categoriaFiltro, setCategoriaFiltro] = useState('Todos');
  const [busqueda, setBusqueda] = useState('');
  
  const { addToCart } = useCart();

  useEffect(() => {
    fetchProductos();
  }, []);

  const fetchProductos = async () => {
    try {
      // Usar el servicio con el mapper para normalizar tipos
      const data = await productService.getAll();
      
      // El servicio ya retorna los datos normalizados, solo filtramos activos
      const productosValidos = data.filter((p: Producto) => p.activo !== false);
      
      setProductos(productosValidos);

    } catch (error) {
      console.error(error);
      toast.error('Error al cargar el catálogo');
    } finally {
      setLoading(false);
    }
  };

  // Lógica de filtrado en el cliente (Categoría y Búsqueda)
  const productosFiltrados = productos.filter(p => {
    const coincideCategoria = categoriaFiltro === 'Todos' || p.categoria === categoriaFiltro;
    const coincideBusqueda = p.nombre.toLowerCase().includes(busqueda.toLowerCase());
    return coincideCategoria && coincideBusqueda;
  });

  // Obtener categorías únicas para el menú de filtros
  const categorias = ['Todos', ...new Set(productos.map(p => p.categoria).filter(Boolean))];

  const handleAddToCart = async (e: React.MouseEvent, producto: Producto) => {
    e.preventDefault(); // Evita que el Link navegue al detalle
    if(producto.stock > 0) {
        await addToCart(producto.id, 1);
    } else {
        toast.error("Producto agotado");
    }
  };

  if (loading) return (
    <div className="min-h-screen pt-32 flex justify-center">
        <div className="animate-spin rounded-full h-12 w-12 border-t-2 border-b-2 border-patisserie-red"></div>
    </div>
  );

  return (
    <div className="min-h-screen bg-gray-50 pt-24 pb-12 animate-fade-in">
      <div className="container mx-auto px-4">
        
        {/* CABECERA */}
        <div className="text-center mb-12">
            <h1 className="text-4xl font-serif font-bold text-gray-900 mb-4">Nuestro Catálogo</h1>
            <p className="text-gray-600 max-w-2xl mx-auto">
                Explora nuestra selección de postres artesanales, hechos con pasión y los mejores ingredientes.
            </p>
        </div>

        {/* BARRA DE HERRAMIENTAS (Filtros y Búsqueda) */}
        <div className="bg-white p-4 rounded-xl shadow-sm mb-8 flex flex-col md:flex-row gap-4 justify-between items-center sticky top-24 z-10 border border-gray-100">
            
            {/* Categorías */}
            <div className="flex items-center gap-2 overflow-x-auto w-full md:w-auto pb-2 md:pb-0 no-scrollbar">
                <FiFilter className="text-gray-400 flex-shrink-0" />
                {categorias.map(cat => (
                    <button
                        key={cat}
                        onClick={() => setCategoriaFiltro(cat)}
                        className={`px-4 py-1.5 rounded-full text-sm font-medium transition-all whitespace-nowrap ${
                            categoriaFiltro === cat 
                            ? 'bg-patisserie-red text-white shadow-md' 
                            : 'bg-gray-100 text-gray-600 hover:bg-gray-200'
                        }`}
                    >
                        {cat}
                    </button>
                ))}
            </div>

            {/* Buscador */}
            <div className="relative w-full md:w-64">
                <FiSearch className="absolute left-3 top-1/2 -translate-y-1/2 text-gray-400" />
                <input 
                    type="text" 
                    placeholder="Buscar postre..." 
                    className="w-full pl-10 pr-4 py-2 bg-gray-50 border border-gray-200 rounded-lg focus:outline-none focus:ring-2 focus:ring-patisserie-red/20 transition-all"
                    value={busqueda}
                    onChange={(e) => setBusqueda(e.target.value)}
                />
            </div>
        </div>

        {/* GRID DE PRODUCTOS */}
        {productosFiltrados.length === 0 ? (
            <div className="text-center py-20">
                <p className="text-xl text-gray-500 font-medium">No encontramos productos con esos criterios 😔</p>
                <button 
                    onClick={() => { setCategoriaFiltro('Todos'); setBusqueda(''); }}
                    className="mt-4 text-patisserie-red font-bold hover:underline"
                >
                    Limpiar filtros
                </button>
            </div>
        ) : (
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-6">
                {productosFiltrados.map((producto) => (
                    <Link 
                        to={`/productos/${producto.id}`} 
                        key={producto.id} 
                        className="group bg-white rounded-xl shadow-sm hover:shadow-xl transition-all duration-300 overflow-hidden border border-gray-100 flex flex-col"
                    >
                        {/* Imagen */}
                        <div className="relative aspect-[4/3] overflow-hidden bg-gray-100">
                            <img 
                                src={producto.imagenUrl || 'https://via.placeholder.com/400x300?text=Sin+Imagen'} 
                                alt={producto.nombre} 
                                className="w-full h-full object-cover group-hover:scale-110 transition-transform duration-500"
                            />
                            {producto.stock === 0 && (
                                <div className="absolute inset-0 bg-white/60 backdrop-blur-sm flex items-center justify-center">
                                    <span className="bg-red-500 text-white px-3 py-1 rounded-full font-bold text-sm shadow-lg">AGOTADO</span>
                                </div>
                            )}
                        </div>

                        {/* Contenido */}
                        <div className="p-5 flex flex-col flex-1">
                            <span className="text-xs font-bold text-patisserie-red uppercase tracking-wide mb-1">
                                {producto.categoria || 'Pastelería'}
                            </span>
                            <h3 className="font-serif font-bold text-lg text-gray-900 mb-2 leading-tight group-hover:text-patisserie-red transition-colors">
                                {producto.nombre}
                            </h3>
                            <p className="text-gray-500 text-sm line-clamp-2 mb-4 flex-1">
                                {producto.descripcion}
                            </p>
                            
                            <div className="flex items-center justify-between mt-auto pt-4 border-t border-gray-50">
                                <span className="text-xl font-bold text-gray-900">
                                    ${producto.precio.toFixed(2)}
                                </span>
                                <button 
                                    onClick={(e) => handleAddToCart(e, producto)}
                                    disabled={producto.stock === 0}
                                    className="bg-gray-900 text-white p-2.5 rounded-lg hover:bg-patisserie-red transition-colors disabled:bg-gray-300 shadow-md group-hover:scale-105 active:scale-95"
                                    title="Agregar al carrito"
                                >
                                    <FiShoppingCart size={18} />
                                </button>
                            </div>
                        </div>
                    </Link>
                ))}
            </div>
        )}
      </div>
    </div>
  );
};

export default Catalogo;