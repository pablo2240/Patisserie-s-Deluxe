import { useEffect, useState } from 'react';
import { FiEdit, FiTrash2, FiPlus, FiSearch, FiX, FiSave, FiImage } from 'react-icons/fi';
import toast from 'react-hot-toast';
import { type Producto } from '../../types';
import { productService } from '../../services/productService';

// Estado inicial del formulario
const initialFormState = {
  nombre: '',
  descripcion: '',
  precio: 0,
  stock: 0,
  categoriaId: 1,
  imagenUrl: '',
  activo: true
};

const ProductosAdmin = () => {
  const [productos, setProductos] = useState<Producto[]>([]);
  const [loading, setLoading] = useState(true);
  const [busqueda, setBusqueda] = useState('');
  
  // Estados del Modal
  const [showModal, setShowModal] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [currentId, setCurrentId] = useState<number | null>(null);
  const [formData, setFormData] = useState(initialFormState);

  useEffect(() => {
    fetchProductos();
  }, []);

  const fetchProductos = async () => {
    try {
      // Usar el servicio con el mapper para normalizar tipos
      const data = await productService.getAll();
      setProductos(data);
    } catch (error) {
      console.error(error);
      toast.error('Error al cargar productos');
    } finally {
      setLoading(false);
    }
  };

  // --- MANEJADORES DEL FORMULARIO ---
  
  const handleInputChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>) => {
    const { name, value, type } = e.target;
    // Manejo especial para checkboxes y números
    const finalValue = type === 'checkbox' ? (e.target as HTMLInputElement).checked : 
                       type === 'number' ? Number(value) : value;

    setFormData(prev => ({ ...prev, [name]: finalValue }));
  };

  const openNewModal = () => {
    setFormData(initialFormState);
    setIsEditing(false);
    setShowModal(true);
  };

  const openEditModal = (producto: Producto) => {
    setFormData({
      nombre: producto.nombre,
      descripcion: producto.descripcion || '',
      precio: producto.precio,
      stock: producto.stock,
      categoriaId: producto.categoriaId || 1,
      imagenUrl: producto.imagenUrl || '',
      activo: producto.activo
    });
    setCurrentId(producto.id);
    setIsEditing(true);
    setShowModal(true);
  };

  const handleSave = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      // El servicio se encarga de la conversión de tipos
      if (isEditing && currentId) {
        await productService.update(currentId, formData);
        toast.success('Producto actualizado correctamente');
      } else {
        await productService.create(formData as Omit<Producto, 'id'>);
        toast.success('Producto creado exitosamente');
      }
      setShowModal(false);
      fetchProductos();
    } catch (error) {
      console.error(error);
      toast.error('Error al guardar el producto');
    }
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm('¿Estás seguro de eliminar este producto?')) return;
    try {
      await productService.delete(id);
      toast.success('Producto eliminado');
      fetchProductos();
    } catch (error) {
      console.error(error);
      toast.error('No se pudo eliminar');
    }
  };

  const listaSegura = Array.isArray(productos) ? productos : [];
  const productosFiltrados = listaSegura.filter(p => 
    p.nombre?.toLowerCase().includes(busqueda.toLowerCase())
  );

  return (
    <div className="animate-fade-in p-2">
      {/* Cabecera */}
      <div className="flex flex-col md:flex-row justify-between items-center mb-6 gap-4">
        <div>
          <h1 className="text-2xl font-bold text-gray-800">Gestión de Productos</h1>
          <p className="text-gray-500">Crea, edita y administra tu inventario</p>
        </div>
        <button 
          onClick={openNewModal}
          className="bg-[#7D2121] text-white px-6 py-2 rounded-lg flex items-center gap-2 hover:bg-red-900 transition-colors shadow-md"
        >
          <FiPlus /> Nuevo Producto
        </button>
      </div>

      {/* Tabla */}
      <div className="bg-white rounded-xl shadow-sm border border-gray-100 overflow-hidden">
        <div className="p-4 border-b border-gray-100 flex items-center gap-2 bg-gray-50">
            <FiSearch className="text-gray-400" />
            <input 
                type="text" 
                placeholder="Buscar producto..." 
                className="bg-transparent outline-none text-sm w-full"
                value={busqueda}
                onChange={(e) => setBusqueda(e.target.value)}
            />
        </div>
        <div className="overflow-x-auto">
          <table className="w-full text-left text-sm text-gray-600">
            <thead className="bg-gray-100 text-gray-500 uppercase font-bold text-xs">
              <tr>
                <th className="px-6 py-4">Imagen</th>
                <th className="px-6 py-4">Nombre</th>
                <th className="px-6 py-4">Precio</th>
                <th className="px-6 py-4">Stock</th>
                <th className="px-6 py-4">Acciones</th>
              </tr>
            </thead>
            <tbody className="divide-y divide-gray-100">
              {loading ? (
                <tr><td colSpan={5} className="text-center py-8">Cargando...</td></tr>
              ) : productosFiltrados.map((prod) => (
                <tr key={prod.id} className="hover:bg-gray-50 transition-colors">
                  <td className="px-6 py-4">
                    <img src={prod.imagenUrl || 'https://via.placeholder.com/40'} alt="mini" className="w-10 h-10 rounded object-cover bg-gray-200" />
                  </td>
                  <td className="px-6 py-4 font-medium text-gray-800">{prod.nombre}</td>
                  <td className="px-6 py-4 font-bold text-[#7D2121]">${prod.precio}</td>
                  <td className="px-6 py-4">{prod.stock}</td>
                  <td className="px-6 py-4 flex gap-2">
                    <button onClick={() => openEditModal(prod)} className="p-2 text-blue-600 hover:bg-blue-50 rounded"><FiEdit /></button>
                    <button onClick={() => handleDelete(prod.id)} className="p-2 text-red-600 hover:bg-red-50 rounded"><FiTrash2 /></button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>

      {/* --- MODAL (FORMULARIO) --- */}
      {showModal && (
        <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4 backdrop-blur-sm animate-fade-in">
          <div className="bg-white rounded-xl shadow-2xl w-full max-w-lg overflow-hidden">
            
            {/* Header del Modal */}
            <div className="bg-[#7D2121] text-white px-6 py-4 flex justify-between items-center">
              <h2 className="text-lg font-bold">{isEditing ? 'Editar Producto' : 'Crear Nuevo Producto'}</h2>
              <button onClick={() => setShowModal(false)} className="hover:bg-white/20 p-1 rounded transition-colors"><FiX size={20} /></button>
            </div>

            {/* Formulario */}
            <form onSubmit={handleSave} className="p-6 space-y-4 max-h-[80vh] overflow-y-auto">
              
              <div>
                <label className="block text-sm font-bold text-gray-700 mb-1">Nombre del Producto</label>
                <input required name="nombre" value={formData.nombre} onChange={handleInputChange} className="w-full border border-gray-300 px-4 py-2 rounded-lg focus:ring-2 focus:ring-red-200 outline-none" placeholder="Ej. Croissant" />
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div>
                  <label className="block text-sm font-bold text-gray-700 mb-1">Precio ($)</label>
                  <input required type="number" step="0.01" name="precio" value={formData.precio} onChange={handleInputChange} className="w-full border border-gray-300 px-4 py-2 rounded-lg focus:ring-2 focus:ring-red-200 outline-none" />
                </div>
                <div>
                  <label className="block text-sm font-bold text-gray-700 mb-1">Stock</label>
                  <input required type="number" name="stock" value={formData.stock} onChange={handleInputChange} className="w-full border border-gray-300 px-4 py-2 rounded-lg focus:ring-2 focus:ring-red-200 outline-none" />
                </div>
              </div>

              <div>
                <label className="block text-sm font-bold text-gray-700 mb-1">Categoría</label>
                <select 
                  name="categoriaId" 
                  value={formData.categoriaId} 
                  onChange={handleInputChange} 
                  className="w-full border border-gray-300 px-4 py-2 rounded-lg focus:ring-2 focus:ring-red-200 outline-none"
                >
                  <option value={1}>General</option>
                  <option value={2}>Panadería</option>
                  <option value={3}>Dulces</option>
                  <option value={4}>Pasteles</option>
                  <option value={5}>Bebidas</option>
                </select>
              </div>

              <div>
                <label className="block text-sm font-bold text-gray-700 mb-1">URL de Imagen</label>
                <div className="flex gap-2">
                  <div className="relative w-full">
                    <FiImage className="absolute left-3 top-3 text-gray-400" />
                    <input name="imagenUrl" value={formData.imagenUrl} onChange={handleInputChange} className="w-full border border-gray-300 pl-10 pr-4 py-2 rounded-lg focus:ring-2 focus:ring-red-200 outline-none" placeholder="https://..." />
                  </div>
                </div>
                {formData.imagenUrl && (
                  <img src={formData.imagenUrl} alt="Preview" className="h-20 w-auto mt-2 rounded border p-1 object-cover" />
                )}
              </div>

              <div>
                <label className="block text-sm font-bold text-gray-700 mb-1">Descripción</label>
                <textarea name="descripcion" value={formData.descripcion} onChange={handleInputChange} className="w-full border border-gray-300 px-4 py-2 rounded-lg focus:ring-2 focus:ring-red-200 outline-none h-24 resize-none" placeholder="Detalles del producto..."></textarea>
              </div>

              <div className="pt-4 border-t border-gray-100 flex justify-end gap-3">
                <button type="button" onClick={() => setShowModal(false)} className="px-4 py-2 text-gray-600 hover:bg-gray-100 rounded-lg transition-colors">Cancelar</button>
                <button type="submit" className="bg-[#7D2121] text-white px-6 py-2 rounded-lg font-bold hover:bg-red-900 transition-colors flex items-center gap-2">
                  <FiSave /> Guardar
                </button>
              </div>

            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default ProductosAdmin;