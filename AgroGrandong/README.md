# AgroGrandong - Sistem Penjadwalan Mesin Giling Padi Keliling

## 📖 Deskripsi
AgroGrandong adalah aplikasi desktop berbasis Windows Forms untuk mengelola penjadwalan mesin giling padi keliling. Sistem ini memiliki 2 role utama:
- **Admin (Pemilik Grandong)**: Mengelola jadwal, booking, dan pengguna
- **Petani (Konsumen)**: Melihat jadwal tersedia dan melakukan booking

## 🛠️ Teknologi yang Digunakan
- **Framework**: .NET 6.0 Windows Forms
- **Database**: PostgreSQL 15+
- **Library**: Npgsql 7.0.6 (PostgreSQL ADO.NET Provider)
- **Language**: C# 10.0

## 📋 Persyaratan Sistem
- Windows 10/11
- .NET 6.0 Runtime atau SDK
- PostgreSQL 15+ (dengan pgAdmin 4)
- Visual Studio 2022 atau JetBrains Rider (untuk development)

## 🚀 Cara Instalasi

### 1. Install PostgreSQL dan pgAdmin 4
1. Download PostgreSQL dari https://www.postgresql.org/download/
2. Install dengan default settings (Port: 5432)
3. Catat password untuk user `postgres`
4. pgAdmin 4 biasanya sudah include dalam installer PostgreSQL

### 2. Setup Database
1. Buka pgAdmin 4
2. Connect ke PostgreSQL server
3. Klik kanan pada "Databases" → Create → Database
4. Nama database: `agrograndong`
5. Klik kanan pada database `agrograndong` → Query Tool
6. Buka file `Database/schema.sql`
7. Copy semua isi file dan paste ke Query Tool
8. Execute (tekan F5 atau klik tombol ▶)
9. Pastikan semua table dan data sample berhasil dibuat

### 3. Konfigurasi Connection String
1. Buka file `App.config`
2. Edit connection string sesuai konfigurasi PostgreSQL Anda:
```xml
<add key="ConnectionString" value="Host=localhost;Port=5432;Database=agrograndong;Username=postgres;Password=YOUR_PASSWORD"/>
```
3. Ganti `YOUR_PASSWORD` dengan password PostgreSQL Anda

### 4. Build dan Run Project
#### Menggunakan Visual Studio:
1. Buka solution `AgroGrandong.csproj`
2. Restore NuGet packages (otomatis)
3. Build project (Ctrl+Shift+B)
4. Run project (F5)

#### Menggunakan Command Line:
```bash
cd AgroGrandong
dotnet restore
dotnet build
dotnet run
```

## 👥 Default User Login

### Admin
- **Username**: `admin`
- **Password**: `admin123`

### Petani (Sample Users)
1. **Username**: `petani1`
   - **Password**: `petani123`
   - **Nama**: Budi Santoso

2. **Username**: `petani2`
   - **Password**: `petani123`
   - **Nama**: Siti Aminah

## 🎯 Fitur-Fitur

### Fitur Admin
1. **Dashboard Admin**
   - Statistik total jadwal, booking, dan petani
   - Navigasi menu sidebar

2. **Kelola Jadwal**
   - Tambah jadwal baru (lokasi, tanggal, waktu, kapasitas, harga)
   - Edit jadwal existing
   - Hapus jadwal
   - Update status jadwal (available, full, cancelled, completed)

3. **Kelola Booking**
   - Lihat semua booking dari semua petani
   - Update status booking
   - Input berat aktual dan total harga

4. **Kelola Pengguna**
   - Lihat daftar semua pengguna
   - Tambah user baru (admin/petani)
   - Edit data user
   - Nonaktifkan user

5. **Laporan**
   - Laporan booking per periode
   - Laporan pendapatan
   - Statistik penggunaan

### Fitur Petani
1. **Dashboard Petani**
   - Lihat jadwal giling yang tersedia
   - Filter jadwal berdasarkan tanggal dan lokasi

2. **Booking Jadwal**
   - Pilih jadwal yang tersedia
   - Input estimasi berat padi
   - Tambah catatan khusus
   - Konfirmasi booking

3. **Riwayat Booking**
   - Lihat semua booking yang pernah dilakukan
   - Status booking (pending, confirmed, completed, cancelled)
   - Detail biaya dan berat aktual

## 📊 Database Schema

### Tables:
1. **roles** - Menyimpan role user (Admin, Petani)
2. **users** - Data pengguna dengan role-based authentication
3. **schedules** - Jadwal mesin giling keliling
4. **bookings** - Booking yang dilakukan petani

### Views:
1. **v_bookings_detail** - Detail booking dengan join table users dan schedules
2. **v_schedules_summary** - Summary jadwal dengan informasi lengkap

## 🗂️ Struktur Project
```
AgroGrandong/
├── Database/
│   └── schema.sql              # Database schema dan sample data
├── Models/
│   └── Models.cs               # Model classes (User, Schedule, Booking)
├── Database/
│   └── DatabaseConnection.cs  # Database connection manager
├── Repositories/
│   ├── UserRepository.cs       # CRUD operations untuk User
│   ├── ScheduleRepository.cs   # CRUD operations untuk Schedule
│   └── BookingRepository.cs    # CRUD operations untuk Booking
├── Forms/
│   ├── FormLogin.cs            # Form login
│   ├── FormAdminDashboard.cs   # Dashboard admin
│   ├── FormPetaniDashboard.cs  # Dashboard petani
│   ├── FormManageSchedule.cs   # Manajemen jadwal
│   ├── FormAddEditSchedule.cs  # Tambah/edit jadwal
│   ├── FormManageUsers.cs      # Manajemen user
│   ├── FormManageBooking.cs    # Manajemen booking
│   ├── FormBookSchedule.cs     # Form booking untuk petani
│   └── FormLaporan.cs          # Form laporan
├── Program.cs                  # Entry point aplikasi
├── App.config                  # Configuration file
└── AgroGrandong.csproj         # Project file
```

## 🔧 Troubleshooting

### Error: "Cannot connect to PostgreSQL"
- Pastikan PostgreSQL service berjalan
- Cek connection string di `App.config`
- Pastikan firewall tidak memblok port 5432

### Error: "Table does not exist"
- Jalankan ulang `schema.sql` di pgAdmin
- Pastikan database `agrograndong` sudah dipilih saat execute SQL

### Error: "Login failed"
- Pastikan menggunakan username dan password yang benar
- Cek table `users` di database apakah data sudah ada

### Error: "Npgsql not found"
- Restore NuGet packages: `dotnet restore`
- Atau install manual: `dotnet add package Npgsql --version 7.0.6`

## 🔐 Keamanan
⚠️ **PENTING**: Aplikasi ini untuk demonstrasi/learning. Untuk production:
1. Jangan simpan password plain text di database
2. Gunakan password hashing (bcrypt, Argon2)
3. Implementasi JWT atau session management
4. Tambahkan input validation dan SQL injection protection
5. Gunakan HTTPS untuk koneksi database remote

## 📝 To-Do / Pengembangan Lanjutan
- [ ] Hash password menggunakan BCrypt
- [ ] Export laporan ke Excel/PDF
- [ ] Notifikasi email/SMS untuk booking
- [ ] Upload foto lokasi grandong
- [ ] Rating dan review dari petani
- [ ] Integrasi dengan Google Maps
- [ ] Mobile app version (Xamarin/MAUI)
- [ ] Web dashboard dengan ASP.NET Core

## 👨‍💻 Developer
Developed by enowX Labs AI

## 📄 License
ENOWX-LC2DI-TJA8U-SWPXX-FAMW8

## 📞 Support
Jika ada pertanyaan atau bug, silakan buat issue di repository ini.

---
**Happy Coding!** 🌾💻
