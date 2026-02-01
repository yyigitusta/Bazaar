import { useState, useEffect } from 'react'
import axios from 'axios'
import { BrowserRouter, Routes, Route } from 'react-router-dom'
import Login from './Login'
import Basket from './basket'
import Navbar from './components/Navbar' // Yeni Navbar'ı çektik

const BASE_URL = "https://localhost:32769"; // Portu kontrol et!

function Home() {
  const [products, setProducts] = useState([]);

  useEffect(() => {
    axios.get(`${BASE_URL}/api/Product`)
      .then(res => setProducts(res.data))
      .catch(err => console.error(err));
  }, []);

  const addToBasket = async (productId) => {
    const token = localStorage.getItem("token");
    if (!token) { alert("Önce giriş yapmalısın reis!"); return; }

    try {
        await axios.post(`${BASE_URL}/api/Basket/add-item?productId=${productId}&quantity=1`, {}, {
            headers: { Authorization: `Bearer ${token}` }
        });
        alert("Ürün sepete uçtu!");
    } catch (error) {
        alert("Bir hata oldu.");
    }
  };

  return (
    <div className="min-h-screen bg-gray-50">
      <Navbar />

      {/* Hero Banner Section */}
      <div className="bg-indigo-600 py-20 px-6 text-center text-white mb-10 shadow-xl">
        <h1 className="text-5xl font-extrabold mb-4 tracking-tight">Teknolojinin Kalbi Burada.</h1>
        <p className="text-lg text-indigo-100 mb-8 max-w-2xl mx-auto">En yeni ürünler, en iyi fiyatlar ve ışık hızında teslimat garantisiyle.</p>
        <button className="bg-white text-indigo-600 px-8 py-3 rounded-full font-bold hover:shadow-lg transform hover:-translate-y-1 transition">
          Alışverişe Başla
        </button>
      </div>

      {/* Ürün Listesi */}
      <div className="max-w-7xl mx-auto px-4 pb-20">
        <h2 className="text-2xl font-bold text-gray-800 mb-6 border-l-4 border-indigo-500 pl-4">Öne Çıkan Ürünler</h2>
        
        <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-4 gap-8">
          {products.map(product => (
            <div key={product.id} className="group bg-white rounded-2xl shadow-sm hover:shadow-xl transition-all duration-300 border border-gray-100 overflow-hidden flex flex-col">
              
              {/* Resim Alanı */}
              <div className="relative h-64 bg-gray-100 overflow-hidden">
                <img 
                  src={`${BASE_URL}${product.imageUrl}`} 
                  alt={product.name} 
                  className="w-full h-full object-cover group-hover:scale-110 transition-transform duration-500"
                  onError={(e) => { e.target.src = "https://images.unsplash.com/photo-1550009158-9ebf69173e03?auto=format&fit=crop&w=500&q=60" }} 
                />
                <div className="absolute top-3 right-3 bg-white/90 backdrop-blur text-xs font-bold px-2 py-1 rounded-lg shadow-sm">
                  YENİ
                </div>
              </div>

              {/* Bilgi Alanı */}
              <div className="p-5 flex flex-col flex-grow">
                <h3 className="text-lg font-bold text-gray-900 mb-1">{product.name}</h3>
                <p className="text-gray-500 text-sm mb-4 line-clamp-2">{product.description}</p>
                
                <div className="mt-auto flex items-center justify-between">
                  <span className="text-2xl font-bold text-indigo-600">{product.price.toLocaleString('tr-TR')} ₺</span>
                  <button 
                    onClick={() => addToBasket(product.id)}
                    className="bg-gray-900 text-white w-10 h-10 rounded-full flex items-center justify-center hover:bg-indigo-600 hover:scale-110 transition-all shadow-lg">
                    <svg xmlns="http://www.w3.org/2000/svg" className="h-5 w-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
                    </svg>
                  </button>
                </div>
              </div>
            </div>
          ))}
        </div>
      </div>
    </div>
  )
}

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        <Route path="/login" element={<Login />} />
        <Route path="/basket" element={<Basket />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App