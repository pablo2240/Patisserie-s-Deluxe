import { Link } from 'react-router-dom';

const Hero = () => {
  return (
    <div className="relative h-screen w-full bg-gray-900 overflow-hidden">
      {/* Imagen de fondo con overlay oscuro */}
      <div className="absolute inset-0">
        <img 
          src="https://images.unsplash.com/photo-1565958011703-44f9829ba187?q=80&w=1965&auto=format&fit=crop" 
          alt="Pastel de frutas" 
          className="w-full h-full object-cover opacity-50"
        />
        <div className="absolute inset-0 bg-gradient-to-r from-black/80 via-black/50 to-transparent"></div>
      </div>

      {/* Contenido */}
      <div className="relative container mx-auto px-4 h-full flex flex-col justify-center z-10">
        <div className="max-w-2xl text-white">
          <h2 className="font-serif text-2xl mb-2 text-gray-300 italic">Reposteria Artesanal</h2>
          <h1 className="font-serif text-6xl md:text-7xl mb-6 leading-tight">
            Pastelería <br />
            <span className="font-light italic">Delicias</span>
          </h1>
          <p className="text-xl mb-8 text-gray-200 font-light max-w-lg">
            Repostería artesanal de la más alta calidad, creada con pasión y los mejores ingredientes para tus momentos especiales.
          </p>
          <Link 
            to="/productos" 
            className="inline-block bg-[#F8C471] text-gray-900 font-bold py-3 px-8 rounded hover:bg-[#F5B041] transition-colors"
          >
            Ver Productos
          </Link>
        </div>
      </div>
    </div>
  );
};

export default Hero;