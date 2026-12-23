using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class PrikazPriljubljenihTests
{
    [TestMethod]
    public async Task Test_Pridobi_VrneSamoKnjigePrijavljenegaUporabnika()
    {
        using var baza = new TestnaBaza();
        var prva = baza.DodajKnjigo("Hobit");
        var druga = baza.DodajKnjigo("Dune");

        var prvi = baza.Prijavi(new PriljubljeneController(baza.Context));
        var drugi = baza.Prijavi(new PriljubljeneController(baza.Context), TestnaBaza.Drugi);
        Assert.AreEqual(201, ((ObjectResult)await prvi.Dodaj(prva.Id)).StatusCode);
        Assert.AreEqual(201, ((ObjectResult)await drugi.Dodaj(druga.Id)).StatusCode);

        var odgovor = (OkObjectResult)await prvi.Pridobi();
        var podatki = JsonSerializer.SerializeToElement(odgovor.Value);
        Assert.AreEqual(1, podatki.GetArrayLength());
        Assert.AreEqual(prva.Id, podatki[0].GetProperty("Id").GetInt32());
        Assert.IsInstanceOfType(await prvi.Dodaj(prva.Id), typeof(ConflictObjectResult));
    }

    [TestMethod]
    public async Task Test_Pridobi_PrazenSeznam()
    {
        using var baza = new TestnaBaza();
        var controller = baza.Prijavi(new PriljubljeneController(baza.Context));
        var odgovor = (OkObjectResult)await controller.Pridobi();
        Assert.AreEqual(0, JsonSerializer.SerializeToElement(odgovor.Value).GetArrayLength());
        Assert.IsInstanceOfType(await controller.Dodaj(999), typeof(NotFoundObjectResult));
    }
}
