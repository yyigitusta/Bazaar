import { Link, useNavigate } from "react-router-dom";

function Navbar() {
  const navigate = useNavigate();
  const token = localStorage.getItem("token");

  const handleLogout = () => {
    localStorage.removeItem("token");
    navigate("/login");
  };

  return (
    <nav className="sticky top-0 z-50 w-full bg-white/80 backdrop-blur-md border-b border-gray-100 shadow-sm">
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <div className="flex justify-between items-center h-16">
          {/* Logo */}
          <Link to="/" className="flex items-center gap-2">
            <div className="w-8 h-8 bg-indigo-600 rounded-lg flex items-center justify-center text-white font-bold text-xl">
              B
            </div>
            <span className="text-xl font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
              Bazaar
            </span>
          </Link>

          {/* Menü */}
          <div className="flex items-center gap-4">
            <Link to="/basket" className="relative group">
              <span className="p-2 rounded-full hover:bg-gray-100 transition flex items-center gap-2 text-gray-700 font-medium">
                🛒 Sepetim
              </span>
            </Link>

            {token ? (
              <button 
                onClick={handleLogout} 
                className="bg-gray-900 text-white px-5 py-2 rounded-full text-sm font-medium hover:bg-gray-800 transition shadow-lg shadow-gray-200">
                Çıkış Yap
              </button>
            ) : (
              <Link 
                to="/login" 
                className="bg-indigo-600 text-white px-5 py-2 rounded-full text-sm font-medium hover:bg-indigo-700 transition shadow-lg shadow-indigo-200">
                Giriş Yap
              </Link>
            )}
          </div>
        </div>
      </div>
    </nav>
  );
}

export default Navbar;