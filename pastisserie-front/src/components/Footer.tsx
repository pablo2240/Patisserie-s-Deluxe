import { FaFacebookF, FaInstagram, FaWhatsapp } from 'react-icons/fa';

const Footer = () => {
  return (
    <footer className="bg-patisserie-red text-white pt-12 pb-6">
      <div className="container mx-auto px-4 grid grid-cols-1 md:grid-cols-3 gap-8">
        
        {/* Columna 1: Contacto */}
        <div>
          <h3 className="font-bold text-lg mb-4">Información de Contacto</h3>
          <ul className="space-y-3 text-sm opacity-90">
            <li className="flex items-start gap-2">
              <span>📍</span>
              <span>Av. Principal 123, Centro<br/>Ciudad, País</span>
            </li>
            <li className="flex items-center gap-2">
              <span>📞</span>
              <span>+1 (555) 123-4567</span>
            </li>
            <li className="flex items-start gap-2">
              <span>🕒</span>
              <span>
                Lun - Vie: 8:00 AM - 8:00 PM<br/>
                Sáb - Dom: 7:00 AM - 6:00 PM
              </span>
            </li>
          </ul>
        </div>

        {/* Columna 2: Sobre Nosotros */}
        <div>
          <h3 className="font-bold text-lg mb-4">Sobre Patisseries Deluxe</h3>
          <p className="text-sm opacity-90 leading-relaxed">
            Desde 1995, creamos con pasión productos artesanales únicos. 
            Utilizamos ingredientes premium y técnicas francesas tradicionales 
            para crear pasteles, postres y galletas que deleitan tus sentidos.
          </p>
        </div>

        {/* Columna 3: Síguenos */}
        <div>
          <h3 className="font-bold text-lg mb-4">Síguenos</h3>
          <div className="flex space-x-4 mb-4">
            <a href="#" className="bg-white/20 p-2 rounded-full hover:bg-white hover:text-patisserie-red transition-all">
              <FaFacebookF />
            </a>
            <a href="#" className="bg-white/20 p-2 rounded-full hover:bg-white hover:text-patisserie-red transition-all">
              <FaInstagram />
            </a>
            <a href="#" className="bg-white/20 p-2 rounded-full hover:bg-white hover:text-patisserie-red transition-all">
              <FaWhatsapp />
            </a>
          </div>
          <p className="text-xs opacity-75">¡Comparte tus fotos usando #PatisseriesDeluxe!</p>
        </div>
      </div>

      <div className="container mx-auto px-4 mt-12 pt-6 border-t border-white/20 text-center text-xs opacity-75">
        <p>&copy; {new Date().getFullYear()} Patisseries Deluxe. Todos los derechos reservados.</p>
      </div>
    </footer>
  );
};

export default Footer;