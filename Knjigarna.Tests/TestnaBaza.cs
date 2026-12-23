using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Models;

namespace Knjigarna.Tests;

internal sealed class TestnaBaza : IDisposable
{
    private readonly SqliteConnection _povezava;
    public KnjigarnaContext Context { get; }
    public const string Prvi = "uporabnik-1";
    public const string Drugi = "uporabnik-2";

    public TestnaBaza()
    {
        _povezava = new SqliteConnection("Data Source=:memory:");
        _povezava.Open();
        Context = new KnjigarnaContext(
            new DbContextOptionsBuilder<KnjigarnaContext>()
                .UseSqlite(_povezava)
                .Options);
        Context.Database.EnsureCreated();
        Context.Users.AddRange(
            new IdentityUser { Id = Prvi, UserName = "prvi" },
            new IdentityUser { Id = Drugi, UserName = "drugi" });
        Context.SaveChanges();
    }

    public Knjiga DodajKnjigo(string naslov, decimal cena = 10,
        DateTime? datum = null, params Zanr[] zanri)
    {
        var knjiga = new Knjiga
        {
            Naslov = naslov, Avtor = "Avtor", Cena = cena,
            DatumDodajanja = datum ?? DateTime.UtcNow,
            Zanri = zanri.ToList()
        };
        Context.Knjige.Add(knjiga);
        Context.SaveChanges();
        return knjiga;
    }

    public T Prijavi<T>(T controller, string uporabnik = Prvi)
        where T : ControllerBase
    {
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    new[] { new Claim(ClaimTypes.NameIdentifier, uporabnik) },
                    "Test"))
            }
        };
        return controller;
    }

    public void Dispose()
    {
        Context.Dispose();
        _povezava.Dispose();
    }
}
