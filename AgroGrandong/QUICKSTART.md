# 🚀 Quick Start Guide - AgroGrandong

## Langkah Cepat untuk Menjalankan Aplikasi

### 1️⃣ Setup PostgreSQL (5 menit)
```bash
# Setelah install PostgreSQL, buka Command Prompt/Terminal
psql -U postgres

# Di psql prompt, jalankan:
CREATE DATABASE agrograndong;
\c agrograndong
\i C:/Users/Pongo/Downloads/AgroGrandong/Database/schema.sql
\q
```

**Atau via pgAdmin 4:**
1. Buka pgAdmin 4
2. Klik kanan "Databases" → Create → Database → Nama: `agrograndong`
3. Klik kanan database → Query Tool
4. File → Open → Pilih `schema.sql` → Execute (F5)

### 2️⃣ Edit Connection String
Buka `App.config` dan sesuaikan password:
```xml
<add key="ConnectionString" value="Host=localhost;Port=5432;Database=agrograndong;Username=postgres;Password=GANTI_INI"/>
```

### 3️⃣ Build dan Run
```bash
cd C:\Users\Pongo\Downloads\AgroGrandong
dotnet restore
dotnet build
dotnet run
```

### 4️⃣ Login
**Admin:**
- Username: `admin`
- Password: `admin123`

**Petani:**
- Username: `petani1`
- Password: `petani123`

---

## 📸 Screenshot Fitur

### Login Screen
```
┌─────────────────────────────────┐
│      AgroGrandong               │
│  Sistem Penjadwalan Mesin       │
│  Giling Padi Keliling           │
│                                 │
│  Username: [____________]       │
│  Password: [____________]       │
│                                 │
│         [   LOGIN   ]           │
└─────────────────────────────────┘
```

### Admin Dashboard
```
┌────────────────────────────────────────────────┐
│ Dashboard Admin - Administrator          [LOGOUT]│
├────────┬───────────────────────────────────────┤
│        │  ┌─────────┐  ┌─────────┐  ┌────────┐│
│ 📊 Dash│  │ Total   │  │ Total   │  │ Total  ││
│ 📅 Jdwl│  │ Jadwal  │  │ Booking │  │ Petani ││
│ 📋 Book│  │   10    │  │   25    │  │   15   ││
│ 👥 User│  └─────────┘  └─────────┘  └────────┘│
│ 📈 Lap │                                       │
└────────┴───────────────────────────────────────┘
```

### Petani Dashboard
```
┌─────────────────────────────────────────────────┐
│ Dashboard Petani                         [LOGOUT]│
├─────────────────────────────────────────────────┤
│  Jadwal Tersedia                                │
│  ┌──────────────────────────────────────────┐  │
│  │ Lokasi | Tanggal | Waktu | Harga | Slot  │  │
│  │ Desa A | 10 Jun  | 08:00 | Rp500 | 5/10  │  │
│  └──────────────────────────────────────────┘  │
│  [Booking Jadwal]                               │
│                                                 │
│  Booking Saya                                   │
│  ┌──────────────────────────────────────────┐  │
│  │ Tanggal | Estimasi | Total | Status       │  │
│  │ 08 Jun  | 100 kg   | Rp50k | confirmed    │  │
│  └──────────────────────────────────────────┘  │
└─────────────────────────────────────────────────┘
```

---

## ✅ Checklist Testing

### Test Admin Features:
- [ ] Login sebagai admin
- [ ] Lihat dashboard statistik
- [ ] Tambah jadwal baru
- [ ] Edit jadwal existing
- [ ] Hapus jadwal
- [ ] Lihat daftar booking
- [ ] Update status booking
- [ ] Lihat daftar petani
- [ ] Logout

### Test Petani Features:
- [ ] Login sebagai petani
- [ ] Lihat jadwal tersedia
- [ ] Booking jadwal
- [ ] Lihat riwayat booking
- [ ] Logout

---

## 🐛 Common Issues

**Issue: "Connection refused" saat run aplikasi**
```
Solution:
1. Pastikan PostgreSQL service running
2. Windows: Services → postgresql-x64-15 → Start
3. Linux/Mac: sudo service postgresql start
```

**Issue: "Password authentication failed"**
```
Solution:
1. Pastikan password di App.config sesuai dengan password postgres
2. Test manual: psql -U postgres -d agrograndong
```

**Issue: "Table users does not exist"**
```
Solution:
1. Schema belum dijalankan
2. Buka pgAdmin → Query Tool → Run schema.sql
```

---

## 📦 File Structure Checklist
```
✅ AgroGrandong/
  ✅ Database/
    ✅ schema.sql
  ✅ Models/
    ✅ Models.cs
  ✅ Database/
    ✅ DatabaseConnection.cs
  ✅ Repositories/
    ✅ UserRepository.cs
    ✅ ScheduleRepository.cs
    ✅ BookingRepository.cs
  ✅ Forms/
    ✅ FormLogin.cs
    ✅ FormAdminDashboard.cs
    ✅ FormPetaniDashboard.cs
    ✅ FormManageSchedule.cs
    ✅ FormAddEditSchedule.cs
    ✅ FormManageUsers.cs
    ✅ FormManageBooking.cs
    ✅ FormBookSchedule.cs
    ✅ FormLaporan.cs
  ✅ Program.cs
  ✅ App.config
  ✅ AgroGrandong.csproj
  ✅ README.md
```

---

## 💡 Tips Development

1. **Debugging Database:**
```sql
-- Cek semua jadwal
SELECT * FROM schedules;

-- Cek semua booking
SELECT * FROM v_bookings_detail;

-- Reset booking count
UPDATE schedules SET current_booking = 0;
```

2. **Tambah User Baru via SQL:**
```sql
INSERT INTO users (username, password, full_name, phone, role_id)
VALUES ('petani3', 'petani123', 'Ahmad', '08123456789', 2);
```

3. **Reset Demo Data:**
```sql
-- Hapus semua booking
DELETE FROM bookings;

-- Reset counter jadwal
UPDATE schedules SET current_booking = 0, status = 'available';
```

---

Selamat mencoba! 🎉
