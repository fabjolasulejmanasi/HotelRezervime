using System.ComponentModel.DataAnnotations;

namespace HotelRezervime.Models
{
    public class RezervimHotel
    {
        [Required(ErrorMessage = "Emri i klientit është i detyrueshëm")]
        [StringLength(50, ErrorMessage = "Emri nuk mund të jetë më i gjatë se 50 karaktere")]
        public string EmriKlientit { get; set; }

        [Required(ErrorMessage = "Kodi i rezervimit është i detyrueshëm")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Kodi duhet të përmbajë 4 numra")]
        public string KodiRezervimit { get; set; }

        [Required(ErrorMessage = "Numri i netëve është i detyrueshëm")]
        [Range(1, 30, ErrorMessage = "Numri i netëve duhet të jetë nga 1 deri në 30")]
        public int Netet { get; set; }

        [Required(ErrorMessage = "Email është i detyrueshëm")]
        [EmailAddress(ErrorMessage = "Email i pavlefshëm")]
        public string Email { get; set; }
    }
}
