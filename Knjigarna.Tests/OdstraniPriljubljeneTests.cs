using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class OdstraniPriljubljeneTests
{
    [TestMethod]
    public async Task Test_Odstrani_OdstraniSamoLastniZapis()
    {
        using var baza = new TestnaBaza();
        var knjiga = baza.DodajKnjigo("Hobit");
        var prvi = baza.Prijavi(new PriljubljeneController(baza.Context));
        var drugi = baza.Prijavi(new PriljubljeneController(baza.Context), TestnaBaza.Drugi);
        await prvi.Dodaj(knjiga.Id);
        await drugi.Dodaj(knjiga.Id);

        Assert.IsInstanceOfType(await prvi.Odstrani(knjiga.Id), typeof(NoContentResult));
        Assert.IsInstanceOfType(await prvi.Odstrani(knjiga.Id), typeof(NotFoundObjectResult));
        Assert.IsTrue(await baza.Context.PriljubljeneKnjige.AnyAsync(x =>
            x.UporabnikId == TestnaBaza.Drugi && x.KnjigaId == knjiga.Id));
        Assert.IsTrue(await baza.Context.Knjige.AnyAsync(x => x.Id == knjiga.Id));
    }
}
