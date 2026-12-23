using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class PodobneKnjigeTests
{
    [TestMethod]
    public async Task Test_PodobneKnjige_SkupniZanriInPravilniVrstniRed()
    {
        using var baza = new TestnaBaza();
        var fantazija = new Zanr { Naziv = "Fantazija" };
        var akcija = new Zanr { Naziv = "Akcija" };
        var drugo = new Zanr { Naziv = "Romantika" };
        var izbrana = baza.DodajKnjigo("Izbrana", 10, null, fantazija, akcija);
        var ena = baza.DodajKnjigo("En skupni", 11, null, akcija);
        var dve = baza.DodajKnjigo("Dva skupna", 12, null, fantazija, akcija);
        baza.DodajKnjigo("Nepovezana", 10, null, drugo);
        var controller = new KnjigeController(baza.Context, new KnjigaService());

        var odgovor = (OkObjectResult)await controller.PridobiPodobneKnjige(izbrana.Id);
        var podatki = JsonSerializer.SerializeToElement(odgovor.Value);
        Assert.AreEqual(2, podatki.GetArrayLength());
        Assert.AreEqual(dve.Id, podatki[0].GetProperty("Id").GetInt32());
        Assert.AreEqual(ena.Id, podatki[1].GetProperty("Id").GetInt32());
        var omejeno = (OkObjectResult)await controller.PridobiPodobneKnjige(izbrana.Id, 1);
        Assert.AreEqual(1, JsonSerializer.SerializeToElement(omejeno.Value).GetArrayLength());
    }

    [TestMethod]
    public async Task Test_PodobneKnjige_NeobstojecaKnjigaInSlabaOmejitev()
    {
        using var baza = new TestnaBaza();
        var controller = new KnjigeController(baza.Context, new KnjigaService());
        Assert.IsInstanceOfType(await controller.PridobiPodobneKnjige(999), typeof(NotFoundObjectResult));
        Assert.IsInstanceOfType(await controller.PridobiPodobneKnjige(999, 0), typeof(BadRequestObjectResult));
    }
}
