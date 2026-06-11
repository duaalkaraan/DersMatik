using System.Collections.Generic;
using DersMatik.Models;

namespace DersMatik.ViewModels
{
    // 1. Dashboard Ekranı İçin
    public class DashboardViewModel
    {
        public int ToplamOgrenci { get; set; }
        public int AktifDers { get; set; }
        public int OgretimElemaniSayisi { get; set; }
        public int BekleyenTalepSayisi { get; set; }
        public int DuyuruSayisi { get; set; }
        public int DoluDerslikSayisi { get; set; }
        public int ToplamDerslik { get; set; }

        public List<Talep> BekleyenTalepler { get; set; }
        public List<Duyuru> SonDuyurular { get; set; }
        public List<Bolum> BolumDoluluklari { get; set; }

        public Donem? AktifDonem { get; set; }
        public Talep? CakismaUyarisi { get; set; }

        // Doluluk yüzdesini hesaplamak için yardımcı özellik (Önceki UI kodunda kullanılmıştı)
        public int DerslikDolulukYuzdesi => ToplamDerslik > 0 ? (DoluDerslikSayisi * 100) / ToplamDerslik : 0;
    }

    // 2. Ders Programı Ekranı İçin
    public class DersProgramiViewModel
    {
        public Donem? AktifDonem { get; set; }
        public List<DersSaati> DersSaatleri { get; set; }
        public List<Fakulte> Fakulteler { get; set; }
        public List<Ders> Dersler { get; set; }
        public List<Derslik> Derslikler { get; set; }
        public List<Kullanici> OgretimElemanlari { get; set; }
        public List<Donem> Donemler { get; set; }

        public int? SecilenFakulteId { get; set; }
        public int? SecilenBolumId { get; set; }
        public int? SecilenSubeId { get; set; }
    }

    // 3. Dersler Yönetimi Ekranı İçin
    public class DerslerViewModel
    {
        public List<Ders> Dersler { get; set; }
        public List<Fakulte> Fakulteler { get; set; }
        public List<Kullanici> OgretimElemanlari { get; set; }

        public string? AramaMetni { get; set; }
        public int? SecilenFakulteId { get; set; }
        public int? SecilenBolumId { get; set; }
    }

    // 4. Kullanıcılar Yönetimi Ekranı İçin
    public class KullanicilarViewModel
    {
        public List<Kullanici> Kullanicilar { get; set; }
        public List<Bolum> Bolumler { get; set; }

        public string? AramaMetni { get; set; }
        public KullaniciRol? SecilenRol { get; set; }
    }

    // 5. Talepler Yönetimi Ekranı İçin
    public class TaleplerViewModel
    {
        public List<Talep> BekleyenTalepler { get; set; }
        public List<Talep> ReddedilenTalepler { get; set; }
    }

    // 6. Öğretim Yükü Raporu İçin
    public class OgretimYukuViewModel
    {
        public List<OgretimYukuSatiriViewModel> Satirlar { get; set; }
        public string? AramaMetni { get; set; }
        public Donem? AktifDonem { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }

    public class OgretimYukuSatiriViewModel
    {
        public int OgretimElemaniId { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? BolumAd { get; set; }
        public int LimitSaat { get; set; }
        public int ToplamDersSaati { get; set; }
        public int ZorunluSaat { get; set; }
        public int EkDersSaat { get; set; }
        public int DersSayisi { get; set; }
        public int KrediToplam { get; set; }
        public bool ArastirmaGorevlisi { get; set; }
    }
}
