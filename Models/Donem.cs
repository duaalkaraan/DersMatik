using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class Donem
    {
        public int Id { get; set; }

        [Required, MaxLength(100)]
        [Display(Name = "Dönem Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required, MaxLength(20)]
        [Display(Name = "Akademik Yıl")]
        public string AkademikYil { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Başlangıç Tarihi")]
        [DataType(DataType.Date)]
        public DateTime BaslangicTarihi { get; set; }

        [Required]
        [Display(Name = "Bitiş Tarihi")]
        [DataType(DataType.Date)]
        public DateTime BitisTarihi { get; set; }

        [Display(Name = "Durum")]
        public DonemDurum Durum { get; set; } = DonemDurum.Planlandı;

        public ICollection<DersSaati> DersSaatleri { get; set; } = new List<DersSaati>();
    }

    public enum DonemDurum
    {
        Aktif,
        Planlandı,
        Arşiv
    }
}
