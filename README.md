# 🚀 VELORA PRIME | AI-Powered Hybrid E-Commerce Platform

![Velora Prime Banner](https://via.placeholder.com/1200x400/09090b/dc2626?text=VELORA+PRIME+HYBRID+ARCHITECTURE)
Velora Prime; modern yazılım mimarilerini bir araya getiren, **.NET Core** ve **Node.js** mikroservislerinin **PostgreSQL** ve **MongoDB** ile hibrit bir şekilde çalıştığı yeni nesil bir e-ticaret platformudur.

Proje, **"Polyglot Persistence"** (Çoklu Veri Saklama) prensibiyle tasarlanmış olup, yapısal verileri (Sipariş/Ürün) ilişkisel veritabanında, log ve kullanıcı oturumlarını NoSQL veritabanında tutmaktadır.

## 🏗️ Mimari Yapı (Architecture)

Bu proje **Monolitik** ve **Mikroservis** yaklaşımlarını hibrit olarak kullanır:

* **🟢 Core Backend (.NET 8.0):** Ana iş mantığı, ürün listeleme, sipariş yönetimi ve MVC arayüzü.
* **🟡 Auth Microservice (Node.js & Express):** Kullanıcı kimlik doğrulama (JWT), kayıt ve giriş işlemleri.
* **🔵 Data Layer (PostgreSQL):** Ürünler, Kategoriler ve Siparişler (İlişkisel Veri).
* **🔴 Data Layer (MongoDB):** Kullanıcılar, Sistem Logları ve Alışveriş Sepeti (NoSQL & Yüksek Hız).
* **🟣 AI Layer (Python - *Geliştirme Aşamasında*):** Yorum analizi ve NLP işlemleri için.

## 🛠️ Teknolojiler (Tech Stack)

### Backend
* **C# / .NET 8.0 (ASP.NET Core MVC)**
* **Node.js (Express.js)** - *Auth Service*
* **Entity Framework Core** - *ORM*
* **Mongoose** - *MongoDB ODM*

### Database
* **PostgreSQL** (Relational Data)
* **MongoDB** (Log & User Data)

### Frontend & UI
* **Razor Views**
* **Bootstrap 5**
* **Custom Cyberpunk/Neon CSS Theme**
* **SweetAlert2**

## 🌟 Özellikler (Key Features)

- [x] **Hibrit Kimlik Doğrulama:** .NET üzerinden Node.js servisine istek atılarak güvenli giriş/kayıt (JWT).
- [x] **Dinamik Sepet Yönetimi:** MongoDB üzerinde tutulan hızlı sepet yapısı.
- [x] **Sipariş Takibi:** PostgreSQL üzerinde ilişkisel sipariş geçmişi ve detayları.
- [x] **Gelişmiş Loglama:** Sistem hareketlerinin MongoDB'ye asenkron loglanması.
- [x] **Cyberpunk UI:** Modern, karanlık mod ve neon efektli özel tasarım.
- [ ] **Admin Paneli:** Ürün ve Sipariş yönetimi (*Geliştirme sürüyor*).
- [ ] **AI Destekli Yorum Analizi:** NLP ile yorumların duygu analizi (*Yakında*).

## 📸 Ekran Görüntüleri (Screenshots)

### 🔐 Giriş ve Kayıt (Auth Module)
<div align="center">
  <img src="https://via.placeholder.com/400x300/111/dc2626?text=Login+Screen" width="45%">
  <img src="https://via.placeholder.com/400x300/111/dc2626?text=Register+Screen" width="45%">
</div>

### 🛒 Sepet ve Siparişler
<div align="center">
  <img src="https://via.placeholder.com/800x400/111/dc2626?text=Cart+and+Orders" width="90%">
</div>

## ⚙️ Kurulum (Installation)

Projeyi yerel makinenizde çalıştırmak için aşağıdaki adımları izleyin.

### 1. Gereksinimler
* .NET 8.0 SDK
* Node.js (v18+)
* PostgreSQL
* MongoDB

### 2. Projeyi Klonlayın
```bash
git clone [https://github.com/KULLANICI_ADIN/VeloraPrime.git](https://github.com/KULLANICI_ADIN/VeloraPrime.git)
cd VeloraPrime