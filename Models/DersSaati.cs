using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class DersSaati
    {
        public int Id { get; set; }

        [Required]
        public int DersId { get; set; }
        public Ders Ders { get; set; } = null!;

        [Required]
        public int DerslikId { get; set; }
        public Derslik Derslik { get; set; } = null!;

        [Required]
        public int OgretimElemaniId { get; set; }
        public Kullanici OgretimElemani { get; set; } = null!;

        [Required]
        public int DonemId { get; set; }
        public Donem Donem { get; set; } = null!;

        public int? SubeId { get; set; }
        public Sube? Sube { get; set; }

        [Display(Name = "Gün")]
        public Gun Gun { get; set; }

        [Required]
        [Display(Name = "Başlangıç Saati")]
        public TimeSpan BaslangicSaati { get; set; }

        [Display(Name = "Süre (saat)")]
        public int SureSaat { get; set; } = 1;

        [Display(Name = "Durum")]
        public DersSaatiDurum Durum { get; set; } = DersSaatiDurum.Aktif;
    }

    public enum Gun
    {
        Pazartesi = 1,
        Salı = 2,
        Çarşamba = 3,
        Perşembe = 4,
        Cuma = 5
    }

    public enum DersSaatiDurum
    {
        Aktif,
        Beklemede,
        İptal
    }
}
