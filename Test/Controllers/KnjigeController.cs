using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;
using Test.Services;

namespace Test.Controllers;

[ApiController]
[Route("api/knjige")]
public class KnjigeController : ControllerBase
{
    private readonly KnjigarnaContext _context;
    private readonly KnjigaService _service;

    public KnjigeController(
        KnjigarnaContext context,
        KnjigaService service)
    {
        _context = context;
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> PridobiKnjige(
        [FromQuery] string? naslov,
        [FromQuery] string? razvrsti = null,
        [FromQuery] string? vrstniRed = null)
    {
        string polje = (razvrsti ?? "").Trim().ToLowerInvariant();
        string smer = (vrstniRed ?? "asc").Trim().ToLowerInvariant();

        if (polje != "" && polje != "naslov" && polje != "avtor" &&
            polje != "cena" && polje != "datum")
        {
            return BadRequest("Razvrščanje je mogoče po naslovu, avtorju, ceni ali datumu.");
        }

        if (smer != "asc" && smer != "desc")
        {
            return BadRequest("Vrstni red mora biti asc ali desc.");
        }

        var knjige = await _context.Knjige
            .AsNoTracking()
            .Include(k => k.Zanri)
            .ToListAsync();

        var rezultat = _service.IsciPoNaslovu(knjige, naslov);
        rezultat = _service.RazvrstiKnjige(rezultat, polje, smer == "desc");

        return Ok(PrikaziKnjige(rezultat));
    }

    [HttpGet("{id:int}/podobne")]
    public async Task<IActionResult> PridobiPodobneKnjige(int id,
        [FromQuery] int stevilo = 10)
    {
        if (stevilo < 1 || stevilo > 100)
        {
            return BadRequest("Število knjig mora biti med 1 in 100.");
        }

        var knjiga = await _context.Knjige
            .AsNoTracking()
            .Include(k => k.Zanri)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (knjiga == null)
        {
            return NotFound("Knjiga ne obstaja.");
        }

        var zanrIds = knjiga.Zanri.Select(z => z.Id).ToList();

        var podobne = await _context.Knjige
            .AsNoTracking()
            .Include(k => k.Zanri)
            .Where(k => k.Id != id && k.Zanri.Any(z => zanrIds.Contains(z.Id)))
            .OrderByDescending(k => k.Zanri.Count(z => zanrIds.Contains(z.Id)))
            .ThenByDescending(k => k.DatumDodajanja)
            .ThenByDescending(k => k.Id)
            .Take(stevilo)
            .ToListAsync();

        return Ok(PrikaziKnjige(podobne));
    }

    [HttpGet("najnovejse")]
    public async Task<IActionResult> PridobiNajnovejseKnjige(
        [FromQuery] int stevilo = 10)
    {
        if (stevilo < 1 || stevilo > 100)
        {
            return BadRequest("Število knjig mora biti med 1 in 100.");
        }

        var knjige = await _context.Knjige
            .AsNoTracking()
            .Include(k => k.Zanri)
            .OrderByDescending(k => k.DatumDodajanja)
            .ThenByDescending(k => k.Id)
            .Take(stevilo)
            .ToListAsync();

        return Ok(PrikaziKnjige(knjige));
    }

    private static IEnumerable<object> PrikaziKnjige(IEnumerable<Knjiga> knjige)
    {
        return knjige.Select(k => new
        {
            k.Id,
            k.Naslov,
            k.Avtor,
            k.Opis,
            k.Cena,
            k.DatumDodajanja,
            Zanri = k.Zanri.Select(z => new
            {
                z.Id,
                z.Naziv
            })
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> DodajKnjigo(
        [FromBody] DodajKnjigoZahteva zahteva)
    {
        if (string.IsNullOrWhiteSpace(zahteva.Naslov) ||
            string.IsNullOrWhiteSpace(zahteva.Avtor))
        {
            return BadRequest("Naslov in avtor sta obvezna.");
        }

        if (zahteva.Cena < 0)
        {
            return BadRequest("Cena ne sme biti negativna.");
        }

        if (zahteva.ZanrIds == null || zahteva.ZanrIds.Count == 0)
        {
            return BadRequest("Izberi vsaj en žanr.");
        }

        var zanrIds = zahteva.ZanrIds.Distinct().ToList();

        var zanri = await _context.Zanri
            .Where(z => zanrIds.Contains(z.Id))
            .ToListAsync();

        if (zanri.Count != zanrIds.Count)
        {
            return BadRequest("Eden ali več izbranih žanrov ne obstaja.");
        }

        var knjiga = new Knjiga
        {
            Naslov = zahteva.Naslov.Trim(),
            Avtor = zahteva.Avtor.Trim(),
            Opis = zahteva.Opis,
            Cena = zahteva.Cena,
            Zanri = zanri
        };

        _context.Knjige.Add(knjiga);
        await _context.SaveChangesAsync();

        return StatusCode(201, new
        {
            knjiga.Id,
            knjiga.Naslov,
            knjiga.Avtor,
            knjiga.Cena,
            ZanrIds = zanri.Select(z => z.Id)
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PosodobiKnjigo(
        int id,
        [FromBody] DodajKnjigoZahteva zahteva)
    {
        var knjiga = await _context.Knjige
            .Include(k => k.Zanri)
            .FirstOrDefaultAsync(k => k.Id == id);

        if (knjiga == null)
        {
            return NotFound("Knjiga ne obstaja.");
        }

        if (string.IsNullOrWhiteSpace(zahteva.Naslov) ||
            string.IsNullOrWhiteSpace(zahteva.Avtor))
        {
            return BadRequest("Naslov in avtor sta obvezna.");
        }

        if (zahteva.Cena < 0)
        {
            return BadRequest("Cena ne sme biti negativna.");
        }

        if (zahteva.ZanrIds == null || zahteva.ZanrIds.Count == 0)
        {
            return BadRequest("Izberi vsaj en žanr.");
        }

        var zanrIds = zahteva.ZanrIds.Distinct().ToList();

        var zanri = await _context.Zanri
            .Where(z => zanrIds.Contains(z.Id))
            .ToListAsync();

        if (zanri.Count != zanrIds.Count)
        {
            return BadRequest("Eden ali več izbranih žanrov ne obstaja.");
        }

        knjiga.Naslov = zahteva.Naslov.Trim();
        knjiga.Avtor = zahteva.Avtor.Trim();
        knjiga.Opis = zahteva.Opis;
        knjiga.Cena = zahteva.Cena;

        knjiga.Zanri.Clear();
        knjiga.Zanri.AddRange(zanri);

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> IzbrisiKnjigo(int id)
    {
        var knjiga = await _context.Knjige.FindAsync(id);

        if (knjiga == null)
        {
            return NotFound("Knjiga ne obstaja.");
        }

        _context.Knjige.Remove(knjiga);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}

public class DodajKnjigoZahteva
{
    public string Naslov { get; set; } = string.Empty;
    public string Avtor { get; set; } = string.Empty;
    public string Opis { get; set; } = string.Empty;
    public decimal Cena { get; set; }
    public List<int> ZanrIds { get; set; } = new();
}
