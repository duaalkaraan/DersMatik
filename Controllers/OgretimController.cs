using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DersMatik.Data;
using DersMatik.Models;

namespace DersMatik.Controllers
{
    public class OgretimController : Controller
    {
        private readonly AppDbContext _db;

        public OgretimController(AppDbContext db)
        {
            _db = db;
        }

        private async Task<IActionResult?> CheckAuthAsync()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (!int.TryParse(userIdStr, out var userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var kullanici = await _db.Kullanicilar
                .AsNoTracking()
                .FirstOrDefaultAsync(k => k.Id == userId);

            if (kullanici == null || kullanici.Rol != KullaniciRol.ÖğretimElemanı)
            {
                return RedirectToAction("Login", "Account");
            }

            return null;
        }

        public async Task<IActionResult> Index()
        {
            var auth = await CheckAuthAsync();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var kullanici = await _db.Kullanicilar
                .AsNoTracking()
                .Include(k => k.Bolum)
                .FirstOrDefaultAsync(k => k.Id == userId);

            var dersler = await _db.Dersler
                .AsNoTracking()
                .Where(d => d.OgretimElemaniId == userId)
                .ToListAsync();

            var program = await _db.DersSaatleri
                .AsNoTracking()
                .Include(ds => ds.Ders)
                .Include(ds => ds.Derslik)
                .Where(ds => ds.OgretimElemaniId == userId)
                .ToListAsync();

            var talepler = await _db.Talepler
                .AsNoTracking()
                .Include(t => t.Ders)
                .Where(t => t.KullaniciId == userId)
                .OrderByDescending(t => t.OlusturmaTarihi)
                .ToListAsync();

            var duyurular = await _db.Duyurular
                .AsNoTracking()
                .Where(d => d.Aktif && (d.HedefKitle == DuyuruHedef.Herkes || d.HedefKitle == DuyuruHedef.SadeceOgretmenler))
                .OrderByDescending(d => d.OlusturmaTarihi)
                .Take(5)
                .ToListAsync();

            ViewBag.UserName = kullanici?.AdSoyad;
            ViewBag.UserRole = "Öğretim Elemanı";
            ViewBag.BekleyenTalepSayisi = talepler.Count(t => t.Durum == TalepDurum.Bekliyor);
            ViewBag.DuyuruSayisi = duyurular.Count;

            ViewBag.Kullanici = kullanici;
            ViewBag.Dersler = dersler;
            ViewBag.Program = program;
            ViewBag.Talepler = talepler;
            ViewBag.Duyurular = duyurular;

            return View();
        }

        public async Task<IActionResult> DersProgrami(int? bolumId, string? gosterim)
        {
            var auth = await CheckAuthAsync();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var kullanici = await _db.Kullanicilar.AsNoTracking().FirstOrDefaultAsync(k => k.Id == userId);
            var bolumGorunumu = string.Equals(gosterim, "bolum", StringComparison.OrdinalIgnoreCase);

            if (bolumGorunumu && !bolumId.HasValue && kullanici?.BolumId != null)
            {
                bolumId = kullanici.BolumId;
            }

            var aktifDonem = await _db.Donemler.AsNoTracking().FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif);

            var query = _db.DersSaatleri
                .AsNoTracking()
                .Include(ds => ds.Ders)
                .Include(ds => ds.Derslik)
                .Where(ds => ds.Durum == DersSaatiDurum.Aktif);

            if (aktifDonem != null)
            {
                query = query.Where(ds => ds.DonemId == aktifDonem.Id);
            }
            else
            {
                query = query.Where(ds => false);
            }

            if (bolumGorunumu && bolumId.HasValue)
            {
                query = query.Where(ds => ds.Ders.BolumId == bolumId);
            }
            else
            {
                query = query.Where(ds => ds.OgretimElemaniId == userId);
                bolumId = null;
            }

            var dersProgrami = await query.ToListAsync();

            ViewBag.AktifDonem = aktifDonem;
            ViewBag.AktifDonemAd = aktifDonem?.Ad ?? "Aktif Dönem Yok";
            ViewBag.Derslerim = await _db.Dersler
                .AsNoTracking()
                .Where(d => d.OgretimElemaniId == userId && d.Durum == DersDurum.Aktif)
                .ToListAsync();
            ViewBag.Derslikler = await _db.Derslikler
                .AsNoTracking()
                .Where(d => d.Durum == DerslikDurum.Uygun)
                .ToListAsync();
            ViewBag.Bolumler = await _db.Bolumler.AsNoTracking().ToListAsync();
            ViewBag.SecilenBolumId = bolumId;
            ViewBag.Gosterim = bolumGorunumu ? "bolum" : "kendi";
            ViewBag.KullaniciBolumId = kullanici?.BolumId;

            return View(dersProgrami);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DersSaatiTalepEtHizli(int dersId, int derslikId, Gun gun, string baslangicSaati, int sureSaat, bool isEkDersOnayi = false)
        {
            try
            {
                var auth = await CheckAuthAsync();
                if (auth != null) return Json(new { success = false, message = "Oturum süreniz dolmuş." });

                var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
                var aktifDonem = await _db.Donemler.FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif);

                if (aktifDonem == null) return Json(new { success = false, message = "Aktif bir dönem bulunmuyor." });

                var saat = TimeSpan.Parse(baslangicSaati);
                var bitis = saat.Add(TimeSpan.FromHours(sureSaat));

                var derslikSaatleri = await _db.DersSaatleri
                    .Where(ds => ds.DonemId == aktifDonem.Id && ds.Gun == gun && ds.DerslikId == derslikId && ds.Durum == DersSaatiDurum.Aktif)
                    .ToListAsync();

                if (derslikSaatleri.Any(ds => ds.BaslangicSaati < bitis && saat < ds.BaslangicSaati.Add(TimeSpan.FromHours(ds.SureSaat))))
                    return Json(new { success = false, message = "Çakışma! Seçtiğiniz derslik bu saatler arasında dolu." });

                var ogretmenSaatleri = await _db.DersSaatleri
                    .Where(ds => ds.DonemId == aktifDonem.Id && ds.Gun == gun && ds.OgretimElemaniId == userId && ds.Durum == DersSaatiDurum.Aktif)
                    .ToListAsync();

                if (ogretmenSaatleri.Any(ds => ds.BaslangicSaati < bitis && saat < ds.BaslangicSaati.Add(TimeSpan.FromHours(ds.SureSaat))))
                    return Json(new { success = false, message = "Çakışma! Bu saatler arasında zaten onaylanmış başka bir dersiniz mevcut." });

                var kullanici = await _db.Kullanicilar.FindAsync(userId);
                var isimVeUnvan = $"{kullanici?.Unvan} {kullanici?.AdSoyad}".Trim();
                if (string.IsNullOrWhiteSpace(isimVeUnvan))
                    isimVeUnvan = kullanici?.AdSoyad ?? string.Empty;
                var limit = 12;

                if (isimVeUnvan.Contains("Prof") || isimVeUnvan.Contains("Doç") || isimVeUnvan.Contains("Dr")) limit = 10;
                else if (isimVeUnvan.Contains("Arş") || isimVeUnvan.Contains("Araştırma")) limit = 0;

                var mevcutHaftalikSaat = ogretmenSaatleri.Sum(ds => ds.SureSaat);

                if (mevcutHaftalikSaat + sureSaat > limit && !isEkDersOnayi)
                {
                    return Json(new
                    {
                        success = false,
                        requireEkDers = true,
                        message = $"Haftalık zorunlu ders yükünüzü ({limit} saat) dolduruyorsunuz. Bu işlemi ancak 'Ek Ders Talebi' olarak admine gönderebilirsiniz."
                    });
                }

                var secilenDerslik = await _db.Derslikler.FindAsync(derslikId);
                var derslikKod = secilenDerslik?.Kod ?? derslikId.ToString();

                var ekDersNotu = isEkDersOnayi ? " [DİKKAT: EK DERS TALEBİ] " : " ";
                var gizliVeri = $"[DATA|{derslikId}|{(int)gun}|{baslangicSaati}|{sureSaat}]";

                var yeniTalep = new Talep
                {
                    KullaniciId = userId,
                    DersId = dersId,
                    Tur = TalepTur.YeniDersEkleme,
                    Aciklama = $"{gun} günü saat {baslangicSaati} - {bitis:hh\\:mm} arasına,{ekDersNotu}{derslikKod} dersliğinde yeni planlama talebi. {gizliVeri}",
                    Durum = TalepDurum.Bekliyor,
                    OlusturmaTarihi = DateTime.Now
                };

                _db.Talepler.Add(yeniTalep);
                await _db.SaveChangesAsync();

                return Json(new { success = true, message = isEkDersOnayi ? "Ek ders talebiniz admine başarıyla iletildi." : "Talebiniz başarıyla admine iletildi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Sunucu Hatası: " + ex.Message });
            }
        }

        public async Task<IActionResult> Taleplerim()
        {
            var auth = await CheckAuthAsync();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var talepler = await _db.Talepler
                .AsNoTracking()
                .Include(t => t.Ders)
                .Where(t => t.KullaniciId == userId)
                .OrderByDescending(t => t.OlusturmaTarihi)
                .ToListAsync();

            ViewBag.Derslerim = await _db.Dersler
                .AsNoTracking()
                .Where(d => d.OgretimElemaniId == userId && d.Durum == DersDurum.Aktif)
                .ToListAsync();

            return View(talepler);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TalepGonder(int dersId, string aciklama, TalepTur tur)
        {
            var auth = await CheckAuthAsync();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var talep = new Talep
            {
                KullaniciId = userId,
                DersId = dersId,
                Aciklama = aciklama,
                Tur = tur,
                Durum = TalepDurum.Bekliyor,
                OlusturmaTarihi = DateTime.Now
            };

            _db.Talepler.Add(talep);
            await _db.SaveChangesAsync();

            TempData["Basari"] = "Talebiniz başarıyla iletildi.";
            return RedirectToAction("Taleplerim");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TalepSil(int id)
        {
            var auth = await CheckAuthAsync();
            if (auth != null) return auth;

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);

            var talep = await _db.Talepler.FirstOrDefaultAsync(t => t.Id == id && t.KullaniciId == userId);

            if (talep != null && talep.Durum == TalepDurum.Bekliyor)
            {
                _db.Talepler.Remove(talep);
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Talep iptal edildi.";
            }
            else
            {
                TempData["Hata"] = "Sadece bekleyen talepler iptal edilebilir veya talep bulunamadı.";
            }

            return RedirectToAction("Taleplerim");
        }

        public async Task<IActionResult> Duyurular(string? ara, int? oncelikId)
        {
            var auth = await CheckAuthAsync();
            if (auth != null) return auth;

            var query = _db.Duyurular.AsNoTracking().Where(d => d.Aktif).AsQueryable();

            if (!string.IsNullOrEmpty(ara))
            {
                query = query.Where(d => d.Baslik.Contains(ara) || d.Icerik.Contains(ara));
            }

            if (oncelikId.HasValue)
            {
                query = query.Where(d => (int)d.Oncelik == oncelikId.Value);
            }

            var duyurular = await query.OrderByDescending(d => d.OlusturmaTarihi).ToListAsync();

            ViewBag.AramaMetni = ara;
            ViewBag.SecilenOncelik = oncelikId;

            return View(duyurular);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DuyuruYayinlaHizli(string baslik, string icerik, int oncelikId)
        {
            try
            {
                var auth = await CheckAuthAsync();
                if (auth != null) return Json(new { success = false, message = "Oturum süreniz dolmuş." });

                var yeniDuyuru = new Duyuru
                {
                    Baslik = baslik,
                    Icerik = icerik,
                    Oncelik = (DuyuruOncelik)oncelikId,
                    HedefKitle = DuyuruHedef.SadeceOgrenciler,
                    Aktif = true,
                    OlusturmaTarihi = DateTime.Now
                };

                _db.Duyurular.Add(yeniDuyuru);
                await _db.SaveChangesAsync();

                return Json(new { success = true, message = "Duyurunuz öğrencilerin paneline başarıyla yayınlandı." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Sunucu Hatası: " + ex.Message });
            }
        }
    }
}
