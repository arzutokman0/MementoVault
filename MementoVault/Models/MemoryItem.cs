using System.ComponentModel.DataAnnotations;

namespace MementoVault.Models
{
    public class MemoryItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Başlık alanı zorunludur.")]
        [Display(Name = "Başlık")]
        public string Title { get; set; }

        [Display(Name = "Neler Oldu?")]
        public string Description { get; set; }

        [Display(Name = "Tarih")]
        [DataType(DataType.Date)]
        public DateTime DateCreated { get; set; }

       

        [Display(Name = "Saat")]
        [DataType(DataType.Time)]
        public TimeSpan? Time { get; set; } 

        [Display(Name = "O Günün Şarkısı 🎵")]
        public string? Song { get; set; } 

        [Display(Name = "Fotoğraf")]
        public string? ImageUrl { get; set; } 


        [Display(Name = "Konum")]
        public string? Location { get; set; }

        
        [Display(Name = "Duygu")]
        public int? EmotionTagId { get; set; }
        public EmotionTag? EmotionTag { get; set; }
    }
}