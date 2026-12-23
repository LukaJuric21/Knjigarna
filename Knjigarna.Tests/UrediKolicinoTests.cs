using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class UrediKolicinoTests
{
    [TestMethod]
    public async Task Test_UrediKolicino_PosodobiKolicinoInZnesek()
    {
        using var baza = new TestnaBaza();
        var knjiga = baza.DodajKnjigo("Hobit", 12.50m);
        var controller = baza.Prijavi(new VozicekController(baza.Context));
        Assert.AreEqual(201, ((ObjectResult)await controller.DodajKnjigo(knjiga.Id,
            new KolicinaZahteva { Kolicina = 1 })).StatusCode);

        var odgovor = (OkObjectResult)await controller.UrediKolicino(knjiga.Id,
            new KolicinaZahteva { Kolicina = 3 });
        Assert.AreEqual(37.50m, JsonSerializer.SerializeToElement(odgovor.Value)
            .GetProperty("Znesek").GetDecimal());

        baza.Context.ChangeTracker.Clear();
        var zapis = await baza.Context.PostavkeVozicka.SingleAsync();
        Assert.AreEqual(3, zapis.Kolicina);
        var vozicek = (OkObjectResult)await controller.PridobiVozicek();
        Assert.AreEqual(37.50m, JsonSerializer.SerializeToElement(vozicek.Value)
            .GetProperty("Skupaj").GetDecimal());
    }

    [TestMethod]
    public async Task Test_UrediKolicino_NeveljavnaKolicinaInTujVozicek()
    {
        using var baza = new TestnaBaza();
        var knjiga = baza.DodajKnjigo("Hobit");
        var prvi = baza.Prijavi(new VozicekController(baza.Context));
        var drugi = baza.Prijavi(new VozicekController(baza.Context), TestnaBaza.Drugi);
        await drugi.DodajKnjigo(knjiga.Id, new KolicinaZahteva { Kolicina = 1 });

        Assert.IsInstanceOfType(await drugi.UrediKolicino(knjiga.Id,
            new KolicinaZahteva { Kolicina = 0 }), typeof(BadRequestObjectResult));
        Assert.IsInstanceOfType(await prvi.UrediKolicino(knjiga.Id,
            new KolicinaZahteva { Kolicina = 3 }), typeof(NotFoundObjectResult));
        Assert.AreEqual(1, (await baza.Context.PostavkeVozicka.SingleAsync()).Kolicina);
    }
}
