using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;

namespace Test.Controllers;

[ApiController]
[Authorize]
[Route("api/priljubljene")]
public class PriljubljeneController : ControllerBase
{
    private readonly KnjigarnaContext _context;

    public PriljubljeneController(KnjigarnaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Pridobi()
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        var zapisi = await _context.PriljubljeneKnjige
            .AsNoTracking()
            .Where(x => x.UporabnikId == uporabnikId)
            .Include(x => x.Knjiga)
            .ThenInclude(k => k.Zanri)
            .OrderBy(x => x.Knjiga.Naslov)
            .ThenBy(x => x.KnjigaId)
            .ToListAsync();

        return Ok(zapisi.Select(x => new
        {
            x.Knjiga.Id,
            x.Knjiga.Naslov,
            x.Knjiga.Avtor,
            x.Knjiga.Opis,
            x.Knjiga.Cena,
            x.Knjiga.DatumDodajanja,
            Zanri = x.Knjiga.Zanri.Select(z => new { z.Id, z.Naziv })
        }));
    }

    // Podporna funkcionalnost za dodajanje knjig.
    [HttpPost("{knjigaId:int}")]
    public async Task<IActionResult> Dodaj(int knjigaId)
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        if (!await _context.Knjige.AnyAsync(k => k.Id == knjigaId))
        {
            return NotFound("Knjiga ne obstaja.");
        }

        if (await _context.PriljubljeneKnjige.AnyAsync(x =>
            x.UporabnikId == uporabnikId && x.KnjigaId == knjigaId))
        {
            return Conflict("Knjiga je že med priljubljenimi.");
        }

        _context.PriljubljeneKnjige.Add(new PriljubljenaKnjiga
        {
            UporabnikId = uporabnikId,
            KnjigaId = knjigaId
        });
        await _context.SaveChangesAsync();

        return StatusCode(201, new { KnjigaId = knjigaId });
    }

    [HttpDelete("{knjigaId:int}")]
    public async Task<IActionResult> Odstrani(int knjigaId)
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        var zapis = await _context.PriljubljeneKnjige.FindAsync(uporabnikId, knjigaId);
        if (zapis == null)
        {
            return NotFound("Knjiga ni na seznamu.");
        }

        _context.PriljubljeneKnjige.Remove(zapis);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
