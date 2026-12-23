using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class UpravljanjeZanrovTests
{
    [TestMethod]
    public async Task Test_Upravljanje_DodajPosodobiPridobiInIzbrisi()
    {
        using var baza = new TestnaBaza();
        var controller = new ZanriController(baza.Context);
        var dodan = (ObjectResult)await controller.DodajZanr(new DodajZanrZahteva { Naziv = " Fantazija " });
        Assert.AreEqual(201, dodan.StatusCode);
        var id = JsonSerializer.SerializeToElement(dodan.Value).GetProperty("Id").GetInt32();

        Assert.IsInstanceOfType(await controller.PosodobiZanr(id,
            new DodajZanrZahteva { Naziv = " Pustolovščina " }), typeof(NoContentResult));
        var rezultat = (OkObjectResult)await controller.PridobiZanr(id);
        Assert.AreEqual("Pustolovščina", JsonSerializer.SerializeToElement(rezultat.Value)
            .GetProperty("Naziv").GetString());

        Assert.IsInstanceOfType(await controller.IzbrisiZanr(id), typeof(NoContentResult));
        Assert.IsInstanceOfType(await controller.PridobiZanr(id), typeof(NotFoundObjectResult));
        Assert.IsInstanceOfType(await controller.IzbrisiZanr(id), typeof(NotFoundObjectResult));
    }

    [TestMethod]
    public async Task Test_Upravljanje_ZavrnePodvojeniInUporabljeniZanr()
    {
        using var baza = new TestnaBaza();
        var fantazija = new Zanr { Naziv = "Fantazija" };
        var drama = new Zanr { Naziv = "Drama" };
        baza.Context.Zanri.AddRange(fantazija, drama);
        baza.Context.SaveChanges();
        baza.DodajKnjigo("Hobit", 10, null, fantazija);

        var controller = new ZanriController(baza.Context);
        Assert.IsInstanceOfType(await controller.DodajZanr(
            new DodajZanrZahteva { Naziv = " fantazija " }), typeof(ConflictObjectResult));
        Assert.IsInstanceOfType(await controller.PosodobiZanr(drama.Id,
            new DodajZanrZahteva { Naziv = "FANTAZIJA" }), typeof(ConflictObjectResult));
        Assert.IsInstanceOfType(await controller.PosodobiZanr(drama.Id,
            new DodajZanrZahteva { Naziv = " " }), typeof(BadRequestObjectResult));
        Assert.IsInstanceOfType(await controller.IzbrisiZanr(fantazija.Id), typeof(ConflictObjectResult));
        Assert.AreEqual(2, await baza.Context.Zanri.CountAsync());
    }
}
