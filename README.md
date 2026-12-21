# Sistem Manajemen Perpustakaan - Project UTS

Aplikasi web fullstack untuk sistem perpustakaan dan peminjaman buku berbasis **React (Vite)** dan **Node.js (Express & SQLite3)**.

## 📁 Struktur Repositori

```text
UTS_Project/
├── base_server/               # Backend REST API (Express.js + SQLite)
│   ├── .env.example           # Contoh konfigurasi environment backend
│   ├── package.json
│   ├── server.js              # Entrypoint server
│   └── src/                   # Controllers, models, routes, database
├── Perpustakan-frontend/      # Frontend Web Client (React + Vite + TailwindCSS)
│   ├── .env.example           # Contoh konfigurasi environment frontend
│   ├── package.json
│   ├── vite.config.js
│   └── src/                   # Components, pages, context, services
└── PerpustakaanMobile/        # Mobile Client (Expo / React Native + TypeScript)
    ├── .env.example           # Contoh konfigurasi EXPO_PUBLIC_API_URL
    ├── package.json
    └── src/                   # Screens (Expo Router), components, context, services
```

---

## 🚀 Panduan Menjalankan Aplikasi

### 1. Menjalankan Backend (`base_server`)
1. Buka terminal dan masuk ke folder `base_server`:
   ```bash
   cd base_server
   ```
2. Install dependencies:
   ```bash
   npm install
   ```
3. Buat file `.env` (bisa salin dari `.env.example`):
   ```env
   PORT=3000
   JWT_SECRET=rahasia_jwt_kamu_uts_2026
   ```
4. Jalankan backend:
   ```bash
   npm run dev
   # atau
   npm start
   ```
   Server backend akan aktif di: `http://localhost:3000`

---

### 2. Menjalankan Frontend (`Perpustakan-frontend`)
1. Buka terminal baru dan masuk ke folder `Perpustakan-frontend`:
   ```bash
   cd Perpustakan-frontend
   ```
2. Install dependencies:
   ```bash
   npm install
   ```
3. Buat file `.env` (bisa salin dari `.env.example`):
   ```env
   VITE_API_BASE=http://localhost:3000/api
   ```
4. Jalankan aplikasi React:
   ```bash
   npm run dev
   ```
   Aplikasi frontend akan aktif di: `http://localhost:5173`

---

### 3. Menjalankan Aplikasi Mobile (`PerpustakaanMobile`)
1. Buka terminal baru dan masuk ke folder `PerpustakaanMobile`:
   ```bash
   cd PerpustakaanMobile
   ```
2. Install dependencies:
   ```bash
   npm install
   ```
3. Buat file `.env` dari `.env.example` dan sesuaikan `EXPO_PUBLIC_API_URL`:
   - Web / iOS Simulator: `http://localhost:3000/api`
   - Android Emulator: `http://10.0.2.2:3000/api`
   - HP fisik: `http://<IP_LAN_KOMPUTER>:3000/api`
4. Jalankan Expo:
   ```bash
   npx expo start
   ```
   Panduan lebih lengkap ada di [PerpustakaanMobile/README.md](PerpustakaanMobile/README.md).

---

## 🔑 Akun Demo (Default Seeding)
- **Akun Admin:**
  - Username: `admin`
  - Password: `adminpassword123`
- **Akun Member:**
  - Username: `melani`
  - Password: `melanipassword123`
