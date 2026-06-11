using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using DersMatik.Data;
using DersMatik.Models;
using DersMatik.ViewModels;
using System.Globalization;
using System.Text;

namespace DersMatik.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private const string TalepDataPrefix = "[DATA|";

        public AdminController(AppDbContext db)
        {
            _db = db;
        }

        private static string NormalizeExcelHeader(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return string.Empty;

            var trimmed = value.Trim().ToUpperInvariant();
            var normalized = trimmed.Normalize(NormalizationForm.FormD);
            var builder = new StringBuilder(normalized.Length);

            foreach (var ch in normalized)
            {
                var category = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (category == UnicodeCategory.NonSpacingMark)
                    continue;

                if (char.IsLetterOrDigit(ch))
                    builder.Append(ch);
            }

            return builder.ToString();
        }

        private static int ResolveOgretimLimiti(string? unvan, string? adSoyad)
        {
            var isimVeUnvan = $"{unvan} {adSoyad}".Trim();
            if (string.IsNullOrWhiteSpace(isimVeUnvan))
                isimVeUnvan = adSoyad ?? string.Empty;

            if (isimVeUnvan.Contains("Prof", StringComparison.OrdinalIgnoreCase) ||
                isimVeUnvan.Contains("Doç", StringComparison.OrdinalIgnoreCase) ||
                isimVeUnvan.Contains("Doc", StringComparison.OrdinalIgnoreCase) ||
                isimVeUnvan.Contains("Dr", StringComparison.OrdinalIgnoreCase))
            {
                return 10;
            }

            if (isimVeUnvan.Contains("Arş", StringComparison.OrdinalIgnoreCase) ||
                isimVeUnvan.Contains("Ars", StringComparison.OrdinalIgnoreCase))
            {
                return 0;
            }

            return 12;
        }

        private static Dictionary<string, int> BuildHeaderMap(IXLRow headerRow)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var cell in headerRow.CellsUsed())
            {
                var normalized = NormalizeExcelHeader(cell.GetString());
                if (!string.IsNullOrWhiteSpace(normalized) && !map.ContainsKey(normalized))
                {
                    map[normalized] = cell.Address.ColumnNumber;
                }
            }

            return map;
        }

        private static bool TryFindColumn(Dictionary<string, int> headers, out int column, params string[] aliases)
        {
            foreach (var alias in aliases)
            {
                var key = NormalizeExcelHeader(alias);
                if (!string.IsNullOrWhiteSpace(key) && headers.TryGetValue(key, out column))
                    return true;
            }

            column = 0;
            return false;
        }

        private static string? GetCellText(IXLRow row, Dictionary<string, int> headers, params string[] aliases)
        {
            return TryFindColumn(headers, out var column, aliases) ? row.Cell(column).GetString().Trim() : null;
        }

        private static int? GetCellInt(IXLRow row, Dictionary<string, int> headers, params string[] aliases)
        {
            if (!TryFindColumn(headers, out var column, aliases))
                return null;

            var cell = row.Cell(column);
            if (cell.TryGetValue<int>(out var intValue))
                return intValue;

            if (int.TryParse(cell.GetString().Trim(), out var parsed))
                return parsed;

            return null;
        }

        private static DersDurum ParseDersDurum(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return DersDurum.Aktif;

            var normalized = NormalizeExcelHeader(value);
            return normalized switch
            {
                "AKTIF" => DersDurum.Aktif,
                "BEKLEMEDE" => DersDurum.Beklemede,
                "OGRETMENSIZ" => DersDurum.Öğretmensiz,
                "PASIF" => DersDurum.Pasif,
                _ => DersDurum.Aktif
            };
        }

        private async Task<List<OgretimYukuSatiriViewModel>> BuildOgretimYukuSatirlariAsync(string? ara)
        {
            var aktifDonem = await _db.Donemler.AsNoTracking().FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif);

            var ogretimQuery = _db.Kullanicilar
                .AsNoTracking()
                .Include(k => k.Bolum)
                .Where(k => k.Rol == KullaniciRol.ÖğretimElemanı && k.Aktif)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(ara))
            {
                ogretimQuery = ogretimQuery.Where(k =>
                    k.AdSoyad.Contains(ara) ||
                    k.Eposta.Contains(ara) ||
                    (k.Bolum != null && k.Bolum.Ad.Contains(ara)));
            }

            var ogretimElemanlari = await ogretimQuery
                .OrderBy(k => k.AdSoyad)
                .ToListAsync();

            var dersSaatleriQuery = _db.DersSaatleri
                .AsNoTracking()
                .Include(ds => ds.Ders)
                .Where(ds => ds.Durum == DersSaatiDurum.Aktif)
                .AsQueryable();

            if (aktifDonem != null)
            {
                dersSaatleriQuery = dersSaatleriQuery.Where(ds => ds.DonemId == aktifDonem.Id);
            }

            var dersSaatleri = await dersSaatleriQuery.ToListAsync();

            var satirlar = ogretimElemanlari.Select(kullanici =>
            {
                var ogretmeninDersleri = dersSaatleri.Where(ds => ds.OgretimElemaniId == kullanici.Id).ToList();
                var limit = ResolveOgretimLimiti(kullanici.Unvan, kullanici.AdSoyad);
                var toplamSaat = ogretmeninDersleri.Sum(ds => ds.SureSaat);
                var zorunluSaat = limit == 0 ? 0 : Math.Min(toplamSaat, limit);
                var ekDersSaat = limit == 0 ? toplamSaat : Math.Max(0, toplamSaat - limit);

                return new OgretimYukuSatiriViewModel
                {
                    OgretimElemaniId = kullanici.Id,
                    AdSoyad = kullanici.AdSoyad,
                    BolumAd = kullanici.Bolum?.Ad,
                    LimitSaat = limit,
                    ToplamDersSaati = toplamSaat,
                    ZorunluSaat = zorunluSaat,
                    EkDersSaat = ekDersSaat,
                    DersSayisi = ogretmeninDersleri.Select(ds => ds.DersId).Distinct().Count(),
                    KrediToplam = ogretmeninDersleri.Sum(ds => ds.Ders?.Kredi ?? 0),
                    ArastirmaGorevlisi = limit == 0
                };
            }).ToList();

            return satirlar;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserId") != null &&
                   HttpContext.Session.GetString("UserRole") == "Admin";
        }

        private IActionResult CheckAuth()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Account");
            return null!;
        }

        private static (bool Success, int DerslikId, Gun Gun, TimeSpan BaslangicSaati, int SureSaat, string TemizAciklama, string? ErrorMessage) ParseTalepPlanlamaVerisi(string aciklama)
        {
            var markerIndex = aciklama.IndexOf(TalepDataPrefix, StringComparison.Ordinal);
            if (markerIndex < 0)
            {
                return (false, 0, default, default, 0, aciklama, "Talep içinde planlama verisi bulunamadı.");
            }

            var dataStart = markerIndex + TalepDataPrefix.Length;
            var dataEnd = aciklama.IndexOf(']', dataStart);
            if (dataEnd < 0)
            {
                return (false, 0, default, default, 0, aciklama, "Talep içindeki planlama verisi bozuk.");
            }

            var rawData = aciklama.Substring(dataStart, dataEnd - dataStart);
            var parts = rawData.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length != 4)
            {
                return (false, 0, default, default, 0, aciklama, "Talep planlama verisi eksik.");
            }

            if (!int.TryParse(parts[0], out var derslikId) ||
                !int.TryParse(parts[1], out var gunValue) ||
                !TimeSpan.TryParse(parts[2], out var baslangicSaati) ||
                !int.TryParse(parts[3], out var sureSaat))
            {
                return (false, 0, default, default, 0, aciklama, "Talep planlama verisi çözümlenemedi.");
            }

            if (!Enum.IsDefined(typeof(Gun), gunValue))
            {
                return (false, 0, default, default, 0, aciklama, "Talepteki gün bilgisi geçersiz.");
            }

            var temizAciklama = aciklama.Remove(markerIndex).Trim();
            return (true, derslikId, (Gun)gunValue, baslangicSaati, sureSaat, temizAciklama, null);
        }

        private static bool SaatlerCakisiyor(TimeSpan baslangic1, int sureSaat1, TimeSpan baslangic2, int sureSaat2)
        {
            var bitis1 = baslangic1.Add(TimeSpan.FromHours(sureSaat1));
            var bitis2 = baslangic2.Add(TimeSpan.FromHours(sureSaat2));
            return baslangic1 < bitis2 && baslangic2 < bitis1;
        }

        private async Task<(bool Success, string Message)> TryOnaylaTalepAsync(Talep talep, string? islemYapan, string logAciklama)
        {
            if (talep.Durum != TalepDurum.Bekliyor)
            {
                return (false, "Sadece bekleyen talepler onaylanabilir.");
            }

            if (talep.Tur == TalepTur.YeniDersEkleme &&
                !string.IsNullOrWhiteSpace(talep.Aciklama) &&
                talep.Aciklama.Contains(TalepDataPrefix, StringComparison.Ordinal))
            {
                var parsed = ParseTalepPlanlamaVerisi(talep.Aciklama);
                if (!parsed.Success)
                {
                    return (false, parsed.ErrorMessage ?? "Talep planlama verisi işlenemedi.");
                }

                var aktifDonem = await _db.Donemler.FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif);
                if (aktifDonem == null)
                {
                    return (false, "Aktif dönem bulunamadığı için talep programa işlenemedi.");
                }

                var derslikSaatleri = await _db.DersSaatleri.Where(ds =>
                    ds.DonemId == aktifDonem.Id &&
                    ds.Durum == DersSaatiDurum.Aktif &&
                    ds.Gun == parsed.Gun &&
                    ds.DerslikId == parsed.DerslikId)
                    .ToListAsync();

                var derslikCakisma = derslikSaatleri.Any(ds =>
                    SaatlerCakisiyor(parsed.BaslangicSaati, parsed.SureSaat, ds.BaslangicSaati, ds.SureSaat));

                if (derslikCakisma)
                {
                    return (false, "Talep onaylanamadı çünkü seçilen derslik artık o saatte dolu.");
                }

                var ogretmenSaatleri = await _db.DersSaatleri.Where(ds =>
                    ds.DonemId == aktifDonem.Id &&
                    ds.Durum == DersSaatiDurum.Aktif &&
                    ds.Gun == parsed.Gun &&
                    ds.OgretimElemaniId == talep.KullaniciId)
                    .ToListAsync();

                var ogretmenCakisma = ogretmenSaatleri.Any(ds =>
                    SaatlerCakisiyor(parsed.BaslangicSaati, parsed.SureSaat, ds.BaslangicSaati, ds.SureSaat));

                if (ogretmenCakisma)
                {
                    return (false, "Talep onaylanamadı çünkü öğretim elemanının o saatte başka dersi var.");
                }

                var ayniKayitVar = await _db.DersSaatleri.AnyAsync(ds =>
                    ds.DonemId == aktifDonem.Id &&
                    ds.DersId == talep.DersId &&
                    ds.DerslikId == parsed.DerslikId &&
                    ds.OgretimElemaniId == talep.KullaniciId &&
                    ds.Gun == parsed.Gun &&
                    ds.BaslangicSaati == parsed.BaslangicSaati &&
                    ds.SureSaat == parsed.SureSaat);

                if (!ayniKayitVar)
                {
                    _db.DersSaatleri.Add(new DersSaati
                    {
                        DersId = talep.DersId,
                        OgretimElemaniId = talep.KullaniciId,
                        DonemId = aktifDonem.Id,
                        DerslikId = parsed.DerslikId,
                        Gun = parsed.Gun,
                        BaslangicSaati = parsed.BaslangicSaati,
                        SureSaat = parsed.SureSaat,
                        Durum = DersSaatiDurum.Aktif
                    });
                }

                talep.Aciklama = parsed.TemizAciklama;
            }

            talep.Durum = TalepDurum.Onaylandı;
            talep.IslemTarihi = DateTime.Now;
            talep.IslemYapan = islemYapan;

            _db.LogKayitlari.Add(new LogKaydi
            {
                Baslik = $"{talep.Ders?.Kod} · talep onaylandı",
                Aciklama = logAciklama,
                Durum = LogDurum.Onaylandı,
                KullaniciAdi = talep.Kullanici?.AdSoyad,
                DersKodu = talep.Ders?.Kod,
                Tarih = DateTime.Now
            });

            await _db.SaveChangesAsync();
            return (true, "Talep onaylandı.");
        }

        // ─── DASHBOARD ───────────────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var vm = new DashboardViewModel
            {
                ToplamOgrenci = await _db.Kullanicilar.AsNoTracking().CountAsync(k => k.Rol == KullaniciRol.Öğrenci && k.Aktif),
                AktifDers = await _db.Dersler.AsNoTracking().CountAsync(d => d.Durum == DersDurum.Aktif),
                OgretimElemaniSayisi = await _db.Kullanicilar.AsNoTracking().CountAsync(k => k.Rol == KullaniciRol.ÖğretimElemanı && k.Aktif),
                BekleyenTalepSayisi = await _db.Talepler.AsNoTracking().CountAsync(t => t.Durum == TalepDurum.Bekliyor),
                DuyuruSayisi = await _db.Duyurular.AsNoTracking().CountAsync(d => d.Aktif),
                DoluDerslikSayisi = await _db.Derslikler.AsNoTracking().CountAsync(d => d.Durum == DerslikDurum.Dolu),
                ToplamDerslik = await _db.Derslikler.AsNoTracking().CountAsync(),

                BekleyenTalepler = await _db.Talepler
                    .AsNoTracking()
                    .Include(t => t.Kullanici)
                    .Include(t => t.Ders)
                    .Where(t => t.Durum == TalepDurum.Bekliyor)
                    .OrderByDescending(t => t.OlusturmaTarihi)
                    .Take(3)
                    .ToListAsync(),

                SonDuyurular = await _db.Duyurular
                    .AsNoTracking()
                    .Where(d => d.Aktif)
                    .OrderByDescending(d => d.OlusturmaTarihi)
                    .Take(3)
                    .ToListAsync(),

                BolumDoluluklari = await _db.Bolumler
                    .AsNoTracking()
                    .Include(b => b.Kullanicilar)
                    .Take(5)
                    .ToListAsync(),

                AktifDonem = await _db.Donemler.AsNoTracking().FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif),

                CakismaUyarisi = await _db.Talepler
                    .AsNoTracking()
                    .Include(t => t.Ders)
                    .Where(t => t.Durum == TalepDurum.SistemReddetti)
                    .OrderByDescending(t => t.IslemTarihi)
                    .FirstOrDefaultAsync()
            };

            return View(vm);
        }

        // ─── DERS PROGRAMI ────────────────────────────────────────────────────────
        public async Task<IActionResult> DersProgrami(int? fakulteId, int? bolumId, int? subeId)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var aktifDonem = await _db.Donemler.AsNoTracking().FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif);

            var query = _db.DersSaatleri
                .AsNoTracking()
                .Include(ds => ds.Ders)
                .Include(ds => ds.Derslik)
                .Include(ds => ds.OgretimElemani)
                .Include(ds => ds.Sube)
                    .ThenInclude(s => s!.Bolum)
                        .ThenInclude(b => b.Fakulte)
                .Where(ds => aktifDonem == null || ds.DonemId == aktifDonem.Id);

            if (bolumId.HasValue)
                query = query.Where(ds => ds.Ders.BolumId == bolumId || ds.Ders.BolumId == null);

            if (subeId.HasValue)
                query = query.Where(ds => ds.SubeId == subeId);

            var dersSaatleri = await query.ToListAsync();

            var vm = new DersProgramiViewModel
            {
                AktifDonem = aktifDonem,
                DersSaatleri = dersSaatleri,
                Fakulteler = await _db.Fakulteler.AsNoTracking().Include(f => f.Bolumler).ThenInclude(b => b.Subeler).ToListAsync(),
                SecilenFakulteId = fakulteId,
                SecilenBolumId = bolumId,
                SecilenSubeId = subeId,
                Dersler = await _db.Dersler
                    .AsNoTracking()
                    .Include(d => d.OgretimElemani)
                    .Include(d => d.Bolum)
                    .Where(d => d.Durum != DersDurum.Pasif)
                    .ToListAsync(),
                Derslikler = await _db.Derslikler.AsNoTracking().Where(d => d.Durum != DerslikDurum.Tadilat).ToListAsync(),
                OgretimElemanlari = await _db.Kullanicilar.AsNoTracking().Where(k => k.Rol == KullaniciRol.ÖğretimElemanı && k.Aktif).ToListAsync(),
                Donemler = await _db.Donemler.AsNoTracking().ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DersSaatiEkle(DersSaati model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            // Çakışma kontrolü
            var derslikSaatleri = await _db.DersSaatleri
                .Where(ds => ds.DonemId == model.DonemId &&
                             ds.Gun == model.Gun &&
                             ds.DerslikId == model.DerslikId)
                .ToListAsync();

            var cakisma = derslikSaatleri.Any(ds =>
                SaatlerCakisiyor(model.BaslangicSaati, model.SureSaat, ds.BaslangicSaati, ds.SureSaat));

            if (cakisma)
            {
                TempData["Hata"] = "Derslik çakışması tespit edildi! Seçilen derslik bu saatte dolu.";
                // Log kaydet
                _db.LogKayitlari.Add(new LogKaydi
                {
                    Baslik = "Derslik çakışması — otomatik red",
                    Aciklama = $"Derslik {model.DerslikId} için {model.Gun} {model.BaslangicSaati} saatinde çakışma tespit edildi.",
                    Durum = LogDurum.SistemReddetti,
                    Tarih = DateTime.Now
                });
                await _db.SaveChangesAsync();
                return RedirectToAction("DersProgrami");
            }

            // Öğretmen çakışma kontrolü
            var ogretmenSaatleri = await _db.DersSaatleri
                .Where(ds => ds.DonemId == model.DonemId &&
                             ds.Gun == model.Gun &&
                             ds.OgretimElemaniId == model.OgretimElemaniId)
                .ToListAsync();

            var ogretmenCakisma = ogretmenSaatleri.Any(ds =>
                SaatlerCakisiyor(model.BaslangicSaati, model.SureSaat, ds.BaslangicSaati, ds.SureSaat));

            if (ogretmenCakisma)
            {
                TempData["Hata"] = "Öğretmen çakışması tespit edildi! Öğretmen bu saatte başka bir derste.";
                _db.LogKayitlari.Add(new LogKaydi
                {
                    Baslik = "Öğretmen çakışması — otomatik red",
                    Aciklama = $"Öğretmen {model.OgretimElemaniId} için {model.Gun} {model.BaslangicSaati} saatinde çakışma.",
                    Durum = LogDurum.SistemReddetti,
                    Tarih = DateTime.Now
                });
                await _db.SaveChangesAsync();
                return RedirectToAction("DersProgrami");
            }

            _db.DersSaatleri.Add(model);

            var ders = await _db.Dersler.FindAsync(model.DersId);
            _db.LogKayitlari.Add(new LogKaydi
            {
                Baslik = $"{ders?.Kod} · {model.Gun} {model.BaslangicSaati} eklendi",
                Aciklama = "Admin tarafından ders programına eklendi.",
                Durum = LogDurum.Onaylandı,
                DersKodu = ders?.Kod,
                Tarih = DateTime.Now
            });

            await _db.SaveChangesAsync();
            TempData["Basari"] = "Ders saati başarıyla eklendi.";
            return RedirectToAction("DersProgrami");
        }

        [HttpPost]
        public async Task<IActionResult> DersSaatiSil(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var ds = await _db.DersSaatleri.Include(d => d.Ders).FirstOrDefaultAsync(d => d.Id == id);
            if (ds != null)
            {
                _db.DersSaatleri.Remove(ds);
                _db.LogKayitlari.Add(new LogKaydi
                {
                    Baslik = $"{ds.Ders?.Kod} · ders saati silindi",
                    Aciklama = $"Admin tarafından {ds.Gun} {ds.BaslangicSaati} saati silindi.",
                    Durum = LogDurum.AdminReddetti,
                    DersKodu = ds.Ders?.Kod,
                    Tarih = DateTime.Now
                });
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Ders saati silindi.";
            }
            return RedirectToAction("DersProgrami");
        }

        // ─── DERSLER ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Dersler(string? ara, int? fakulteId, int? bolumId)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var query = _db.Dersler
                .AsNoTracking()
                .Include(d => d.Bolum).ThenInclude(b => b!.Fakulte)
                .Include(d => d.OgretimElemani)
                .AsQueryable();

            if (!string.IsNullOrEmpty(ara))
                query = query.Where(d => d.Kod.Contains(ara) || d.Ad.Contains(ara));

            if (fakulteId.HasValue)
                query = query.Where(d => d.Bolum != null && d.Bolum.FakulteId == fakulteId);

            if (bolumId.HasValue)
                query = query.Where(d => d.BolumId == bolumId);

            var vm = new DerslerViewModel
            {
                Dersler = await query.OrderBy(d => d.Kod).ToListAsync(),
                Fakulteler = await _db.Fakulteler.AsNoTracking().Include(f => f.Bolumler).ToListAsync(),
                OgretimElemanlari = await _db.Kullanicilar.AsNoTracking().Where(k => k.Rol == KullaniciRol.ÖğretimElemanı && k.Aktif).ToListAsync(),
                AramaMetni = ara,
                SecilenFakulteId = fakulteId,
                SecilenBolumId = bolumId
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> DersEkle(Ders model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            if (await _db.Dersler.AnyAsync(d => d.Kod == model.Kod))
            {
                TempData["Hata"] = "Bu ders kodu zaten mevcut.";
                return RedirectToAction("Dersler");
            }

            _db.Dersler.Add(model);
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Ders başarıyla eklendi.";
            return RedirectToAction("Dersler");
        }

        [HttpPost]
        public async Task<IActionResult> DersDuzenle(Ders model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var ders = await _db.Dersler.FindAsync(model.Id);
            if (ders != null)
            {
                ders.Kod = model.Kod;
                ders.Ad = model.Ad;
                ders.Kredi = model.Kredi;
                ders.HaftalikSaat = model.HaftalikSaat;
                ders.BolumId = model.BolumId;
                ders.OgretimElemaniId = model.OgretimElemaniId;
                ders.Durum = model.Durum;
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Ders güncellendi.";
            }
            return RedirectToAction("Dersler");
        }

        [HttpPost]
        public async Task<IActionResult> DersSil(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var ders = await _db.Dersler.FindAsync(id);
            if (ders != null)
            {
                _db.Dersler.Remove(ders);
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Ders silindi.";
            }
            return RedirectToAction("Dersler");
        }

        // ─── DERSLİKLER ──────────────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> DerslerExcelSablon()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Dersler");

            var headers = new[]
            {
                "Kod",
                "Ad",
                "Kredi",
                "Haftalik Saat",
                "Teo Saat",
                "Lab Saat",
                "Uyg Saat",
                "Bolum",
                "Ogretim Elemani",
                "Durum"
            };

            for (var i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
                ws.Cell(1, i + 1).Style.Font.Bold = true;
                ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#DBEAFE");
            }

            ws.Cell(2, 1).Value = "BLM101";
            ws.Cell(2, 2).Value = "Programlama Temelleri";
            ws.Cell(2, 3).Value = 3;
            ws.Cell(2, 4).Value = 3;
            ws.Cell(2, 5).Value = 2;
            ws.Cell(2, 6).Value = 0;
            ws.Cell(2, 7).Value = 1;
            ws.Cell(2, 8).Value = "Bilgisayar Mühendisliği";
            ws.Cell(2, 9).Value = "Dr. Ayşe Kaya";
            ws.Cell(2, 10).Value = "Aktif";

            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Dersler_Sablon_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        [HttpGet]
        public async Task<IActionResult> DerslerExcelExport(string? ara, int? fakulteId, int? bolumId)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var query = _db.Dersler
                .AsNoTracking()
                .Include(d => d.Bolum).ThenInclude(b => b!.Fakulte)
                .Include(d => d.OgretimElemani)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(ara))
            {
                query = query.Where(d => d.Kod.Contains(ara) || d.Ad.Contains(ara));
            }

            if (fakulteId.HasValue)
            {
                query = query.Where(d => d.Bolum != null && d.Bolum.FakulteId == fakulteId);
            }

            if (bolumId.HasValue)
            {
                query = query.Where(d => d.BolumId == bolumId);
            }

            var dersler = await query.OrderBy(d => d.Kod).ToListAsync();

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("Dersler");

            var headers = new[]
            {
                "Kod",
                "Ad",
                "Kredi",
                "Haftalik Saat",
                "Bolum",
                "Fakulte",
                "Ogretim Elemani",
                "Durum"
            };

            for (var i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
                ws.Cell(1, i + 1).Style.Font.Bold = true;
                ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#DBEAFE");
            }

            var row = 2;
            foreach (var ders in dersler)
            {
                ws.Cell(row, 1).Value = ders.Kod;
                ws.Cell(row, 2).Value = ders.Ad;
                ws.Cell(row, 3).Value = ders.Kredi;
                ws.Cell(row, 4).Value = ders.HaftalikSaat;
                ws.Cell(row, 5).Value = ders.Bolum?.Ad ?? string.Empty;
                ws.Cell(row, 6).Value = ders.Bolum?.Fakulte?.Ad ?? string.Empty;
                ws.Cell(row, 7).Value = ders.OgretimElemani?.AdSoyad ?? string.Empty;
                ws.Cell(row, 8).Value = ders.Durum.ToString();
                row++;
            }

            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Dersler_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DerslerExcelImport(IFormFile? excelFile)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            if (excelFile == null || excelFile.Length == 0)
            {
                TempData["Hata"] = "Lutfen bir Excel dosyasi secin.";
                return RedirectToAction("Dersler");
            }

            var extension = Path.GetExtension(excelFile.FileName).ToLowerInvariant();
            if (extension is not ".xlsx" and not ".xlsm")
            {
                TempData["Hata"] = "Sadece .xlsx veya .xlsm dosyalari kabul edilir.";
                return RedirectToAction("Dersler");
            }

            using var stream = new MemoryStream();
            await excelFile.CopyToAsync(stream);
            stream.Position = 0;

            using var workbook = new XLWorkbook(stream);
            var worksheet = workbook.Worksheets.FirstOrDefault();
            if (worksheet == null || worksheet.FirstRowUsed() == null)
            {
                TempData["Hata"] = "Excel dosyasi bos.";
                return RedirectToAction("Dersler");
            }

            var headerRow = worksheet.FirstRowUsed()!;
            var headers = BuildHeaderMap(headerRow);

            if (!TryFindColumn(headers, out _, "Kod", "Ders Kodu", "DERS_KOD", "OPTIKKOD"))
            {
                TempData["Hata"] = "Excel dosyasında 'Kod' sütunu bulunamadı.";
                return RedirectToAction("Dersler");
            }

            if (!TryFindColumn(headers, out _, "Ad", "Ders Adı", "DERS_ADI", "DERSADI"))
            {
                TempData["Hata"] = "Excel dosyasında 'Ad' sütunu bulunamadı.";
                return RedirectToAction("Dersler");
            }

            var bolumler = await _db.Bolumler.AsNoTracking().ToListAsync();
            var ogretimElemanlari = await _db.Kullanicilar
                .AsNoTracking()
                .Where(k => k.Rol == KullaniciRol.ÖğretimElemanı)
                .ToListAsync();

            Func<string, Bolum?> bolumBul = value =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    return null;

                if (int.TryParse(value, out var bolumId))
                    return bolumler.FirstOrDefault(b => b.Id == bolumId);

                return bolumler.FirstOrDefault(b =>
                    string.Equals(b.Ad, value, StringComparison.OrdinalIgnoreCase) ||
                    NormalizeExcelHeader(b.Ad) == NormalizeExcelHeader(value));
            };

            Func<string, Kullanici?> ogretmenBul = value =>
            {
                if (string.IsNullOrWhiteSpace(value))
                    return null;

                if (int.TryParse(value, out var ogretmenId))
                    return ogretimElemanlari.FirstOrDefault(k => k.Id == ogretmenId);

                return ogretimElemanlari.FirstOrDefault(k =>
                    string.Equals(k.AdSoyad, value, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(k.Eposta, value, StringComparison.OrdinalIgnoreCase) ||
                    NormalizeExcelHeader(k.AdSoyad) == NormalizeExcelHeader(value));
            };

            var added = 0;
            var updated = 0;

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                var kod = GetCellText(row, headers, "Kod", "Ders Kodu", "DERS_KOD", "OPTIKKOD");
                var ad = GetCellText(row, headers, "Ad", "Ders Adı", "DERS_ADI", "DERSADI");

                if (string.IsNullOrWhiteSpace(kod) || string.IsNullOrWhiteSpace(ad))
                    continue;

                var kredi = GetCellInt(row, headers, "Kredi", "AKTS", "ECTS") ?? 0;

                var haftalikSaat = GetCellInt(row, headers, "Haftalik Saat", "Haftalık Saat", "HaftalikSaat");
                if (!haftalikSaat.HasValue)
                {
                    var teo = GetCellInt(row, headers, "Teo Saat", "Teorik Saat", "Teo", "TEO_SAAT") ?? 0;
                    var lab = GetCellInt(row, headers, "Lab Saat", "Laboratuvar Saat", "Lab", "LAB_SAAT") ?? 0;
                    var uyg = GetCellInt(row, headers, "Uyg Saat", "Uygulama Saat", "Uyg", "UYG_SAAT") ?? 0;
                    haftalikSaat = teo + lab + uyg;
                }

                var bolum = bolumBul(GetCellText(row, headers, "Bolum", "Bölüm", "Bolum Adi", "Bölüm Adı") ?? string.Empty);
                var ogretmen = ogretmenBul(GetCellText(row, headers, "Ogretim Elemani", "Öğretim Elemanı", "Hoca", "Ogretmen", "Öğretmen") ?? string.Empty);

                var durumMetni = GetCellText(row, headers, "Durum", "Status", "State");
                var durum = ParseDersDurum(durumMetni);
                if (ogretmen == null && durum == DersDurum.Aktif)
                {
                    durum = DersDurum.Öğretmensiz;
                }

                var mevcut = await _db.Dersler.FirstOrDefaultAsync(d => d.Kod == kod);
                if (mevcut == null)
                {
                    _db.Dersler.Add(new Ders
                    {
                        Kod = kod,
                        Ad = ad,
                        Kredi = kredi,
                        HaftalikSaat = haftalikSaat ?? 0,
                        BolumId = bolum?.Id,
                        OgretimElemaniId = ogretmen?.Id,
                        Durum = durum
                    });
                    added++;
                }
                else
                {
                    mevcut.Ad = ad;
                    mevcut.Kredi = kredi;
                    mevcut.HaftalikSaat = haftalikSaat ?? mevcut.HaftalikSaat;
                    mevcut.BolumId = bolum?.Id;
                    mevcut.OgretimElemaniId = ogretmen?.Id;
                    mevcut.Durum = durum;
                    updated++;
                }
            }

            await _db.SaveChangesAsync();
            TempData["Basari"] = $"Excel import tamamlandi. {added} yeni ders eklendi, {updated} ders guncellendi.";
            return RedirectToAction("Dersler");
        }

        [HttpGet]
        public async Task<IActionResult> OgretimYuku(string? ara)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var vm = new OgretimYukuViewModel
            {
                Satirlar = await BuildOgretimYukuSatirlariAsync(ara),
                AramaMetni = ara,
                AktifDonem = await _db.Donemler.AsNoTracking().FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif),
                OlusturmaTarihi = DateTime.Now
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> OgretimYukuExcel(string? ara)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var vm = new OgretimYukuViewModel
            {
                Satirlar = await BuildOgretimYukuSatirlariAsync(ara),
                AramaMetni = ara,
                AktifDonem = await _db.Donemler.AsNoTracking().FirstOrDefaultAsync(d => d.Durum == DonemDurum.Aktif),
                OlusturmaTarihi = DateTime.Now
            };

            using var workbook = new XLWorkbook();
            var ws = workbook.Worksheets.Add("OgretimYuku");

            var headers = new[]
            {
                "Ad Soyad",
                "Bolum",
                "Limit Saat",
                "Toplam Ders Saati",
                "Zorunlu Saat",
                "Ek Ders Saat",
                "Ders Sayisi",
                "Kredi Toplam",
                "Arastirma Gorevlisi"
            };

            for (var i = 0; i < headers.Length; i++)
            {
                ws.Cell(1, i + 1).Value = headers[i];
                ws.Cell(1, i + 1).Style.Font.Bold = true;
                ws.Cell(1, i + 1).Style.Fill.BackgroundColor = XLColor.FromHtml("#DBEAFE");
            }

            var row = 2;
            foreach (var satir in vm.Satirlar)
            {
                ws.Cell(row, 1).Value = satir.AdSoyad;
                ws.Cell(row, 2).Value = satir.BolumAd ?? string.Empty;
                ws.Cell(row, 3).Value = satir.LimitSaat;
                ws.Cell(row, 4).Value = satir.ToplamDersSaati;
                ws.Cell(row, 5).Value = satir.ZorunluSaat;
                ws.Cell(row, 6).Value = satir.EkDersSaat;
                ws.Cell(row, 7).Value = satir.DersSayisi;
                ws.Cell(row, 8).Value = satir.KrediToplam;
                ws.Cell(row, 9).Value = satir.ArastirmaGorevlisi ? "Evet" : "Hayir";
                row++;
            }

            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(1);

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"OgretimYuku_{DateTime.Now:yyyyMMdd_HHmm}.xlsx");
        }

        public async Task<IActionResult> Derslikler()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var derslikler = await _db.Derslikler.AsNoTracking().ToListAsync();
            return View(derslikler);
        }

        [HttpPost]
        public async Task<IActionResult> DerslikEkle(Derslik model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            if (await _db.Derslikler.AnyAsync(d => d.Kod == model.Kod))
            {
                TempData["Hata"] = "Bu derslik kodu zaten mevcut.";
                return RedirectToAction("Derslikler");
            }

            _db.Derslikler.Add(model);
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Derslik eklendi.";
            return RedirectToAction("Derslikler");
        }

        [HttpPost]
        public async Task<IActionResult> DerslikDuzenle(Derslik model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var derslik = await _db.Derslikler.FindAsync(model.Id);
            if (derslik != null)
            {
                derslik.Kod = model.Kod;
                derslik.Kapasite = model.Kapasite;
                derslik.Bina = model.Bina;
                derslik.Tur = model.Tur;
                derslik.Durum = model.Durum;
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Derslik güncellendi.";
            }
            return RedirectToAction("Derslikler");
        }

        [HttpPost]
        public async Task<IActionResult> DerslikSil(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var derslik = await _db.Derslikler.FindAsync(id);
            if (derslik != null)
            {
                _db.Derslikler.Remove(derslik);
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Derslik silindi.";
            }
            return RedirectToAction("Derslikler");
        }

        // ─── KULLANICILAR ─────────────────────────────────────────────────────────
        public async Task<IActionResult> Kullanicilar(string? ara, KullaniciRol? rol)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var query = _db.Kullanicilar.Include(k => k.Bolum).AsQueryable();

            if (!string.IsNullOrEmpty(ara))
                query = query.Where(k => k.AdSoyad.Contains(ara) || k.Eposta.Contains(ara));

            if (rol.HasValue)
                query = query.Where(k => k.Rol == rol);

            var vm = new KullanicilarViewModel
            {
                Kullanicilar = await query.OrderBy(k => k.AdSoyad).ToListAsync(),
                Bolumler = await _db.Bolumler.Include(b => b.Fakulte).ToListAsync(),
                AramaMetni = ara,
                SecilenRol = rol
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> KullaniciEkle(Kullanici model, string sifre)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            if (await _db.Kullanicilar.AnyAsync(k => k.Eposta == model.Eposta))
            {
                TempData["Hata"] = "Bu e-posta adresi zaten kayıtlı.";
                return RedirectToAction("Kullanicilar");
            }

            model.SifreHash = BCrypt.Net.BCrypt.HashPassword(sifre);
            model.OlusturmaTarihi = DateTime.Now;
            _db.Kullanicilar.Add(model);
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Kullanıcı eklendi.";
            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        public async Task<IActionResult> KullaniciDuzenle(int id, string adSoyad, string? unvan, string eposta, KullaniciRol rol, int? bolumId, string? ogrenciNo, bool aktif)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var kullanici = await _db.Kullanicilar.FindAsync(id);
            if (kullanici != null)
            {
                kullanici.AdSoyad = adSoyad;
                kullanici.Unvan = unvan;
                kullanici.Eposta = eposta;
                kullanici.Rol = rol;
                kullanici.BolumId = bolumId;
                kullanici.OgrenciNo = ogrenciNo;
                kullanici.Aktif = aktif;
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Kullanıcı güncellendi.";
            }
            return RedirectToAction("Kullanicilar");
        }

        [HttpPost]
        public async Task<IActionResult> KullaniciSil(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var kullanici = await _db.Kullanicilar.FindAsync(id);
            if (kullanici != null && kullanici.Rol != KullaniciRol.Admin)
            {
                _db.Kullanicilar.Remove(kullanici);
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Kullanıcı silindi.";
            }
            return RedirectToAction("Kullanicilar");
        }

        // ─── TALEPLER ─────────────────────────────────────────────────────────────
        public async Task<IActionResult> Talepler()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var vm = new TaleplerViewModel
            {
                BekleyenTalepler = await _db.Talepler
                    .Include(t => t.Kullanici)
                    .Include(t => t.Ders)
                    .Where(t => t.Durum == TalepDurum.Bekliyor)
                    .OrderByDescending(t => t.OlusturmaTarihi)
                    .ToListAsync(),

                ReddedilenTalepler = await _db.Talepler
                    .Include(t => t.Kullanici)
                    .Include(t => t.Ders)
                    .Where(t => t.Durum == TalepDurum.SistemReddetti)
                    .OrderByDescending(t => t.OlusturmaTarihi)
                    .ToListAsync()
            };

            return View(vm);
        }

        [HttpPost]
        public async Task<IActionResult> TalepOnayla(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var talep = await _db.Talepler.Include(t => t.Ders).Include(t => t.Kullanici).FirstOrDefaultAsync(t => t.Id == id);
            if (talep != null)
            {
                var sonuc = await TryOnaylaTalepAsync(
                    talep,
                    HttpContext.Session.GetString("UserName"),
                    $"Admin tarafından onaylandı. {talep.Aciklama}");

                TempData[sonuc.Success ? "Basari" : "Hata"] = sonuc.Success
                    ? "Talep onaylandı ve gerekiyorsa programa işlendi."
                    : sonuc.Message;
            }
            return RedirectToAction("Talepler");
        }

        [HttpPost]
        public async Task<IActionResult> TalepReddet(int id, string redNedeni)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var talep = await _db.Talepler.Include(t => t.Ders).Include(t => t.Kullanici).FirstOrDefaultAsync(t => t.Id == id);
            if (talep != null)
            {
                talep.Durum = TalepDurum.AdminReddetti;
                talep.RedNedeni = redNedeni;
                talep.IslemTarihi = DateTime.Now;
                talep.IslemYapan = HttpContext.Session.GetString("UserName");

                _db.LogKayitlari.Add(new LogKaydi
                {
                    Baslik = $"{talep.Ders?.Kod} · talep reddedildi",
                    Aciklama = $"Admin tarafından reddedildi. Neden: {redNedeni}",
                    Durum = LogDurum.AdminReddetti,
                    KullaniciAdi = talep.Kullanici?.AdSoyad,
                    DersKodu = talep.Ders?.Kod,
                    Tarih = DateTime.Now
                });

                await _db.SaveChangesAsync();
                TempData["Basari"] = "Talep reddedildi.";
            }
            return RedirectToAction("Talepler");
        }

        [HttpPost]
        public async Task<IActionResult> TumunuOnayla()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var bekleyenler = await _db.Talepler
                .Include(t => t.Ders).Include(t => t.Kullanici)
                .Where(t => t.Durum == TalepDurum.Bekliyor).ToListAsync();

            var basariliSayisi = 0;
            var basarisizMesajlar = new List<string>();

            foreach (var talep in bekleyenler)
            {
                var sonuc = await TryOnaylaTalepAsync(
                    talep,
                    HttpContext.Session.GetString("UserName"),
                    "Toplu onay ile onaylandı.");

                if (sonuc.Success)
                {
                    basariliSayisi++;
                }
                else
                {
                    basarisizMesajlar.Add($"{talep.Ders?.Kod ?? "Talep"}: {sonuc.Message}");
                }
            }

            if (basariliSayisi > 0)
            {
                TempData["Basari"] = $"{basariliSayisi} talep onaylandı.";
            }

            if (basarisizMesajlar.Count > 0)
            {
                TempData["Hata"] = string.Join(" | ", basarisizMesajlar);
            }

            return RedirectToAction("Talepler");
        }

        // ─── DUYURULAR ────────────────────────────────────────────────────────────
        public async Task<IActionResult> Duyurular(string? ara, DuyuruHedef? hedef)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var query = _db.Duyurular.Where(d => d.Aktif).AsQueryable();

            if (!string.IsNullOrEmpty(ara))
                query = query.Where(d => d.Baslik.Contains(ara) || d.Icerik.Contains(ara));

            if (hedef.HasValue)
                query = query.Where(d => d.HedefKitle == hedef);

            return View(await query.OrderByDescending(d => d.OlusturmaTarihi).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> DuyuruEkle(Duyuru model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            model.OlusturmaTarihi = DateTime.Now;
            _db.Duyurular.Add(model);
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Duyuru yayınlandı.";
            return RedirectToAction("Duyurular");
        }

        [HttpPost]
        public async Task<IActionResult> DuyuruDuzenle(Duyuru model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var duyuru = await _db.Duyurular.FindAsync(model.Id);
            if (duyuru != null)
            {
                duyuru.Baslik = model.Baslik;
                duyuru.Icerik = model.Icerik;
                duyuru.HedefKitle = model.HedefKitle;
                duyuru.Oncelik = model.Oncelik;
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Duyuru güncellendi.";
            }
            return RedirectToAction("Duyurular");
        }

        [HttpPost]
        public async Task<IActionResult> DuyuruSil(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var duyuru = await _db.Duyurular.FindAsync(id);
            if (duyuru != null)
            {
                duyuru.Aktif = false;
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Duyuru silindi.";
            }
            return RedirectToAction("Duyurular");
        }

        // ─── LOG KAYITLARI ────────────────────────────────────────────────────────
        public async Task<IActionResult> LogKayitlari(string? ara, LogDurum? durum, string? tarih)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var query = _db.LogKayitlari.AsQueryable();

            if (!string.IsNullOrEmpty(ara))
                query = query.Where(l => l.Baslik.Contains(ara) || (l.KullaniciAdi != null && l.KullaniciAdi.Contains(ara)) || (l.DersKodu != null && l.DersKodu.Contains(ara)));

            if (durum.HasValue)
                query = query.Where(l => l.Durum == durum);

            if (tarih == "bugun")
                query = query.Where(l => l.Tarih.Date == DateTime.Today);
            else if (tarih == "haftaici")
                query = query.Where(l => l.Tarih >= DateTime.Today.AddDays(-7));

            return View(await query.OrderByDescending(l => l.Tarih).ToListAsync());
        }

        // ─── DÖNEM YÖNETİMİ ───────────────────────────────────────────────────────
        public async Task<IActionResult> Donemler()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            return View(await _db.Donemler.OrderByDescending(d => d.BaslangicTarihi).ToListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> DonemEkle(Donem model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            _db.Donemler.Add(model);
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Dönem oluşturuldu.";
            return RedirectToAction("Donemler");
        }

        [HttpPost]
        public async Task<IActionResult> DonemDuzenle(Donem model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var donem = await _db.Donemler.FindAsync(model.Id);
            if (donem != null)
            {
                donem.Ad = model.Ad;
                donem.AkademikYil = model.AkademikYil;
                donem.BaslangicTarihi = model.BaslangicTarihi;
                donem.BitisTarihi = model.BitisTarihi;
                donem.Durum = model.Durum;
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Dönem güncellendi.";
            }
            return RedirectToAction("Donemler");
        }

        [HttpPost]
        public async Task<IActionResult> DonemSil(int id)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var donem = await _db.Donemler.FindAsync(id);
            if (donem != null && donem.Durum != DonemDurum.Aktif)
            {
                _db.Donemler.Remove(donem);
                await _db.SaveChangesAsync();
                TempData["Basari"] = "Dönem silindi.";
            }
            else
            {
                TempData["Hata"] = "Aktif dönem silinemez.";
            }
            return RedirectToAction("Donemler");
        }

        // ─── AYARLAR ──────────────────────────────────────────────────────────────
        public async Task<IActionResult> Ayarlar()
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var ayar = await _db.SistemAyarlari.FirstOrDefaultAsync() ?? new SistemAyar();
            return View(ayar);
        }

        [HttpPost]
        public async Task<IActionResult> AyarKaydet(SistemAyar model)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            var ayar = await _db.SistemAyarlari.FirstOrDefaultAsync();
            if (ayar == null)
            {
                _db.SistemAyarlari.Add(model);
            }
            else
            {
                ayar.KurumAdi = model.KurumAdi;
                ayar.EpostaUzantisi = model.EpostaUzantisi;
                ayar.TalepYanitSuresi = model.TalepYanitSuresi;
                ayar.GunlukMaxDersSaati = model.GunlukMaxDersSaati;
                ayar.OtomatikCakismaKontrol = model.OtomatikCakismaKontrol;
            }
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Ayarlar kaydedildi.";
            return RedirectToAction("Ayarlar");
        }

        [HttpPost]
        public async Task<IActionResult> SifreDegistir(string mevcutSifre, string yeniSifre, string yeniSifreTekrar)
        {
            var auth = CheckAuth();
            if (auth != null) return auth;

            if (yeniSifre != yeniSifreTekrar)
            {
                TempData["Hata"] = "Yeni şifreler eşleşmiyor.";
                return RedirectToAction("Ayarlar");
            }

            var userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var kullanici = await _db.Kullanicilar.FindAsync(userId);

            if (kullanici == null || !BCrypt.Net.BCrypt.Verify(mevcutSifre, kullanici.SifreHash))
            {
                TempData["Hata"] = "Mevcut şifre hatalı.";
                return RedirectToAction("Ayarlar");
            }

            kullanici.SifreHash = BCrypt.Net.BCrypt.HashPassword(yeniSifre);
            await _db.SaveChangesAsync();
            TempData["Basari"] = "Şifre güncellendi.";
            return RedirectToAction("Ayarlar");
        }

        // ─── API ENDPOINTS (AJAX) ─────────────────────────────────────────────────
        [HttpGet]
        public async Task<IActionResult> GetBolumler(int fakulteId)
        {
            var bolumler = await _db.Bolumler
                .Where(b => b.FakulteId == fakulteId)
                .Select(b => new { b.Id, b.Ad })
                .ToListAsync();
            return Json(bolumler);
        }

        [HttpGet]
        public async Task<IActionResult> GetSubeler(int bolumId)
        {
            var subeler = await _db.Subeler
                .Where(s => s.BolumId == bolumId)
                .Select(s => new { s.Id, s.Ad })
                .ToListAsync();
            return Json(subeler);
        }
    }
}
