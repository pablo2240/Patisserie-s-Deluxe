import React from 'react';
import { Link } from 'react-router-dom';
import { type Producto } from '../types';
import { useCart } from '../context/CartContext';
import { FiPlus } from 'react-icons/fi';

interface ProductCardProps {
  product: Producto;
}

const ProductCard: React.FC<ProductCardProps> = ({ product }) => {
  const { addToCart } = useCart();

  // Formateador de moneda
  const formatPrice = (price: number) => {
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: 'USD'
    }).format(price);
  };

  return (
    <div className="bg-white rounded-lg shadow-sm hover:shadow-md transition-shadow duration-300 overflow-hidden flex flex-col h-full border border-gray-100 group">
      
      {/* Imagen (Ahora con Link) */}
      <Link to={`/productos/${product.id}`} className="h-48 overflow-hidden relative block">
        <img 
          src={product.imagenUrl || 'https://via.placeholder.com/300x200?text=Sin+Imagen'} 
          alt={product.nombre}
          className="w-full h-full object-cover transition-transform duration-500 group-hover:scale-110"
        />
        {/* Badge de categoría */}
        <span className="absolute top-2 left-2 bg-white/90 px-2 py-1 text-xs font-bold rounded uppercase tracking-wider text-gray-600 z-10">
            {product.categoria}
        </span>
        
        {/* Overlay al hacer hover (opcional, le da un toque pro) */}
        <div className="absolute inset-0 bg-black/0 group-hover:bg-black/5 transition-colors duration-300" />
      </Link>

      {/* Contenido */}
      <div className="p-4 flex flex-col flex-grow">
        {/* Título (Ahora con Link) */}
        <Link to={`/productos/${product.id}`}>
          <h3 className="font-bold text-lg mb-1 line-clamp-1 text-gray-800 hover:text-patisserie-red transition-colors">
            {product.nombre}
          </h3>
        </Link>
        
        {/* Descripción corta (Opcional, si el diseño lo permite) */}
        {product.descripcion && (
           <p className="text-sm text-gray-500 mb-3 line-clamp-2">{product.descripcion}</p>
        )}

        <div className="mt-auto pt-3">
          <p className="text-patisserie-red font-bold text-xl mb-3">
            {formatPrice(product.precio)}
          </p>
          
          <button 
            onClick={(e) => {
              e.preventDefault(); // Evita que el click dispare el Link del padre si hubiera
              addToCart(product.id);
            }}
            disabled={product.stock === 0}
            className="w-full bg-patisserie-red text-white py-2 rounded font-medium text-sm flex items-center justify-center gap-2 hover:bg-red-600 transition-colors active:scale-95 disabled:bg-gray-300 disabled:cursor-not-allowed"
          >
            <FiPlus /> {product.stock === 0 ? 'Agotado' : 'Agregar'}
          </button>
        </div>
      </div>
    </div>
  );
};

export default ProductCard;