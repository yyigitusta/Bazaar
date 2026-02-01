import { useState, useEffect } from "react";
import axios from "axios";
import { useNavigate } from "react-router-dom";

const BASE_URL = "https://localhost:32769"; // Port numaranı kontrol et!

function Basket() {
  const [basket, setBasket] = useState(null);
  const navigate = useNavigate();

  useEffect(() => {
    const token = localStorage.getItem("token");
    if (!token) { navigate("/login"); return; }

    // Sepeti Getir
    axios.get(`${BASE_URL}/api/Basket`, {
      headers: { Authorization: `Bearer ${token}` }
    })
    .then(res => setBasket(res.data))
    .catch(err => console.log(err));
  }, []);

  const handleCheckout = async () => {
    const token = localStorage.getItem("token");
    try {
      await axios.post(`${BASE_URL}/api/Order/checkout`, {}, {
        headers: { Authorization: `Bearer ${token}` }
      });
      alert("Siparişiniz alındı! Teşekkürler");
      setBasket(null); // Sepeti boşalt
      navigate("/");
    } catch (error) {
      alert("Sipariş oluşturulamadı.");
    }
  };

  if (!basket || !basket.items) return <div className="p-10">Sepetiniz boş...</div>;

  return (
    <div className="p-10 bg-gray-100 min-h-screen">
      <h1 className="text-3xl font-bold mb-6">🛒 Sepetim</h1>
      
      <div className="bg-white p-6 rounded shadow-md">
        {basket.items.map(item => (
          <div key={item.id} className="flex justify-between border-b py-4">
            <div>
              <h2 className="text-xl font-bold">{item.productName}</h2>
              <p className="text-gray-500">{item.quantity} adet</p>
            </div>
            <div className="text-xl font-bold text-green-600">
               {(item.price * item.quantity)} ₺
            </div>
          </div>
        ))}

        <div className="mt-6 flex justify-between items-center pt-4 border-t">
          <span className="text-2xl font-bold">Toplam: {basket.totalPrice} ₺</span>
          <button 
            onClick={handleCheckout}
            className="bg-green-600 text-white px-6 py-3 rounded hover:bg-green-700 font-bold">
            Satın Al 💳
          </button>
        </div>
      </div>
    </div>
  );
}

export default Basket;