using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DersMatik.Data;
using DersMatik.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace DersMatik.Controllers
{
    public class OgrenciController : Controller
    {
        private readonly AppDbContext _db;

        public OgrenciController(AppDbContext db)
        {
            _db = db;
        }

        // --- GÜNCELLENMİŞ VE %100 GARANTİLİ GÜVENLİK KONTROLÜ ---
        private IActionResult? CheckAuth()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");

            // 1. Kullanıcı hiç giriş yapmamışsa doğrudan Login'e at
            if (string.IsNullOrEmpty(userIdStr))
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Türkçe karakter (Öğrenci/Ogrenci) uyuşmazlığını önlemek için rolü metin olarak değil, doğrudan veritabanından kesin olarak kontrol ediyoruz:
            int userId = int.Parse(userIdStr);
            var kullanici = _db.Kullanicilar.FirstOrDefault(k => k.Id == userId);

            if (kullanici == null || kullanici.Rol != KullaniciRol.Öğrenci)
            {
                return RedirectToAction("Login", "Account");
            }

            return null; // Her şey yolunda, sayfayı aç!
        }

        // --- 1. ANA SAYFA (Sıradaki Dersler ve Duyurular) ---
        public async Task<IActionResult> Index()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var kullanici = await _db.Kullanicilar.Include(k => k.Bolum).FirstOrDefaultAsync(k => k.Id == userId);
            var aktifDonem = await _db.Donemler.FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif);
            if (kullanici == null || aktifDonem == null)
            {
                ViewBag.Kullanici = kullanici;
                ViewBag.Duyurular = new List<Duyuru>();
                ViewBag.Bugun = Gun.Pazartesi;
                return View(new List<DersSaati>());
            }

            // SADECE ÖĞRENCİLERİ İLGİLENDİREN DUYURULAR 
            // (HedefKitle: SadeceOgrenciler veya Herkes olanlar)
            var duyurular = await _db.Duyurular
                .Where(d => d.Aktif && (d.HedefKitle == DuyuruHedef.SadeceOgrenciler || d.HedefKitle == DuyuruHedef.Herkes))
                .OrderByDescending(d => d.OlusturmaTarihi)
                .Take(5)
                .ToListAsync();

            // Bugünün derslerini bulmak için günü hesapla (Hafta sonuysa Pazartesiyi gösterir)
            int dayIndex = (int)DateTime.Now.DayOfWeek - 1;
            if (dayIndex < 0 || dayIndex > 4) dayIndex = 0;
            Gun bugun = (Gun)dayIndex;

            var bugununDersleri = await _db.DersSaatleri
                .Include(ds => ds.Ders)
                .Include(ds => ds.Derslik)
                .Include(ds => ds.OgretimElemani)
                .Where(ds => ds.DonemId == aktifDonem.Id && ds.Ders.BolumId == kullanici.BolumId && ds.Gun == bugun && ds.Durum == DersSaatiDurum.Aktif)
                .OrderBy(ds => ds.BaslangicSaati)
                .ToListAsync();

            ViewBag.Kullanici = kullanici;
            ViewBag.Duyurular = duyurular;
            ViewBag.Bugun = bugun;

            return View(bugununDersleri);
        }

        // --- 2. DERS PROGRAMI (PDF Destekli, Salt Okunur Tablo) ---
        public async Task<IActionResult> DersProgrami()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var kullanici = await _db.Kullanicilar.Include(k => k.Bolum).FirstOrDefaultAsync(k => k.Id == userId);
            var aktifDonem = await _db.Donemler.FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif);
            if (kullanici == null || aktifDonem == null)
            {
                ViewBag.Kullanici = kullanici;
                ViewBag.AktifDonemAd = "Aktif Dönem Yok";
                return View(new List<DersSaati>());
            }

            var haftalikProgram = await _db.DersSaatleri
                .Include(ds => ds.Ders)
                .Include(ds => ds.Derslik)
                .Include(ds => ds.OgretimElemani)
                .Where(ds => ds.DonemId == aktifDonem.Id && ds.Ders.BolumId == kullanici.BolumId && ds.Durum == DersSaatiDurum.Aktif)
                .ToListAsync();

            ViewBag.Kullanici = kullanici;
            ViewBag.AktifDonemAd = aktifDonem?.Ad ?? "Aktif Dönem Yok";

            return View(haftalikProgram);
        }

        // --- 3. TÜM DUYURULAR SAYFASI ---
        public async Task<IActionResult> Duyurular()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var duyurular = await _db.Duyurular
                .Where(d => d.Aktif && (d.HedefKitle == DuyuruHedef.SadeceOgrenciler || d.HedefKitle == DuyuruHedef.Herkes))
                .OrderByDescending(d => d.OlusturmaTarihi)
                .ToListAsync();

            return View(duyurular);
        }

        // --- 4. TALEPLER SAYFASI (LİSTELEME) ---
        public async Task<IActionResult> Talepler()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            // Öğrencinin kendi gönderdiği talepler
            var talepler = await _db.Talepler
                .Include(t => t.Ders)
                .Where(t => t.KullaniciId == userId)
                .OrderByDescending(t => t.OlusturmaTarihi)
                .ToListAsync();

            // Talep formunda ders seçebilmesi için derslerini gönderiyoruz
            var kullanici = await _db.Kullanicilar.FindAsync(userId);
            ViewBag.Dersler = kullanici == null
                ? new List<Ders>()
                : await _db.Dersler.Where(d => d.BolumId == kullanici.BolumId && d.Durum == DersDurum.Aktif).ToListAsync();

            return View(talepler);
        }

        // --- 5. ÖĞRETMENE TALEP GÖNDERME (POST) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TalepGonder(int dersId, string aciklama)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var yeniTalep = new Talep
            {
                KullaniciId = userId,
                DersId = dersId,
                Aciklama = aciklama,
                Tur = TalepTur.Diger, // Öğrenci taleplerini 'Diğer' veya 'Mesaj' olarak işaretleyebiliriz
                Durum = TalepDurum.Bekliyor,
                OlusturmaTarihi = DateTime.Now
            };

            _db.Talepler.Add(yeniTalep);
            await _db.SaveChangesAsync();

            TempData["Mesaj"] = "Talebiniz başarıyla iletildi.";
            return RedirectToAction("Talepler");
        }
    }
}
