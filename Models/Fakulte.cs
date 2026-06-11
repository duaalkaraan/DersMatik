using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class Fakulte
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Fakülte Adı")]
        public string Ad { get; set; } = string.Empty;

        public ICollection<Bolum> Bolumler { get; set; } = new List<Bolum>();
    }

    public class Bolum
    {
        public int Id { get; set; }

        [Required, MaxLength(200)]
        [Display(Name = "Bölüm Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required]
        public int FakulteId { get; set; }
        public Fakulte Fakulte { get; set; } = null!;

        public ICollection<Sube> Subeler { get; set; } = new List<Sube>();
        public ICollection<Ders> Dersler { get; set; } = new List<Ders>();
        public ICollection<Kullanici> Kullanicilar { get; set; } = new List<Kullanici>();
    }

    public class Sube
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        [Display(Name = "Şube Adı")]
        public string Ad { get; set; } = string.Empty;

        [Required]
        public int BolumId { get; set; }
        public Bolum Bolum { get; set; } = null!;
    }
}
