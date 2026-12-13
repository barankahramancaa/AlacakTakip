using System.ComponentModel.DataAnnotations;
namespace AlacakTakip1.Dtos
{
    public record AlacakKaydetDto([Range(1,int.MaxValue,ErrorMessage = "Müşteri seçiniz")]int MusteriId,
        [Required(ErrorMessage ="Açıklama zorunludur")][StringLength(250)]string Aciklama,
        [Range(0.01,999_999_999,ErrorMessage = "Tutar 0 dan büyük olmalı")]decimal Tutar,
        DateOnly VadeTarihi);

    public record TahsilatKaydetDto(
        [Range(0.01, 999_999_999, ErrorMessage = "Tutar 0 dan büyük olmalı")] decimal Tutar,
        DateOnly Tarih,
        [StringLength(250)] string? Aciklama);

    public record TahsilatDto(int Id,int AlacakId,decimal Tutar,DateOnly Tarih, string? Aciklama);

    public record AlacakDetayDto(int Id, int MusteriId, string MusteriAdi, string Aciklama,
        decimal Tutar, decimal Odenen, decimal Kalan, DateOnly VadeTarihi,
        List<TahsilatDto> Tahsilatlar);

    public record OzetDto(int MusteriSayisi, decimal ToplamAlacak, decimal ToplamTahsilat,
 decimal ToplamKalan, int GecikmisSayisi, decimal GecikmisTutar);
}
