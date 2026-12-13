namespace AlacakTakip1.Models
{
    public class Tahsilat
    {
        public int Id { get; set; }
        public int AlacakId { get; set; }
        public Alacak? Alacak { get; set; }
        public decimal Tutar { get; set; }
        public DateOnly Tarih { get; set; }
        public string? Aciklama { get; set; }
    }
}
