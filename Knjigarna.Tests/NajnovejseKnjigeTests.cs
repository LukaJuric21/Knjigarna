using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using Test.Controllers;
using Test.Models;
using Test.Services;

namespace Knjigarna.Tests;

[TestClass]
public sealed class NajnovejseKnjigeTests
{
    [TestMethod]
    public async Task Test_Najnovejse_SortiraInOmejiRezultat()
    {
        using var baza = new TestnaBaza();
        var stara = baza.DodajKnjigo("Stara", 10, new DateTime(2024, 1, 1));
        var nova = baza.DodajKnjigo("Nova", 10, new DateTime(2025, 1, 1));
        var srednja = baza.DodajKnjigo("Srednja", 10, new DateTime(2024, 6, 1));
        var controller = new KnjigeController(baza.Context, new KnjigaService());

        var odgovor = (OkObjectResult)await controller.PridobiNajnovejseKnjige(2);
        var podatki = JsonSerializer.SerializeToElement(odgovor.Value);
        Assert.AreEqual(2, podatki.GetArrayLength());
        Assert.AreEqual(nova.Id, podatki[0].GetProperty("Id").GetInt32());
        Assert.AreEqual(srednja.Id, podatki[1].GetProperty("Id").GetInt32());
        Assert.IsInstanceOfType(await controller.PridobiNajnovejseKnjige(101), typeof(BadRequestObjectResult));
    }
}
