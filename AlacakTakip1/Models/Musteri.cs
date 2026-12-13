namespace AlacakTakip1.Models
{
    public class Musteri
    {
        public int Id { get; set; }
        public string AdSoyad { get; set; } = string.Empty;
        public string? Telefon { get; set; }
        public string? Eposta { get; set; }
        public string? Notlar { get; set; }
        public string? Adres { get; set; }
        public DateTime OlusturmaTarihi { get; set; } = DateTime.UtcNow;
        public List<Alacak> Alacaklar { get; set; } = new();
    }
}
