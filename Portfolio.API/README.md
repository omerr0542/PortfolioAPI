# Portfolio (Frontend + .NET API)

Modern, backend-ready kişisel portfolyo projesi.  
Frontend tarafı **mock service layer** ile çalışır; backend hazır olduğunda tek bir ayarla gerçek API’ye geçilir.

---

## ✨ Features

- **Frontend:** Modern UI (React/Next.js + Tailwind)  
- **Backend:** ASP.NET Core Web API (.NET 8)  
- **Mock → Real API switch:** Frontend’de sadece 1 dosya/flag değişerek gerçek API’ye geçiş  
- **DTO-first yaklaşım:** Frontend `types/*` ↔ Backend `Dtos/*` birebir eşleşecek şekilde tasarlandı  
- **Swagger/OpenAPI:** API endpoint’leri dokümante  

---

## 🧱 Architecture

Bu repo **“lightweight clean architecture”** mantığıyla düzenlenmiştir.

### Backend (Portfolio.Api)

    Portfolio.Api
    ├── Controllers        # HTTP endpoints
    ├── Application
    │   └── Dtos           # Response / Request DTOs (Frontend types ile uyumlu)
    ├── Domain
    │   └── Entities       # Core entities
    ├── Infrastructure
    │   └── Data           # EF Core DbContext / data access
    └── Program.cs

### Frontend – API Layer

Frontend tarafında **tek giriş noktası** vardır:

    frontend/
    └── services/
        └── api.ts

- `isMock = true` → Mock data kullanılır  
- `isMock = false` → Gerçek API çağrıları yapılır  

Amaç: Backend hazır olana kadar UI’ı tamamen izole tutmak.

---

## 🧩 API Contract (DTO Naming)

API sözleşmesi **DTO-first** yaklaşımla tasarlanmıştır.

| Backend (C#)     | Frontend (TypeScript) |
|------------------|------------------------|
| ProfileDto       | ProfileDto             |
| ProjectDto       | ProjectDto             |
| ExperienceDto    | ExperienceDto          |
| SkillDto         | SkillDto               |

Bu yapı API değişikliklerinde frontend–backend uyumunu korur.

---

## 🚀 Getting Started

### Backend (.NET 8)

    cd Portfolio.Api
    dotnet restore
    dotnet run

Swagger:

    https://localhost:5001/swagger

---

### Frontend

    cd frontend
    npm install
    npm run dev

---

## 🔁 Switching Mock to Real API

Frontend tarafında yalnızca **tek dosya** değiştirilir:

    // services/api.ts
    export const isMock = true; // false yapıldığında gerçek API kullanılır
    const API_URL = "https://localhost:5001/api";

---

## 🔐 CORS (Local Development)

Local development sırasında frontend portlarının backend tarafından izinli olması gerekir.

Örnek:
- `http://localhost:5173` (Vite)
- `http://localhost:3000` (Next.js)

---

## 🗺 Roadmap

- [ ] Profile endpoint  
- [ ] Projects endpoint  
- [ ] Experiences endpoint  
- [ ] Skills endpoint  
- [ ] EF Core + migrations  
- [ ] Admin panel (JWT Auth + CRUD)  
- [ ] Deployment (Docker / HTTPS)  

---

## 📄 License

MIT
