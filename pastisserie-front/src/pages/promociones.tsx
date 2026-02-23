import { Link } from 'react-router-dom';
import { FiTag, FiClock } from 'react-icons/fi';

const Promociones = () => {
  // Estos datos podrían venir del backend en el futuro
  const promos = [
    {
      id: 1,
      titulo: "Pack Desayuno",
      descripcion: "2 Croissants + 1 Café Americano",
      precioOriginal: 17500,
      precioOferta: 14900,
      imagen: "https://images.unsplash.com/photo-1504113882839-58e39d382ca3?auto=format&fit=crop&q=80&w=400",
      color: "bg-orange-50 border-orange-100",
      tag: "Desayuno"
    },
    {
      id: 2,
      titulo: "Merienda Dulce",
      descripcion: "Caja de 6 Donas Surtidas",
      precioOriginal: 15000,
      precioOferta: 12900,
      imagen: "https://images.unsplash.com/photo-1551024601-bec0273fb832?auto=format&fit=crop&q=80&w=400",
      color: "bg-pink-50 border-pink-100",
      tag: "Dulce"
    }
  ];

  return (
    <div className="pt-28 pb-12 min-h-screen animate-fade-in">
      <div className="container mx-auto px-4">
        <div className="text-center mb-12">
          <h1 className="text-4xl font-serif font-bold mb-4">Promociones Especiales</h1>
          <p className="text-gray-500">Aprovecha nuestras ofertas y combos por tiempo limitado.</p>
        </div>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-8 max-w-4xl mx-auto">
          {promos.map((promo) => (
            <div key={promo.id} className={`rounded-2xl p-6 border flex flex-col sm:flex-row gap-6 items-center shadow-sm hover:shadow-md transition-shadow ${promo.color}`}>
              <img 
                src={promo.imagen} 
                alt={promo.titulo} 
                className="w-full sm:w-40 h-40 object-cover rounded-xl shadow-sm"
              />
              
              <div className="flex-grow text-center sm:text-left">
                <span className="inline-block px-3 py-1 bg-white rounded-full text-xs font-bold text-gray-500 mb-2 shadow-sm uppercase tracking-wider">
                  <FiTag className="inline mr-1" /> {promo.tag}
                </span>
                
                <h3 className="text-2xl font-bold text-gray-800 mb-2">{promo.titulo}</h3>
                <p className="text-gray-600 text-sm mb-4">{promo.descripcion}</p>
                
                <div className="flex items-end justify-center sm:justify-start gap-3 mb-4">
                  <span className="text-3xl font-bold text-patisserie-red">${promo.precioOferta}</span>
                  <span className="text-lg text-gray-400 line-through decoration-red-500/50">${promo.precioOriginal}</span>
                </div>

                <Link 
                  to="/contacto" 
                  className="bg-patisserie-dark text-white px-6 py-2 rounded-lg font-bold text-sm hover:bg-gray-800 transition-colors inline-block"
                >
                  Pedir ahora
                </Link>
              </div>
            </div>
          ))}
        </div>

        {/* Banner inferior */}
        <div className="mt-16 bg-patisserie-red rounded-2xl p-8 text-center text-white relative overflow-hidden">
            <div className="relative z-10">
                <h2 className="text-2xl font-bold mb-2">¿Tienes un evento especial?</h2>
                <p className="mb-6 opacity-90">Cotiza mesas de dulces y pasteles personalizados con descuento por volumen.</p>
                <Link to="/contacto" className="bg-white text-patisserie-red px-8 py-3 rounded-lg font-bold hover:bg-gray-100 transition-colors inline-flex items-center gap-2">
                    <FiClock /> Cotizar Evento
                </Link>
            </div>
            {/* Círculos decorativos de fondo */}
            <div className="absolute top-0 left-0 w-64 h-64 bg-white/10 rounded-full -translate-x-1/2 -translate-y-1/2 blur-2xl"></div>
            <div className="absolute bottom-0 right-0 w-64 h-64 bg-white/10 rounded-full translate-x-1/2 translate-y-1/2 blur-2xl"></div>
        </div>

      </div>
    </div>
  );
};

export default Promociones;