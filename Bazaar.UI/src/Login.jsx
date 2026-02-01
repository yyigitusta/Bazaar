import { useState } from "react";
import axios from "axios";
import { useNavigate, Link } from "react-router-dom";

const BASE_URL = "https://localhost:32769"; 

function Login() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const navigate = useNavigate();

  const handleLogin = async (e) => {
    e.preventDefault();
    try {
      // Backend'deki DTO değişikliğine göre burayı username veya email bırak
      const response = await axios.post(`${BASE_URL}/api/Auth/Login`, {
        email: email, 
        password: password,
      });

      localStorage.setItem("token", response.data.token);
      navigate("/");
      
    } catch (error) {
      alert("Giriş başarısız. Bilgileri kontrol et.");
    }
  };

  return (
    <div className="min-h-screen bg-gray-50 flex flex-col justify-center items-center p-6">
      <div className="w-full max-w-md bg-white rounded-3xl shadow-2xl overflow-hidden">
        
        <div className="bg-indigo-600 p-8 text-center">
            <h2 className="text-3xl font-bold text-white mb-2">Hoşgeldin!</h2>
            <p className="text-indigo-200">Hesabına giriş yap ve alışverişe başla.</p>
        </div>

        <form onSubmit={handleLogin} className="p-8">
          <div className="mb-5">
            <label className="block text-gray-700 text-sm font-bold mb-2">Email Adresi</label>
            <input 
              type="email" 
              className="w-full bg-gray-50 text-gray-800 border border-gray-200 rounded-xl py-3 px-4 focus:outline-none focus:border-indigo-500 focus:bg-white transition"
              placeholder="ornek@mail.com"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />
          </div>
          
          <div className="mb-8">
            <label className="block text-gray-700 text-sm font-bold mb-2">Şifre</label>
            <input 
              type="password" 
              className="w-full bg-gray-50 text-gray-800 border border-gray-200 rounded-xl py-3 px-4 focus:outline-none focus:border-indigo-500 focus:bg-white transition"
              placeholder="••••••••"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />
          </div>
          
          <button className="w-full bg-indigo-600 text-white font-bold py-3 px-4 rounded-xl hover:bg-indigo-700 hover:shadow-lg transform transition hover:-translate-y-0.5">
            Giriş Yap
          </button>

          <div className="mt-6 text-center">
            <Link to="/" className="text-sm text-gray-500 hover:text-indigo-600">Ana Sayfaya Dön</Link>
          </div>
        </form>
      </div>
    </div>
  );
}

export default Login;