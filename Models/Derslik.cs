using System.ComponentModel.DataAnnotations;
namespace DersMatik.Models
{
    public class Derslik
    {
        public int Id { get; set; }
        [Required, MaxLength(20)]
        [Display(Name = "Derslik Kodu")]
        public string Kod { get; set; } = string.Empty;
        
        [Display(Name = "Derslik Adı")]
        public string Ad => Kod; // Geriye dönük uyumluluk için Kod'u Ad olarak döndürür

        [Required]
        [Display(Name = "Kapasite")]
        public int Kapasite { get; set; }
        [MaxLength(100)]
        [Display(Name = "Bina / Blok")]
        public string? Bina { get; set; }
        [Display(Name = "Tür")]
        public DerslikTur Tur { get; set; } = DerslikTur.Teorik;
        [Display(Name = "Durum")]
        public DerslikDurum Durum { get; set; } = DerslikDurum.Uygun;
        public ICollection<DersSaati> DersSaatleri { get; set; } = new List<DersSaati>();
    }
    public enum DerslikTur
    {
        Teorik,
        Laboratuvar,
        Amfi
    }
    public enum DerslikDurum
    {
        Uygun,
        Dolu,
        Tadilat
    }
}
