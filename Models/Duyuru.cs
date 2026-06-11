using System.ComponentModel.DataAnnotations;

namespace DersMatik.Models
{
    public class Duyuru
    {
        public int Id { get; set; }

        [Required, MaxLength(300)]
        [Display(Name = "Başlık")]
        public string Baslik { get; set; } = string.Empty;

        [Required]
        [Display(Name = "İçerik")]
        public string Icerik { get; set; } = string.Empty;

        [Display(Name = "Hedef Kitle")]
        public DuyuruHedef HedefKitle { get; set; } = DuyuruHedef.Herkes;

        [Display(Name = "Öncelik")]
        public DuyuruOncelik Oncelik { get; set; } = DuyuruOncelik.Normal;

        [Display(Name = "Aktif")]
        public bool Aktif { get; set; } = true;

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;
    }

    public enum DuyuruHedef
    {
        Herkes,
        [Display(Name = "Sadece Öğretmenler")]
        SadeceOgretmenler,
        [Display(Name = "Sadece Öğrenciler")]
        SadeceOgrenciler
    }

    public enum DuyuruOncelik
    {
        Normal,
        Önemli,
        Acil
    }
}
