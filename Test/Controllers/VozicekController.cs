using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;

namespace Test.Controllers;

[ApiController]
[Authorize]
[Route("api/vozicek")]
public class VozicekController : ControllerBase
{
    private readonly KnjigarnaContext _context;

    public VozicekController(KnjigarnaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> PridobiVozicek()
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        var postavke = await _context.PostavkeVozicka
            .AsNoTracking()
            .Where(p => p.UporabnikId == uporabnikId)
            .Include(p => p.Knjiga)
            .OrderBy(p => p.KnjigaId)
            .ToListAsync();

        return Ok(new
        {
            Postavke = postavke.Select(p => new
            {
                p.KnjigaId,
                p.Knjiga.Naslov,
                p.Knjiga.Avtor,
                p.Knjiga.Cena,
                p.Kolicina,
                Znesek = p.Knjiga.Cena * p.Kolicina
            }),
            Skupaj = postavke.Sum(p => p.Knjiga.Cena * p.Kolicina)
        });
    }

    // Podporna funkcionalnost, ki omogoča dodajanje v prazen voziček.
    [HttpPost("{knjigaId:int}")]
    public async Task<IActionResult> DodajKnjigo(int knjigaId,
        [FromBody] KolicinaZahteva zahteva)
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        if (zahteva.Kolicina < 1)
        {
            return BadRequest("Količina mora biti večja od 0.");
        }

        if (!await _context.Knjige.AnyAsync(k => k.Id == knjigaId))
        {
            return NotFound("Knjiga ne obstaja.");
        }

        if (await _context.PostavkeVozicka.AnyAsync(p =>
            p.UporabnikId == uporabnikId && p.KnjigaId == knjigaId))
        {
            return Conflict("Knjiga je že v nakupovalnem vozičku.");
        }

        var postavka = new PostavkaVozicka
        {
            UporabnikId = uporabnikId,
            KnjigaId = knjigaId,
            Kolicina = zahteva.Kolicina
        };

        _context.PostavkeVozicka.Add(postavka);
        await _context.SaveChangesAsync();

        return StatusCode(201, new { knjigaId, postavka.Kolicina });
    }

    [HttpPut("{knjigaId:int}")]
    public async Task<IActionResult> UrediKolicino(int knjigaId,
        [FromBody] KolicinaZahteva zahteva)
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        if (zahteva.Kolicina < 1)
        {
            return BadRequest("Količina mora biti večja od 0.");
        }

        var postavka = await _context.PostavkeVozicka
            .Include(p => p.Knjiga)
            .FirstOrDefaultAsync(p =>
                p.UporabnikId == uporabnikId && p.KnjigaId == knjigaId);

        if (postavka == null)
        {
            return NotFound("Knjiga ni v nakupovalnem vozičku.");
        }

        postavka.Kolicina = zahteva.Kolicina;
        await _context.SaveChangesAsync();

        return Ok(new
        {
            postavka.KnjigaId,
            postavka.Kolicina,
            postavka.Knjiga.Cena,
            Znesek = postavka.Knjiga.Cena * postavka.Kolicina
        });
    }
}

public class KolicinaZahteva
{
    public int Kolicina { get; set; }
}
