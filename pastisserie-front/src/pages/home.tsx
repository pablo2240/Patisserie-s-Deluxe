import { useEffect, useState } from 'react';
import Hero from '../components/Hero';
import ProductCard from '../components/ProductCard';
import { productService } from '../services/productService';
import { reviewService, type Review } from '../services/reviewService'; // Importamos servicio y tipo
import { type Producto } from '../types'; 
import { FaStar } from 'react-icons/fa';

const Home = () => {
  const [featuredProducts, setFeaturedProducts] = useState<Producto[]>([]);
  const [featuredReviews, setFeaturedReviews] = useState<Review[]>([]); // Estado para reseñas
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const fetchData = async () => {
      try {
        // 1. Cargar Productos
        const prodResponse = await productService.getAll(); 
        if (prodResponse.succeeded) {
          setFeaturedProducts(prodResponse.data.slice(0, 3)); 
        }

        // 2. Cargar Reseñas Destacadas 
        const reviewsData = await reviewService.getFeatured();
        if (reviewsData && reviewsData.length > 0) {
            setFeaturedReviews(reviewsData.slice(0, 3)); // Tomamos solo 3
        }

      } catch (error) {
        console.error("Error cargando datos del home", error);
      } finally {
        setLoading(false);
      }
    };
    fetchData();
  }, []);

  return (
    <div className="animate-fade-in">
      <Hero />

      {/* Sección Productos Destacados */}
      <section className="py-16 container mx-auto px-4">
        <div className="text-center mb-12">
          <h2 className="text-3xl font-bold mb-2">Productos Destacados</h2>
          <p className="text-gray-500">Nuestras especialidades más populares</p>
        </div>

        {loading ? (
          <div className="text-center py-10">Cargando delicias...</div>
        ) : (
          <div className="grid grid-cols-1 md:grid-cols-3 gap-8">
            {featuredProducts.map((product) => (
              <ProductCard key={product.id} product={product} />
            ))}
          </div>
        )}
      </section>

      {/* Sección Testimonios */}
      <section className="py-16 bg-[#FFF8E1]">
        <div className="container mx-auto px-4">
          <div className="text-center mb-12">
            <h2 className="text-3xl font-bold mb-2">Lo que dicen nuestros clientes</h2>
            <p className="text-gray-500">Testimonios reales de clientes satisfechos</p>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            
            {/* LÓGICA HÍBRIDA: Si hay reseñas reales, las muestra. Si no, muestra las de ejemplo */}
            {featuredReviews.length > 0 ? (
                // --- RESEÑAS REALES (Desde Backend) ---
                featuredReviews.map((review) => (
                    <div key={review.id} className="bg-white p-6 rounded-lg shadow-sm">
                        <div className="flex text-yellow-400 mb-3">
                            {/* Renderizar estrellas dinámicamente */}
                            {[...Array(5)].map((_, i) => (
                                <FaStar key={i} className={i < review.calificacion ? "text-yellow-400" : "text-gray-300"} />
                            ))}
                        </div>
                        <p className="text-gray-600 text-sm mb-4 italic">"{review.comentario}"</p>
                        <div className="flex items-center gap-3">
                            <div className="w-10 h-10 bg-patisserie-red rounded-full flex items-center justify-center text-white font-bold text-xs uppercase">
                                {review.usuarioNombre ? review.usuarioNombre.substring(0, 2) : 'CL'}
                            </div>
                            <div>
                                <p className="font-bold text-sm">{review.usuarioNombre}</p>
                                <p className="text-xs text-gray-400">
                                    {new Date(review.fecha).toLocaleDateString()}
                                </p>
                            </div>
                        </div>
                    </div>
                ))
            ) : (
                // --- RESEÑAS DE EJEMPLO (Fallback visual si la DB está vacía) ---
                <>
                    <div className="bg-white p-6 rounded-lg shadow-sm">
                    <div className="flex text-yellow-400 mb-3"><FaStar/><FaStar/><FaStar/><FaStar/><FaStar/></div>
                    <p className="text-gray-600 text-sm mb-4 italic">"Los pasteles son simplemente increíbles. La calidad y el sabor superan todas mis expectativas."</p>
                    <div className="flex items-center gap-3">
                        <div className="w-10 h-10 bg-patisserie-red rounded-full flex items-center justify-center text-white font-bold text-xs">MG</div>
                        <div>
                        <p className="font-bold text-sm">María González</p>
                        <p className="text-xs text-gray-400">Cliente desde 2023</p>
                        </div>
                    </div>
                    </div>

                    <div className="bg-white p-6 rounded-lg shadow-sm">
                    <div className="flex text-yellow-400 mb-3"><FaStar/><FaStar/><FaStar/><FaStar/><FaStar/></div>
                    <p className="text-gray-600 text-sm mb-4 italic">"Perfectos para eventos especiales. Hemos pedido tortas para cumpleaños y siempre quedan espectaculares."</p>
                    <div className="flex items-center gap-3">
                        <div className="w-10 h-10 bg-patisserie-red rounded-full flex items-center justify-center text-white font-bold text-xs">CR</div>
                        <div>
                        <p className="font-bold text-sm">Carlos Rodríguez</p>
                        <p className="text-xs text-gray-400">Cliente desde 2021</p>
                        </div>
                    </div>
                    </div>

                    <div className="bg-white p-6 rounded-lg shadow-sm">
                    <div className="flex text-yellow-400 mb-3"><FaStar/><FaStar/><FaStar/><FaStar/><FaStar/></div>
                    <p className="text-gray-600 text-sm mb-4 italic">"Las galletas artesanales son mi debilidad. Cada vez que paso se nota el precio, resistir la textura es imposible."</p>
                    <div className="flex items-center gap-3">
                        <div className="w-10 h-10 bg-patisserie-red rounded-full flex items-center justify-center text-white font-bold text-xs">AS</div>
                        <div>
                        <p className="font-bold text-sm">Ana Silva</p>
                        <p className="text-xs text-gray-400">Cliente desde 2023</p>
                        </div>
                    </div>
                    </div>
                </>
            )}

          </div>
        </div>
      </section>

      {/* Sección Historia */}
      <section className="py-16 container mx-auto px-4">
        <div className="flex flex-col md:flex-row items-center gap-12">
          <div className="md:w-1/2">
            <h2 className="text-3xl font-bold mb-6">Nuestra Historia</h2>
            <p className="text-gray-600 mb-4 leading-relaxed">
              Desde 1995, Patisserie Deluxe ha sido sinónimo de excelencia en repostería artesanal.
              Comenzamos como un pequeño negocio familiar con la misión de crear productos únicos y deliciosos.
            </p>
            <p className="text-gray-600 mb-6 leading-relaxed">
              Hoy en día, seguimos comprometidos con la perfección, elaborando cada producto con técnicas artesanales para ofrecerte una experiencia gastronómica única.
            </p>
            <button className="bg-patisserie-red text-white py-2 px-6 rounded hover:bg-red-700 transition-colors">
              Visítanos
            </button>
          </div>
          <div className="md:w-1/2 grid grid-cols-2 gap-4">
             <img src="https://images.unsplash.com/photo-1556910103-1c02745a30bf?auto=format&fit=crop&q=80&w=400" alt="Vitrina" className="rounded-lg shadow-md" />
             <img src="https://images.unsplash.com/photo-1612203985729-70726954388c?auto=format&fit=crop&q=80&w=400" alt="Donas" className="rounded-lg shadow-md mt-8" />
          </div>
        </div>
      </section>
    </div>
  );
};

export default Home;