using AlacakTakip1.Data;
using AlacakTakip1.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlacakTakip1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OzetController : ControllerBase
    {
        private readonly AppDbContext _db;
        public OzetController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Getir()
        {
            var alacaklar = await _db.Alacaklar
                .Include(a => a.Musteri)
                .Include(a => a.Tahsilatlar)
                .AsNoTracking()
                .ToListAsync();

            var dtolar = alacaklar.Select(a => new
            {
                a.Tutar,
                TahsilEdilen = a.Tahsilatlar.Sum(t => t.Tutar),
                Kalan = a.Tutar - a.Tahsilatlar.Sum(t => t.Tutar),
                a.VadeTarihi
            }).ToList();

            var bugun = DateOnly.FromDateTime(DateTime.Today);
            var gecikmisler = dtolar.Where(d => d.VadeTarihi < bugun && d.Kalan > 0).ToList();

            var ozet = new OzetDto(
              MusteriSayisi: await _db.Musteriler.CountAsync(),
              ToplamAlacak: dtolar.Sum(d => d.Tutar),
              ToplamTahsilat: dtolar.Sum(d => d.TahsilEdilen),
              ToplamKalan: dtolar.Sum(d => d.Kalan),
              GecikmisSayisi: gecikmisler.Count,
              GecikmisTutar: gecikmisler.Sum(d => d.Kalan));

            return Ok(ozet);
        }
    }
}
