using System.ComponentModel.DataAnnotations;

namespace AlacakTakip1.Dtos
{
    public record MusteriKaydetDto(
        [Required(ErrorMessage = "Ad soyad zorunludur.")]
        [StringLength(150)] string AdSoyad,
        [StringLength(20)] string? Telefon,
        [EmailAddress(ErrorMessage = "E-posta geçersiz.")] string? Eposta,
        string? Notlar, [StringLength(250)]string? Adres);
}
