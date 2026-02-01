# 🔥 Bazaar- E-ticaret Uygulaması

Modern, full-stack bir e-ticaret uygulaması. Kullanıcıların ürünleri inceleyebileceği, sepete ekleyebileceği ve sipariş verebileceği; Adminlerin ise ürün ve görsel yönetimi yapabileceği kapsamlı bir sistem.


## 🚀 Özellikler

- **Kimlik Doğrulama (Auth):** JWT (JSON Web Token) tabanlı güvenli Giriş/Kayıt sistemi.
- **Yetkilendirme:** Admin ve User rolleri. (Admin ürün ekleyebilir, User sipariş verebilir).
- **Ürün Yönetimi:**
  - Resim Yükleme (Local Storage).
  - Kategori ve Fiyatlandırma.
- **Sepet Sistemi:** Veritabanı tabanlı kalıcı sepet yönetimi.
- **Sipariş Sistemi:** Sepeti onaylayıp siparişe dönüştürme.
- **Modern Arayüz:** React + Vite + Tailwind CSS v4 ile geliştirilmiş responsive tasarım.
- **Altyapı:** Docker üzerinde PostgreSQL veritabanı.

---

## 🛠️ Teknolojiler

### Backend (.NET 8.0)
- **Framework:** ASP.NET Core Web API
- **ORM:** Entity Framework Core
- **Database:** PostgreSQL (Docker Container)
- **Auth:** JWT Bearer Authentication
- **Docs:** Swagger UI

### Frontend (React)
- **Build Tool:** Vite
- **Styling:** Tailwind CSS (v4)
- **State/HTTP:** Axios, React Router DOM
