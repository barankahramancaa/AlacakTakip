using AlacakTakip1.Data;
using AlacakTakip1.Dtos;
using AlacakTakip1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AlacakTakip1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusterilerController : ControllerBase
    {
        private readonly AppDbContext _db;
        public MusterilerController(AppDbContext db) { _db = db; }

        [HttpGet]
        public async Task<IActionResult> Listele()
        {
            var liste = await _db.Musteriler.ToListAsync();
            return Ok(liste);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Getir(int id)
        {
            var musteri = await _db.Musteriler.FindAsync(id);
            if (musteri == null)
            {
                return NotFound();
            }
            return Ok(musteri);
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(MusteriKaydetDto dto)
        {
            var musteri = new Musteri
            {
                AdSoyad = dto.AdSoyad.Trim(),
                Telefon = dto.Telefon,
                Eposta = dto.Eposta,
                Notlar = dto.Notlar,
                Adres = dto.Adres
            };
            _db.Musteriler.Add(musteri);
            await _db.SaveChangesAsync();
            return Ok(musteri);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Guncelle(int id, MusteriKaydetDto dto)
        {
            var musteri = await _db.Musteriler.FindAsync(id);
            if (musteri == null)
            {
                return NotFound();
            }
            musteri.AdSoyad = dto.AdSoyad.Trim();
            musteri.Telefon = dto.Telefon;
            musteri.Eposta = dto.Eposta;
            musteri.Notlar = dto.Notlar;
            musteri.Adres = dto.Adres;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var musteri = await _db.Musteriler.FindAsync(id);
            if (musteri == null)
            {
                return NotFound();
            }

            if (await _db.Alacaklar.AnyAsync(a => a.MusteriId == id))
            {
                return BadRequest("Bu müşterinin alacak kayıtları var, önce onları silin.");
            }

            _db.Musteriler.Remove(musteri);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
