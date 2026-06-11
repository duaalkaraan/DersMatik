using DersMatik.Models;

namespace DersMatik.Models.ViewModels
{
    public class DashboardViewModel
    {
        public int ToplamOgrenci { get; set; }
        public int AktifDers { get; set; }
        public int OgretimElemaniSayisi { get; set; }
        public int BekleyenTalepSayisi { get; set; }
        public int DuyuruSayisi { get; set; }
        public int DoluDerslikSayisi { get; set; }
        public int ToplamDerslik { get; set; }
        public Donem? AktifDonem { get; set; }
        public List<Talep> BekleyenTalepler { get; set; } = new();
        public List<Duyuru> SonDuyurular { get; set; } = new();
        public List<Bolum> BolumDoluluklari { get; set; } = new();
        public Talep? CakismaUyarisi { get; set; }

        public int DerslikDolulukYuzdesi => ToplamDerslik > 0
            ? (int)Math.Round((double)DoluDerslikSayisi / ToplamDerslik * 100)
            : 0;
    }

    public class DersProgramiViewModel
    {
        public Donem? AktifDonem { get; set; }
        public List<DersSaati> DersSaatleri { get; set; } = new();
        public List<Fakulte> Fakulteler { get; set; } = new();
        public List<Ders> Dersler { get; set; } = new();
        public List<Derslik> Derslikler { get; set; } = new();
        public List<Kullanici> OgretimElemanlari { get; set; } = new();
        public List<Donem> Donemler { get; set; } = new();
        public int? SecilenFakulteId { get; set; }
        public int? SecilenBolumId { get; set; }
        public int? SecilenSubeId { get; set; }

        public DersSaati? GetCell(Gun gun, int saat)
        {
            return DersSaatleri.FirstOrDefault(ds =>
                ds.Gun == gun &&
                ds.BaslangicSaati.Hours <= saat &&
                ds.BaslangicSaati.Hours + ds.SureSaat > saat);
        }
    }

    public class DerslerViewModel
    {
        public List<Ders> Dersler { get; set; } = new();
        public List<Fakulte> Fakulteler { get; set; } = new();
        public List<Kullanici> OgretimElemanlari { get; set; } = new();
        public string? AramaMetni { get; set; }
        public int? SecilenFakulteId { get; set; }
        public int? SecilenBolumId { get; set; }
    }

    public class KullanicilarViewModel
    {
        public List<Kullanici> Kullanicilar { get; set; } = new();
        public List<Bolum> Bolumler { get; set; } = new();
        public string? AramaMetni { get; set; }
        public KullaniciRol? SecilenRol { get; set; }
    }

    public class TaleplerViewModel
    {
        public List<Talep> BekleyenTalepler { get; set; } = new();
        public List<Talep> ReddedilenTalepler { get; set; } = new();
    }
}
