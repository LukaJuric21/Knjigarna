using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class OdstraniZeljoTests
{
    [TestMethod]
    public async Task Test_Odstrani_UporabnikNeMoreBrisatiTujihZelja()
    {
        using var baza = new TestnaBaza();
        var knjiga = baza.DodajKnjigo("Hobit");
        var prvi = baza.Prijavi(new ZeljeController(baza.Context));
        var drugi = baza.Prijavi(new ZeljeController(baza.Context), TestnaBaza.Drugi);
        Assert.AreEqual(201, ((ObjectResult)await drugi.Dodaj(knjiga.Id)).StatusCode);
        Assert.IsInstanceOfType(await prvi.Odstrani(knjiga.Id), typeof(NotFoundObjectResult));
        await prvi.Dodaj(knjiga.Id);
        Assert.IsInstanceOfType(await prvi.Odstrani(knjiga.Id), typeof(NoContentResult));
        Assert.IsTrue(await baza.Context.Zelje.AnyAsync(x =>
            x.UporabnikId == TestnaBaza.Drugi && x.KnjigaId == knjiga.Id));
        Assert.IsTrue(await baza.Context.Knjige.AnyAsync(x => x.Id == knjiga.Id));
        Assert.AreEqual(0, JsonSerializer.SerializeToElement(((OkObjectResult)await prvi.Pridobi()).Value).GetArrayLength());
    }
}
