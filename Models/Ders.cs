using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class Ders
    {
        public int Id { get; set; }

        [Required, MaxLength(20)]
        [Display(Name = "Ders Kodu")]
        public string Kod { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        [Display(Name = "Ders Adı")]
        public string Ad { get; set; } = string.Empty;

        [Display(Name = "Kredi")]
        public int Kredi { get; set; } = 3;

        [Display(Name = "Haftalık Saat")]
        public int HaftalikSaat { get; set; } = 3;

        public int? BolumId { get; set; }
        public Bolum? Bolum { get; set; }

        [Display(Name = "Öğretim Elemanı")]
        public int? OgretimElemaniId { get; set; }
        public Kullanici? OgretimElemani { get; set; }

        [Display(Name = "Durum")]
        public DersDurum Durum { get; set; } = DersDurum.Aktif;

        public ICollection<DersSaati> DersSaatleri { get; set; } = new List<DersSaati>();
    }

    public enum DersDurum
    {
        Aktif,
        Beklemede,
        Öğretmensiz,
        Pasif
    }
}
