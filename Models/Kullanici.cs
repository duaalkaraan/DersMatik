using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class Kullanici
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        [Display(Name = "Ad Soyad")]
        public string AdSoyad { get; set; } = string.Empty;

        [MaxLength(100)]
        [Display(Name = "Unvan")]
        public string? Unvan { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "E-posta")]
        [EmailAddress]
        public string Eposta { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Rol")]
        public KullaniciRol Rol { get; set; } = KullaniciRol.Öğrenci;

        [MaxLength(20)]
        [Display(Name = "Öğrenci No")]
        public string? OgrenciNo { get; set; }

        public int? BolumId { get; set; }
        public Bolum? Bolum { get; set; }

        [Required]
        [Display(Name = "Şifre (Hash)")]
        public string SifreHash { get; set; } = string.Empty;

        [Display(Name = "Durum")]
        public bool Aktif { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public ICollection<DersSaati> DersSaatleri { get; set; } = new List<DersSaati>();
        public ICollection<Talep> Talepler { get; set; } = new List<Talep>();
    }

    public enum KullaniciRol
    {
        Admin,
        [Display(Name = "Öğretim Elemanı")]
        ÖğretimElemanı,
        Öğrenci
    }
}
