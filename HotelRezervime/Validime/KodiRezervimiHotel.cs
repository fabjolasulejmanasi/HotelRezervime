using System.ComponentModel.DataAnnotations;

namespace HotelRezervime.Validime
{
    public class KodiRezervimiHotel : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null)
                return ValidationResult.Success;

            string kodi = value.ToString();

            
            if (!System.Text.RegularExpressions.Regex.IsMatch(kodi, @"^\d{4}$"))
            {
                return new ValidationResult(
                    "Kodi i rezervimit duhet të përmbajë 4 numra"
                );
            }

            return ValidationResult.Success;
        }
    }
}
