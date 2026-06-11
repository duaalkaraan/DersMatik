using Microsoft.EntityFrameworkCore;
using DersMatik.Models;

namespace DersMatik.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Donem> Donemler { get; set; }
        public DbSet<Fakulte> Fakulteler { get; set; }
        public DbSet<Bolum> Bolumler { get; set; }
        public DbSet<Sube> Subeler { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Ders> Dersler { get; set; }
        public DbSet<Derslik> Derslikler { get; set; }
        public DbSet<DersSaati> DersSaatleri { get; set; }
        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Duyuru> Duyurular { get; set; }
        public DbSet<LogKaydi> LogKayitlari { get; set; }
        public DbSet<SistemAyar> SistemAyarlari { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Donem
            modelBuilder.Entity<Donem>()
                .HasIndex(d => d.Ad)
                .IsUnique();

            // Ders
            modelBuilder.Entity<Ders>()
                .HasIndex(d => d.Kod)
                .IsUnique();

            modelBuilder.Entity<Ders>()
                .HasOne(d => d.OgretimElemani)
                .WithMany()
                .HasForeignKey(d => d.OgretimElemaniId)
                .OnDelete(DeleteBehavior.SetNull);

            // DersSaati - OgretimElemani ilişkisi
            modelBuilder.Entity<DersSaati>()
                .HasOne(ds => ds.OgretimElemani)
                .WithMany(k => k.DersSaatleri)
                .HasForeignKey(ds => ds.OgretimElemaniId)
                .OnDelete(DeleteBehavior.Restrict);

            // DersSaati - Ders ilişkisi
            modelBuilder.Entity<DersSaati>()
                .HasOne(ds => ds.Ders)
                .WithMany(d => d.DersSaatleri)
                .HasForeignKey(ds => ds.DersId)
                .OnDelete(DeleteBehavior.Cascade);

            // Talep - Kullanici ilişkisi
            modelBuilder.Entity<Talep>()
                .HasOne(t => t.Kullanici)
                .WithMany(k => k.Talepler)
                .HasForeignKey(t => t.KullaniciId)
                .OnDelete(DeleteBehavior.Restrict);

            // Talep - Ders ilişkisi
            modelBuilder.Entity<Talep>()
                .HasOne(t => t.Ders)
                .WithMany()
                .HasForeignKey(t => t.DersId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed data
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // Sistem Ayarı
            modelBuilder.Entity<SistemAyar>().HasData(
                new SistemAyar { Id = 1, KurumAdi = "Örnek Üniversitesi", EpostaUzantisi = "@uni.edu.tr", TalepYanitSuresi = 48, GunlukMaxDersSaati = 8, OtomatikCakismaKontrol = true }
            );

            // Fakülteler
            modelBuilder.Entity<Fakulte>().HasData(
                new Fakulte { Id = 1, Ad = "Mühendislik Fakültesi" },
                new Fakulte { Id = 2, Ad = "Fen-Edebiyat Fakültesi" },
                new Fakulte { Id = 3, Ad = "İktisadi ve İdari Bilimler" }
            );

            // Bölümler
            modelBuilder.Entity<Bolum>().HasData(
                new Bolum { Id = 1, Ad = "Bilgisayar Mühendisliği", FakulteId = 1 },
                new Bolum { Id = 2, Ad = "Makine Mühendisliği", FakulteId = 1 },
                new Bolum { Id = 3, Ad = "Elektrik-Elektronik Mühendisliği", FakulteId = 1 },
                new Bolum { Id = 4, Ad = "İnşaat Mühendisliği", FakulteId = 1 },
                new Bolum { Id = 5, Ad = "Matematik", FakulteId = 2 },
                new Bolum { Id = 6, Ad = "Fizik", FakulteId = 2 },
                new Bolum { Id = 7, Ad = "İşletme", FakulteId = 3 },
                new Bolum { Id = 8, Ad = "İktisat", FakulteId = 3 }
            );

            // Şubeler
            modelBuilder.Entity<Sube>().HasData(
                new Sube { Id = 1, Ad = "A Şubesi", BolumId = 1 },
                new Sube { Id = 2, Ad = "B Şubesi", BolumId = 1 },
                new Sube { Id = 3, Ad = "A Şubesi", BolumId = 2 }
            );

            // Dönemler
            modelBuilder.Entity<Donem>().HasData(
                new Donem { Id = 1, Ad = "2024–2025 Güz", AkademikYil = "2024–2025", BaslangicTarihi = new DateTime(2024, 9, 16), BitisTarihi = new DateTime(2025, 1, 25), Durum = DonemDurum.Aktif },
                new Donem { Id = 2, Ad = "2024–2025 Bahar", AkademikYil = "2024–2025", BaslangicTarihi = new DateTime(2025, 2, 17), BitisTarihi = new DateTime(2025, 6, 20), Durum = DonemDurum.Planlandı },
                new Donem { Id = 3, Ad = "2023–2024 Güz", AkademikYil = "2023–2024", BaslangicTarihi = new DateTime(2023, 9, 18), BitisTarihi = new DateTime(2024, 1, 26), Durum = DonemDurum.Arşiv }
            );

            // Kullanıcılar (şifre: Admin123! için BCrypt hash)
            modelBuilder.Entity<Kullanici>().HasData(
                new Kullanici { Id = 1, AdSoyad = "Admin", Eposta = "admin@uni.edu.tr", Rol = KullaniciRol.Admin, SifreHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"), Aktif = true, OlusturmaTarihi = new DateTime(2024, 1, 1) },
                new Kullanici { Id = 2, AdSoyad = "Dr. Ayşe Kaya", Eposta = "a.kaya@uni.edu.tr", Rol = KullaniciRol.ÖğretimElemanı, BolumId = 1, SifreHash = BCrypt.Net.BCrypt.HashPassword("Sifre123!"), Aktif = true, OlusturmaTarihi = new DateTime(2024, 1, 1) },
                new Kullanici { Id = 3, AdSoyad = "Doç. Mehmet Öz", Eposta = "m.oz@uni.edu.tr", Rol = KullaniciRol.ÖğretimElemanı, BolumId = 5, SifreHash = BCrypt.Net.BCrypt.HashPassword("Sifre123!"), Aktif = true, OlusturmaTarihi = new DateTime(2024, 1, 1) },
                new Kullanici { Id = 4, AdSoyad = "Arş. Gör. Zeynep D.", Eposta = "z.d@uni.edu.tr", Rol = KullaniciRol.ÖğretimElemanı, BolumId = 2, SifreHash = BCrypt.Net.BCrypt.HashPassword("Sifre123!"), Aktif = true, OlusturmaTarihi = new DateTime(2024, 1, 1) },
                new Kullanici { Id = 5, AdSoyad = "Ali Veli", Eposta = "ali.veli@std.uni.edu.tr", Rol = KullaniciRol.Öğrenci, OgrenciNo = "2021100123", BolumId = 1, SifreHash = BCrypt.Net.BCrypt.HashPassword("Sifre123!"), Aktif = true, OlusturmaTarihi = new DateTime(2024, 1, 1) },
                new Kullanici { Id = 6, AdSoyad = "Elif Çelik", Eposta = "elif.celik@std.uni.edu.tr", Rol = KullaniciRol.Öğrenci, OgrenciNo = "2022200456", BolumId = 2, SifreHash = BCrypt.Net.BCrypt.HashPassword("Sifre123!"), Aktif = true, OlusturmaTarihi = new DateTime(2024, 1, 1) }
            );

            // Derslikler
            modelBuilder.Entity<Derslik>().HasData(
                new Derslik { Id = 1, Kod = "D-101", Kapasite = 60, Bina = "A Blok", Tur = DerslikTur.Teorik, Durum = DerslikDurum.Uygun },
                new Derslik { Id = 2, Kod = "D-201", Kapasite = 80, Bina = "A Blok", Tur = DerslikTur.Teorik, Durum = DerslikDurum.Tadilat },
                new Derslik { Id = 3, Kod = "D-104", Kapasite = 45, Bina = "B Blok", Tur = DerslikTur.Teorik, Durum = DerslikDurum.Dolu },
                new Derslik { Id = 4, Kod = "Lab-A", Kapasite = 30, Bina = "C Blok", Tur = DerslikTur.Laboratuvar, Durum = DerslikDurum.Dolu },
                new Derslik { Id = 5, Kod = "Lab-B", Kapasite = 30, Bina = "C Blok", Tur = DerslikTur.Laboratuvar, Durum = DerslikDurum.Uygun },
                new Derslik { Id = 6, Kod = "Amfi-1", Kapasite = 200, Bina = "Ana Bina", Tur = DerslikTur.Amfi, Durum = DerslikDurum.Uygun }
            );

            // Dersler
            modelBuilder.Entity<Ders>().HasData(
                new Ders { Id = 1, Kod = "BLM201", Ad = "Veri Yapıları", Kredi = 3, HaftalikSaat = 3, BolumId = 1, OgretimElemaniId = 2, Durum = DersDurum.Aktif },
                new Ders { Id = 2, Kod = "MAT101", Ad = "Matematik I", Kredi = 4, HaftalikSaat = 4, BolumId = null, OgretimElemaniId = 3, Durum = DersDurum.Aktif },
                new Ders { Id = 3, Kod = "FZK102", Ad = "Fizik II", Kredi = 3, HaftalikSaat = 3, BolumId = 2, OgretimElemaniId = 4, Durum = DersDurum.Aktif },
                new Ders { Id = 4, Kod = "BLM301", Ad = "Algoritma Analizi", Kredi = 3, HaftalikSaat = 3, BolumId = 1, OgretimElemaniId = 2, Durum = DersDurum.Beklemede },
                new Ders { Id = 5, Kod = "ENG201", Ad = "Teknik İngilizce", Kredi = 2, HaftalikSaat = 2, BolumId = null, OgretimElemaniId = null, Durum = DersDurum.Öğretmensiz },
                new Ders { Id = 6, Kod = "MAT201", Ad = "Matematik II", Kredi = 4, HaftalikSaat = 4, BolumId = null, OgretimElemaniId = 3, Durum = DersDurum.Aktif },
                new Ders { Id = 7, Kod = "FZK101", Ad = "Fizik I", Kredi = 3, HaftalikSaat = 3, BolumId = 2, OgretimElemaniId = 4, Durum = DersDurum.Aktif },
                new Ders { Id = 8, Kod = "KIM101", Ad = "Kimya I", Kredi = 3, HaftalikSaat = 3, BolumId = null, OgretimElemaniId = 3, Durum = DersDurum.Aktif },
                new Ders { Id = 9, Kod = "BLM203", Ad = "Veri Tabanı", Kredi = 3, HaftalikSaat = 3, BolumId = 1, OgretimElemaniId = 2, Durum = DersDurum.Aktif },
                new Ders { Id = 10, Kod = "ENG101", Ad = "İngilizce I", Kredi = 2, HaftalikSaat = 2, BolumId = null, OgretimElemaniId = 3, Durum = DersDurum.Aktif }
            );

            // Ders Saatleri
            modelBuilder.Entity<DersSaati>().HasData(
                new DersSaati { Id = 1, DersId = 2, DerslikId = 1, OgretimElemaniId = 3, DonemId = 1, Gun = Gun.Salı, BaslangicSaati = new TimeSpan(8, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 2, DersId = 1, DerslikId = 3, OgretimElemaniId = 2, DonemId = 1, Gun = Gun.Pazartesi, BaslangicSaati = new TimeSpan(9, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 3, DersId = 3, DerslikId = 4, OgretimElemaniId = 4, DonemId = 1, Gun = Gun.Çarşamba, BaslangicSaati = new TimeSpan(9, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 4, DersId = 4, DerslikId = 3, OgretimElemaniId = 2, DonemId = 1, Gun = Gun.Perşembe, BaslangicSaati = new TimeSpan(10, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Beklemede },
                new DersSaati { Id = 5, DersId = 5, DerslikId = 2, OgretimElemaniId = 3, DonemId = 1, Gun = Gun.Salı, BaslangicSaati = new TimeSpan(11, 0, 0), SureSaat = 1, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 6, DersId = 6, DerslikId = 1, OgretimElemaniId = 3, DonemId = 1, Gun = Gun.Pazartesi, BaslangicSaati = new TimeSpan(13, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 7, DersId = 7, DerslikId = 5, OgretimElemaniId = 4, DonemId = 1, Gun = Gun.Salı, BaslangicSaati = new TimeSpan(14, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 8, DersId = 9, DerslikId = 3, OgretimElemaniId = 2, DonemId = 1, Gun = Gun.Çarşamba, BaslangicSaati = new TimeSpan(13, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 9, DersId = 8, DerslikId = 6, OgretimElemaniId = 3, DonemId = 1, Gun = Gun.Cuma, BaslangicSaati = new TimeSpan(9, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif },
                new DersSaati { Id = 10, DersId = 10, DerslikId = 2, OgretimElemaniId = 3, DonemId = 1, Gun = Gun.Perşembe, BaslangicSaati = new TimeSpan(14, 0, 0), SureSaat = 2, Durum = DersSaatiDurum.Aktif }
            );

            // Talepler
            modelBuilder.Entity<Talep>().HasData(
                new Talep { Id = 1, KullaniciId = 2, DersId = 2, Aciklama = "MAT101 · Salı 09:00 → Çarşamba 11:00", Tur = TalepTur.SaatDegisiklik, Durum = TalepDurum.Bekliyor, OlusturmaTarihi = new DateTime(2025, 4, 22, 9, 12, 0) },
                new Talep { Id = 2, KullaniciId = 3, DersId = 9, Aciklama = "BLM203 · D-201 dersliği talebi", Tur = TalepTur.DerslikTalebi, Durum = TalepDurum.Bekliyor, OlusturmaTarihi = new DateTime(2025, 4, 22, 8, 30, 0) },
                new Talep { Id = 3, KullaniciId = 4, DersId = 3, Aciklama = "FZK102 · Perşembe 14:00 ekleme", Tur = TalepTur.YeniDersEkleme, Durum = TalepDurum.Bekliyor, OlusturmaTarihi = new DateTime(2025, 4, 22, 6, 45, 0) },
                new Talep { Id = 4, KullaniciId = 2, DersId = 4, Aciklama = "D-104 Salı 10:00", Tur = TalepTur.SaatDegisiklik, Durum = TalepDurum.SistemReddetti, RedNedeni = "Derslik dolu — çakışma", OlusturmaTarihi = new DateTime(2025, 4, 21, 14, 22, 0), IslemTarihi = new DateTime(2025, 4, 21, 14, 22, 8), IslemYapan = "SİSTEM" },
                new Talep { Id = 5, KullaniciId = 3, DersId = 6, Aciklama = "Cuma 09:00 ekleme", Tur = TalepTur.YeniDersEkleme, Durum = TalepDurum.SistemReddetti, RedNedeni = "Öğretmen başka derste", OlusturmaTarihi = new DateTime(2025, 4, 20, 10, 5, 0), IslemTarihi = new DateTime(2025, 4, 20, 10, 5, 17), IslemYapan = "SİSTEM" }
            );

            // Duyurular
            modelBuilder.Entity<Duyuru>().HasData(
                new Duyuru { Id = 1, Baslik = "Final sınav programı güncellendi", Icerik = "2024-2025 Güz dönemi final sınav tarihleri ve salon atamaları güncellenmiştir.", HedefKitle = DuyuruHedef.Herkes, Oncelik = DuyuruOncelik.Acil, Aktif = true, OlusturmaTarihi = new DateTime(2025, 4, 22, 9, 0, 0) },
                new Duyuru { Id = 2, Baslik = "D-201 dersliği tadilata alındı", Icerik = "D-201 numaralı derslik 25.04.2025 tarihine kadar kullanılamayacaktır. Alternatif: D-101.", HedefKitle = DuyuruHedef.SadeceOgretmenler, Oncelik = DuyuruOncelik.Normal, Aktif = true, OlusturmaTarihi = new DateTime(2025, 4, 21, 14, 30, 0) },
                new Duyuru { Id = 3, Baslik = "2024–2025 Bahar kayıtları açıldı", Icerik = "Bahar dönemi ders kayıtları 25.04.2025 tarihinde başlayacaktır.", HedefKitle = DuyuruHedef.SadeceOgrenciler, Oncelik = DuyuruOncelik.Normal, Aktif = true, OlusturmaTarihi = new DateTime(2025, 4, 19, 10, 0, 0) }
            );

            // Log Kayıtları
            modelBuilder.Entity<LogKaydi>().HasData(
                new LogKaydi { Id = 1, Baslik = "BLM301 · D-104 Salı 10:00 talebi", Aciklama = "SİSTEM tarafından otomatik reddedildi — D-104, Salı 10:00–11:00 saatinde MAT101 için rezerve. Çakışma tespit edildi.", Durum = LogDurum.SistemReddetti, KullaniciAdi = "Dr. Ayşe Kaya", DersKodu = "BLM301", Tarih = new DateTime(2025, 4, 21, 14, 22, 8) },
                new LogKaydi { Id = 2, Baslik = "FZK102 · Çarşamba 09:00 saat değişikliği", Aciklama = "Admin tarafından onaylandı. Ders saati Salı 11:00 → Çarşamba 09:00 olarak güncellendi.", Durum = LogDurum.Onaylandı, KullaniciAdi = "Arş. Gör. Zeynep D.", DersKodu = "FZK102", Tarih = new DateTime(2025, 4, 20, 11, 15, 33) },
                new LogKaydi { Id = 3, Baslik = "MAT201 · Cuma 09:00 ekleme talebi", Aciklama = "SİSTEM tarafından otomatik reddedildi — Doç. Mehmet Öz Cuma 09:00 saatinde MAT101'de kayıtlı. Öğretmen çakışması.", Durum = LogDurum.SistemReddetti, KullaniciAdi = "Doç. Mehmet Öz", DersKodu = "MAT201", Tarih = new DateTime(2025, 4, 20, 10, 5, 17) },
                new LogKaydi { Id = 4, Baslik = "BLM201 · Pazartesi 09:00 onaylandı", Aciklama = "Admin tarafından onaylandı. Ders saati Pazartesi 09:00 D-104 olarak eklendi.", Durum = LogDurum.Onaylandı, KullaniciAdi = "Dr. Ayşe Kaya", DersKodu = "BLM201", Tarih = new DateTime(2025, 4, 19, 16, 30, 0) }
            );
        }
    }
}
