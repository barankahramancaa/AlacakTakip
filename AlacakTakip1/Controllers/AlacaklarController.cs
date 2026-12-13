using Microsoft.AspNetCore.Http;
using AlacakTakip1.Data;
using AlacakTakip1.Dtos;
using AlacakTakip1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;

namespace AlacakTakip1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlacaklarController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AlacaklarController(AppDbContext db) { _db = db; }
        [HttpGet]
        public async Task<IActionResult> Listele()
        {
            var alacaklar = await _db.Alacaklar
                .Include(a => a.Musteri)
                .Include(a => a.Tahsilatlar)
                .OrderBy(a => a.VadeTarihi)
                .ToListAsync();

            var Liste = alacaklar.Select(a => new AlacakDetayDto(
                a.Id,
                a.MusteriId,
                a.Musteri!.AdSoyad,
                a.Aciklama,
                a.Tutar,
                a.Tahsilatlar.Sum(t => t.Tutar),
                a.Tutar - a.Tahsilatlar.Sum(t => t.Tutar),
                a.VadeTarihi,
                a.Tahsilatlar
                    .OrderBy(t => t.Tarih)
                    .Select(t => new TahsilatDto(t.Id, t.AlacakId, t.Tutar, t.Tarih, t.Aciklama))
                    .ToList()
            )).ToList();

            return Ok(Liste);
        }

        [HttpPost]
        public async Task<IActionResult> Ekle(AlacakKaydetDto dto)
        {
            if (!await _db.Musteriler.AnyAsync(m=>m.Id==dto.MusteriId))
            {
                return BadRequest(new { mesaj = "seçilen müşteri bulunamadı." });
            }
            var alacak = new Alacak
            {
                MusteriId = dto.MusteriId,
                Aciklama = dto.Aciklama,
                Tutar = dto.Tutar,
                VadeTarihi = dto.VadeTarihi
            };
            _db.Alacaklar.Add(alacak);
            await _db.SaveChangesAsync();
            return Ok(alacak);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult>Getir(int id)
        {
            var alacak = await _db.Alacaklar
                .Include(a => a.Musteri)
                .Include(a => a.Tahsilatlar)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (alacak==null)
            {
                return NotFound();
            }

            var odenen = alacak.Tahsilatlar.Sum(t => t.Tutar);

            var sonuc = new AlacakDetayDto(
                alacak.Id,
                alacak.MusteriId,
                alacak.Musteri!.AdSoyad,
                alacak.Aciklama,
                alacak.Tutar,
                odenen,
                alacak.Tutar - odenen,
                alacak.VadeTarihi,
                alacak.Tahsilatlar
                    .OrderBy(t => t.Tarih)
                    .Select(t => new TahsilatDto(t.Id, t.AlacakId, t.Tutar, t.Tarih, t.Aciklama))
                    .ToList()
            );
            return Ok(sonuc);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Sil(int id)
        {
            var alacak = await _db.Alacaklar.FindAsync(id);
            if (alacak == null)
            {
                return NotFound();
            }

            _db.Alacaklar.Remove(alacak);
            await _db.SaveChangesAsync();
            return NoContent();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult>Guncelle(int id,AlacakKaydetDto dto)
        {
            var alacak = await _db.Alacaklar.FindAsync(id);
            if (alacak==null)
            {
                return NotFound();
            }
            alacak.MusteriId = dto.MusteriId;
            alacak.Aciklama = dto.Aciklama.Trim();
            alacak.Tutar = dto.Tutar;
            alacak.VadeTarihi = dto.VadeTarihi;
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("{id}/tahsilatlar")]
        public async Task<IActionResult> TahsilatEkle(int id, TahsilatKaydetDto dto)
        {
            var alacak = await _db.Alacaklar
                .Include(a => a.Tahsilatlar)
                .FirstOrDefaultAsync(a => a.Id == id);
            if (alacak == null)
            {
                return NotFound();
            }

            var kalan = alacak.Tutar - alacak.Tahsilatlar.Sum(t => t.Tutar);

            if (dto.Tutar > kalan)
            {
                return BadRequest(new { mesaj = $"Tahsilat kalan borçtan ({kalan:N2}) fazla olamaz." });
            }

            var tahsilat = new Tahsilat
            {
                AlacakId = id,
                Tutar = dto.Tutar,
                Tarih = dto.Tarih,
                Aciklama = dto.Aciklama?.Trim()
            };

            _db.Tahsilatlar.Add(tahsilat);
            await _db.SaveChangesAsync();
            return Ok(new { tahsilat.Id, tahsilat.Tutar, kalan = kalan - dto.Tutar });
        }
        [HttpDelete("tahsilatlar/{id:int}")]
        public async Task<IActionResult>TahsilatSil(int id)
        {
            var t = await _db.Tahsilatlar.FindAsync(id);
            if (t is null) return NotFound(new { mesaj = "Tahsilat Bulunamadı." });
            {
                _db.Tahsilatlar.Remove(t);
                await _db.SaveChangesAsync();
                return NoContent();
            }
        }
}
}
