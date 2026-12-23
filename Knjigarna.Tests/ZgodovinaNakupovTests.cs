using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class ZgodovinaNakupovTests
{
    [TestMethod]
    public async Task Test_Zgodovina_LastniNakupiInCenaObNakupu()
    {
        using var baza = new TestnaBaza();
        var knjiga = baza.DodajKnjigo("Hobit", 12.50m);
        var vozicek = baza.Prijavi(new VozicekController(baza.Context));
        await vozicek.DodajKnjigo(knjiga.Id, new KolicinaZahteva { Kolicina = 2 });
        var nakupi = baza.Prijavi(new NakupiController(baza.Context));
        Assert.AreEqual(201, ((ObjectResult)await nakupi.ZakljuciNakup()).StatusCode);
        Assert.IsFalse(await baza.Context.PostavkeVozicka.AnyAsync());

        knjiga.Cena = 40m;
        await baza.Context.SaveChangesAsync();
        baza.Context.Knjige.Remove(knjiga);
        await baza.Context.SaveChangesAsync();
        baza.Context.ChangeTracker.Clear();

        var odgovor = (OkObjectResult)await nakupi.PridobiZgodovino();
        var podatki = JsonSerializer.SerializeToElement(odgovor.Value);
        Assert.AreEqual(1, podatki.GetArrayLength());
        Assert.AreEqual(25m, podatki[0].GetProperty("Skupaj").GetDecimal());
        Assert.AreEqual("Hobit", podatki[0].GetProperty("Postavke")[0].GetProperty("Naslov").GetString());

        var drugi = baza.Prijavi(new NakupiController(baza.Context), TestnaBaza.Drugi);
        var tujaZgodovina = (OkObjectResult)await drugi.PridobiZgodovino();
        Assert.AreEqual(0, JsonSerializer.SerializeToElement(tujaZgodovina.Value).GetArrayLength());
    }

    [TestMethod]
    public async Task Test_ZakljuciNakup_PrazenVozicek()
    {
        using var baza = new TestnaBaza();
        var controller = baza.Prijavi(new NakupiController(baza.Context));
        Assert.IsInstanceOfType(await controller.ZakljuciNakup(), typeof(BadRequestObjectResult));
        Assert.IsFalse(await baza.Context.Nakupi.AnyAsync());
    }
}
