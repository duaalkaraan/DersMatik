using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class LogKaydi
    {
        public int Id { get; set; }

        [Required, MaxLength(300)]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [MaxLength(1000)]
        [Display(Name = "Açıklama")]
        public string? Aciklama { get; set; }

        [Display(Name = "Durum")]
        public LogDurum Durum { get; set; } = LogDurum.Onaylandı;

        [MaxLength(150)]
        [Display(Name = "Kullanıcı")]
        public string? KullaniciAdi { get; set; }

        [MaxLength(50)]
        [Display(Name = "Ders Kodu")]
        public string? DersKodu { get; set; }

        public DateTime Tarih { get; set; } = DateTime.Now;
    }

    public enum LogDurum
    {
        Onaylandı,
        [Display(Name = "Admin Reddetti")]
        AdminReddetti,
        [Display(Name = "Sistem Reddetti")]
        SistemReddetti,
        [Display(Name = "Sistem")]
        Sistem
    }
}
