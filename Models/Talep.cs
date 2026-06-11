using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class Talep
    {
        public int Id { get; set; }

        [Required]
        public int KullaniciId { get; set; }
        public Kullanici Kullanici { get; set; } = null!;

        [Required]
        public int DersId { get; set; }
        public Ders Ders { get; set; } = null!;

        [Required, MaxLength(500)]
        [Display(Name = "Talep Açıklaması")]
        public string Aciklama { get; set; } = string.Empty;

        [Display(Name = "Talep Türü")]
        public TalepTur Tur { get; set; } = TalepTur.SaatDegisiklik;

        [Display(Name = "Durum")]
        public TalepDurum Durum { get; set; } = TalepDurum.Bekliyor;

        [MaxLength(500)]
        [Display(Name = "Red Nedeni")]
        public string? RedNedeni { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
        public DateTime? IslemTarihi { get; set; }

        [MaxLength(100)]
        [Display(Name = "İşlemi Yapan")]
        public string? IslemYapan { get; set; }
    }

    public enum TalepTur
    {
        [Display(Name = "Saat Değişikliği")]
        SaatDegisiklik,

        [Display(Name = "Derslik Talebi")]
        DerslikTalebi,

        [Display(Name = "Yeni Ders Ekleme")]
        YeniDersEkleme,

        // --- YENİ EKLENEN KISIM BURASI ---
        [Display(Name = "Öğrenci Talebi / Mesaj")]
        Diger
    }

    public enum TalepDurum
    {
        Bekliyor,
        Onaylandı,
        [Display(Name = "Admin Reddetti")]
        AdminReddetti,
        [Display(Name = "Sistem Reddetti")]
        SistemReddetti
    }
}