using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;

namespace Test.Controllers;

[ApiController]
[Authorize]
[Route("api/nakupi")]
public class NakupiController : ControllerBase
{
    private readonly KnjigarnaContext _context;

    public NakupiController(KnjigarnaContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> PridobiZgodovino()
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        var nakupi = await _context.Nakupi
            .AsNoTracking()
            .Where(n => n.UporabnikId == uporabnikId)
            .Include(n => n.Postavke)
            .OrderByDescending(n => n.DatumNakupa)
            .ThenByDescending(n => n.Id)
            .ToListAsync();

        return Ok(nakupi.Select(PrikaziNakup));
    }

    // Podporni zaključek naročila (brez dejanskega plačilnega sistema).
    [HttpPost]
    public async Task<IActionResult> ZakljuciNakup()
    {
        var uporabnikId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (uporabnikId == null)
        {
            return Unauthorized();
        }

        await using var transakcija = await _context.Database.BeginTransactionAsync();

        var vozicek = await _context.PostavkeVozicka
            .Include(p => p.Knjiga)
            .Where(p => p.UporabnikId == uporabnikId)
            .ToListAsync();

        if (vozicek.Count == 0)
        {
            return BadRequest("Nakupovalni voziček je prazen.");
        }

        var nakup = new Nakup
        {
            UporabnikId = uporabnikId,
            DatumNakupa = DateTime.UtcNow,
            Postavke = vozicek.Select(p => new PostavkaNakupa
            {
                KnjigaId = p.KnjigaId,
                Naslov = p.Knjiga.Naslov,
                Avtor = p.Knjiga.Avtor,
                Cena = p.Knjiga.Cena,
                Kolicina = p.Kolicina
            }).ToList()
        };

        _context.Nakupi.Add(nakup);
        _context.PostavkeVozicka.RemoveRange(vozicek);
        await _context.SaveChangesAsync();
        await transakcija.CommitAsync();

        return StatusCode(201, PrikaziNakup(nakup));
    }

    private static object PrikaziNakup(Nakup nakup)
    {
        return new
        {
            nakup.Id,
            nakup.DatumNakupa,
            Postavke = nakup.Postavke.OrderBy(p => p.Id).Select(p => new
            {
                p.KnjigaId,
                p.Naslov,
                p.Avtor,
                p.Cena,
                p.Kolicina,
                Znesek = p.Cena * p.Kolicina
            }),
            Skupaj = nakup.Postavke.Sum(p => p.Cena * p.Kolicina)
        };
    }
}
