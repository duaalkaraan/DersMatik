using DersMatik.Models;
using System.ComponentModel.DataAnnotations;

namespace DersMatik.ViewModels
{
    public class TalepCreateViewModel
    {
        [Required(ErrorMessage = "Lütfen bir ders seçin.")]
        public int DersId { get; set; }

        [Required(ErrorMessage = "Lütfen talep türünü seçin.")]
        public TalepTur Tur { get; set; }

        [Required(ErrorMessage = "Açıklama alanı zorunludur.")]
        [MaxLength(500)]
        public string Aciklama { get; set; }
    }
}