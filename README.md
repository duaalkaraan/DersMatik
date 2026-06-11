# DERSMATİK — Web Tabanlı Ders Programı Yönetim Sistemi
### ASP.NET Core 8 MVC Admin Paneli

---

## Proje Özeti

DERSMATİK, üniversiteler için geliştirilmiş web tabanlı bir ders programı yönetim sistemidir. ASP.NET Core 8 MVC mimarisi, Entity Framework Core ve SQL Server (geliştirme ortamında SQLite) kullanılarak inşa edilmiştir.

---

## Teknoloji Yığını

| Katman | Teknoloji |
|---|---|
| Framework | ASP.NET Core 8 MVC |
| ORM | Entity Framework Core 8 |
| Veritabanı (Prod) | SQL Server (LocalDB / Azure SQL) |
| Veritabanı (Dev) | SQLite |
| Kimlik Doğrulama | Session tabanlı (BCrypt şifreleme) |
| UI | Özel CSS (Bootstrap bağımlılığı yok) |

---

## Modüller

| Modül | Açıklama |
|---|---|
| **Dashboard** | İstatistik kartları, bekleyen talepler, son duyurular, bölüm doluluk grafiği |
| **Ders Programı** | Haftalık çizelge görünümü, fakülte/bölüm/şube filtresi, ders saati ekleme/düzenleme/silme |
| **Ders Yönetimi** | Ders CRUD işlemleri, öğretim elemanı atama, durum takibi |
| **Derslikler** | Derslik CRUD, kapasite ve tür yönetimi, doluluk takibi |
| **Kullanıcılar** | Admin, Öğretim Elemanı ve Öğrenci yönetimi, şifre sıfırlama |
| **Talepler** | Öğretim elemanı talep onay/red sistemi, otomatik çakışma kontrolü |
| **Duyurular** | Hedef kitleye göre duyuru yönetimi (Herkes / Sadece Öğretmenler / Sadece Öğrenciler) |
| **Log Kayıtları** | Tüm sistem işlemlerinin zaman damgalı kaydı |
| **Dönem Yönetimi** | Akademik dönem oluşturma ve yönetimi |
| **Ayarlar** | Sistem parametreleri ve şifre değiştirme |

---

## Kurulum

### 1. Gereksinimler
- .NET SDK 8.0+
- SQL Server (Production) veya SQLite (Development — otomatik)

### 2. Projeyi Klonlayın / Açın
```bash
cd DersMatik
```

### 3. Bağlantı Dizesini Ayarlayın

**Development (SQLite — hazır, değişiklik gerekmez):**
`appsettings.Development.json` dosyasında SQLite otomatik kullanılır.

**Production (SQL Server):**
`appsettings.json` dosyasındaki connection string'i güncelleyin:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=SUNUCU_ADI;Database=DersMatikDb;User Id=SA;Password=SIFRE;TrustServerCertificate=True"
  }
}
```

### 4. Veritabanını Oluşturun
```bash
dotnet ef database update
```
> Uygulama ilk çalıştığında migration'ları otomatik uygular ve seed data ekler.

### 5. Çalıştırın
```bash
dotnet run
```
Uygulama `http://localhost:5000` adresinde açılır.

---

## Varsayılan Giriş Bilgileri

| Rol | E-posta | Şifre |
|---|---|---|
| **Admin** | admin@uni.edu.tr | Admin123! |
| Öğretim Elemanı | a.kaya@uni.edu.tr | Sifre123! |
| Öğrenci | ali.veli@std.uni.edu.tr | Sifre123! |

---

## Proje Yapısı

```
DersMatik/
├── Controllers/
│   ├── AccountController.cs    # Login / Logout
│   └── AdminController.cs      # Tüm admin panel işlemleri
├── Models/                     # Entity sınıfları
│   ├── Ders.cs
│   ├── DersSaati.cs
│   ├── Derslik.cs
│   ├── Donem.cs
│   ├── Duyuru.cs
│   ├── Fakulte.cs (+ Bolum, Sube)
│   ├── Kullanici.cs
│   ├── LogKaydi.cs
│   ├── SistemAyar.cs
│   └── Talep.cs
├── Data/
│   └── AppDbContext.cs          # EF Core DbContext + Seed Data
├── ViewModels/
│   └── ViewModels.cs            # Sayfa ViewModel'leri
├── Views/
│   ├── Account/Login.cshtml
│   ├── Admin/
│   │   ├── Index.cshtml         # Dashboard
│   │   ├── DersProgrami.cshtml
│   │   ├── Dersler.cshtml
│   │   ├── Derslikler.cshtml
│   │   ├── Kullanicilar.cshtml
│   │   ├── Talepler.cshtml
│   │   ├── Duyurular.cshtml
│   │   ├── LogKayitlari.cshtml
│   │   ├── Donemler.cshtml
│   │   └── Ayarlar.cshtml
│   └── Shared/
│       └── _AdminLayout.cshtml  # Ana layout (sidebar + header)
├── Migrations/                  # EF Core migration dosyaları
├── appsettings.json             # SQL Server connection string
├── appsettings.Development.json # SQLite connection string
└── Program.cs                   # Uygulama başlangıç noktası
```

---

## Özellikler

- **Çakışma Kontrolü**: Ders saati eklenirken derslik ve öğretmen çakışmaları otomatik kontrol edilir.
- **Session Tabanlı Auth**: Rol bazlı erişim (Admin / ÖğretimElemanı / Öğrenci).
- **BCrypt Şifreleme**: Tüm şifreler BCrypt ile hash'lenerek saklanır.
- **Responsive Tasarım**: Mobil uyumlu sidebar ve içerik alanı.
- **Seed Data**: İlk çalıştırmada örnek veriler otomatik yüklenir.
