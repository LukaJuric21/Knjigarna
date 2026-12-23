using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class RazvrscanjeKnjigTests
{
    [TestMethod]
    public async Task Test_Razvrscanje_NarascajoceInPadajocePoCeni()
    {
        using var baza = new TestnaBaza();
        var draga = baza.DodajKnjigo("Harry 1", 25m);
        var poceni = baza.DodajKnjigo("Harry 2", 5m);
        baza.DodajKnjigo("Hobit", 2m);
        var controller = new KnjigeController(baza.Context, new KnjigaService());

        var asc = (OkObjectResult)await controller.PridobiKnjige("harry", "cena", "asc");
        var desc = (OkObjectResult)await controller.PridobiKnjige("harry", "cena", "desc");
        var prvi = JsonSerializer.SerializeToElement(asc.Value);
        var drugi = JsonSerializer.SerializeToElement(desc.Value);

        Assert.AreEqual(2, prvi.GetArrayLength());
        Assert.AreEqual(poceni.Id, prvi[0].GetProperty("Id").GetInt32());
        Assert.AreEqual(draga.Id, drugi[0].GetProperty("Id").GetInt32());
    }

    [TestMethod]
    public async Task Test_Razvrscanje_NeveljavniParametri()
    {
        using var baza = new TestnaBaza();
        var controller = new KnjigeController(baza.Context, new KnjigaService());
        Assert.IsInstanceOfType(await controller.PridobiKnjige(null, "napaka"), typeof(BadRequestObjectResult));
        Assert.IsInstanceOfType(await controller.PridobiKnjige(null, "naslov", "napaka"), typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void Test_Razvrscanje_NaslovAvtorInDatum()
    {
        var stara = new Knjiga { Id = 1, Naslov = "Zebra", Avtor = "Ana", DatumDodajanja = new DateTime(2020, 1, 1) };
        var nova = new Knjiga { Id = 2, Naslov = "Abeceda", Avtor = "Zala", DatumDodajanja = new DateTime(2021, 1, 1) };
        var knjige = new[] { stara, nova };
        var service = new KnjigaService();

        Assert.AreEqual(nova.Id, service.RazvrstiKnjige(knjige, "naslov", false)[0].Id);
        Assert.AreEqual(stara.Id, service.RazvrstiKnjige(knjige, "avtor", false)[0].Id);
        Assert.AreEqual(nova.Id, service.RazvrstiKnjige(knjige, "datum", true)[0].Id);
    }
}
