# Perpustakaan Mobile (Expo / React Native)

Aplikasi mobile untuk Sistem Manajemen Perpustakaan berbasis **Expo SDK 58**, **Expo Router**, dan **TypeScript** yang terhubung ke REST API backend `base_server`.

## ✨ Fitur Utama

### Pengunjung (Member)
- **Autentikasi**: Login, registrasi akun baru, dan persistensi sesi dengan `AsyncStorage`.
- **Katalog Buku**: Pencarian (debounce), filter kategori, pull-to-refresh, modal detail buku, dan peminjaman dengan catatan.
- **Pinjaman Saya**: Daftar buku yang sedang dipinjam, riwayat pengembalian, serta perhitungan estimasi denda keterlambatan (`Rp 1.000 / hari`).

### Administrator
- **Panel Buku (CRUD)**: Tambah, edit, cari, dan hapus data buku beserta stok & cover.
- **Panel Pinjaman**: Pantau semua transaksi, ringkasan statistik (total, dipinjam, terlambat, denda aktif), filter status, verifikasi pengembalian, dan **Export CSV** (unduh langsung di web, share sheet di Android/iOS).
- **Panel Anggota**: Daftar pengguna terdaftar dengan statistik, pencarian, dan filter peran (`Anggota` / `Admin`).

## 🚀 Cara Menjalankan

1. Pastikan backend `base_server` sudah aktif (default di port `3000`).
2. Masuk ke folder `PerpustakaanMobile` dan install dependencies:
   ```bash
   cd PerpustakaanMobile
   npm install
   ```
3. Salin `.env.example` menjadi `.env`, lalu sesuaikan `EXPO_PUBLIC_API_URL`:
   ```env
   # Web / iOS Simulator
   EXPO_PUBLIC_API_URL=http://localhost:3000/api

   # Android Emulator
   EXPO_PUBLIC_API_URL=http://10.0.2.2:3000/api

   # HP fisik (ganti dengan IP LAN komputer kamu)
   EXPO_PUBLIC_API_URL=http://192.168.1.10:3000/api
   ```
4. Jalankan Expo:
   ```bash
   npx expo start
   ```
   Atau langsung ke target tertentu: `npm run web`, `npm run android`, `npm run ios`.

## 🧪 Pemeriksaan Kode

```bash
npx tsc --noEmit
npx expo lint
```

## 📁 Struktur Penting

```text
src/
├── app/
│   ├── _layout.tsx        # Root layout & AuthProvider
│   ├── index.tsx          # Katalog & peminjaman buku
│   ├── borrowings.tsx     # Pinjaman saya & estimasi denda
│   ├── admin.tsx          # Panel Admin (Buku, Pinjaman, Anggota)
│   └── account.tsx        # Login, register, dan profil
├── components/
│   └── admin/             # AdminBooksSection, AdminBorrowingsSection, AdminMembersSection
├── context/AuthContext.tsx
├── services/api.ts        # Klien REST API backend
└── utils/fine.ts          # Helper kalkulasi denda & format Rupiah
```
