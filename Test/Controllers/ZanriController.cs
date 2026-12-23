using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;

namespace Test.Controllers;

[ApiController]
[Route("api/zanri")]
public class ZanriController : ControllerBase
{
    private readonly KnjigarnaContext _context;

    public ZanriController(KnjigarnaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> PridobiZanre()
    {
        var zanri = await _context.Zanri
            .Select(z => new
            {
                z.Id,
                z.Naziv
            })
            .ToListAsync();

        return Ok(zanri);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> PridobiZanr(int id)
    {
        var zanr = await _context.Zanri
            .AsNoTracking()
            .Where(z => z.Id == id)
            .Select(z => new { z.Id, z.Naziv })
            .FirstOrDefaultAsync();

        if (zanr == null)
        {
            return NotFound("Žanr ne obstaja.");
        }

        return Ok(zanr);
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<IActionResult> DodajZanr(
        [FromBody] DodajZanrZahteva zahteva)
    {
        if (string.IsNullOrWhiteSpace(zahteva.Naziv))
        {
            return BadRequest("Naziv žanra je obvezen.");
        }

        string naziv = zahteva.Naziv.Trim();

        if (await NazivZeObstaja(naziv))
        {
            return Conflict("Žanr s tem nazivom že obstaja.");
        }

        var zanr = new Zanr
        {
            Naziv = naziv
        };

        _context.Zanri.Add(zanr);
        await _context.SaveChangesAsync();

        return StatusCode(201, new
        {
            zanr.Id,
            zanr.Naziv
        });
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PosodobiZanr(int id,
        [FromBody] DodajZanrZahteva zahteva)
    {
        var zanr = await _context.Zanri.FindAsync(id);

        if (zanr == null)
        {
            return NotFound("Žanr ne obstaja.");
        }

        if (string.IsNullOrWhiteSpace(zahteva.Naziv))
        {
            return BadRequest("Naziv žanra je obvezen.");
        }

        string naziv = zahteva.Naziv.Trim();

        if (await NazivZeObstaja(naziv, id))
        {
            return Conflict("Žanr s tem nazivom že obstaja.");
        }

        zanr.Naziv = naziv;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> IzbrisiZanr(int id)
    {
        var zanr = await _context.Zanri.FindAsync(id);

        if (zanr == null)
        {
            return NotFound("Žanr ne obstaja.");
        }

        // Brisanje žanra, ki je v uporabi, bi lahko pustilo knjigo brez žanra.
        if (await _context.Knjige.AnyAsync(k => k.Zanri.Any(z => z.Id == id)))
        {
            return Conflict("Žanra ni mogoče izbrisati, ker ga uporabljajo knjige.");
        }

        _context.Zanri.Remove(zanr);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> NazivZeObstaja(string naziv, int? izvzetiId = null)
    {
        var nazivi = await _context.Zanri
            .Where(z => izvzetiId == null || z.Id != izvzetiId)
            .Select(z => z.Naziv)
            .ToListAsync();

        return nazivi.Any(n => string.Equals(n, naziv, StringComparison.OrdinalIgnoreCase));
    }
}

public class DodajZanrZahteva
{
    public string Naziv { get; set; } = string.Empty;
}
