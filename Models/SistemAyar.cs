using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class SistemAyar
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Kurum Adı")]
        public string KurumAdi { get; set; } = "Örnek Üniversitesi";

        [MaxLength(50)]
        [Display(Name = "Akademik E-posta Uzantısı")]
        public string EpostaUzantisi { get; set; } = "@uni.edu.tr";

        [Display(Name = "Talep Yanıt Süresi (saat)")]
        public int TalepYanitSuresi { get; set; } = 48;

        [Display(Name = "Günlük Max Ders Saati")]
        public int GunlukMaxDersSaati { get; set; } = 8;

        [Display(Name = "Otomatik Çakışma Kontrolü")]
        public bool OtomatikCakismaKontrol { get; set; } = true;
    }
}
