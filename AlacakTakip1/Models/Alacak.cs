namespace AlacakTakip1.Models
{
    public class Alacak
    {
        public int Id { get; set; }
        public int MusteriId { get; set; }
        public Musteri? Musteri { get; set; }
        public string Aciklama { get; set; } = string.Empty;
        public decimal Tutar { get; set; }
        public DateOnly VadeTarihi { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
        public List<Tahsilat> Tahsilatlar { get; set; } = new();
    }
}
