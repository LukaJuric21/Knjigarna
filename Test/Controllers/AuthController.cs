using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Test.Models;

namespace Test.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public AuthController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // Registracija uporabnika
        [HttpPost("register")]
        public async Task<IActionResult> Registriraj(Registracija podatki)
        {
            // Preverimo, ali email že obstaja
            var obstojeciEmail = await _userManager
                .FindByEmailAsync(podatki.Email);

            if (obstojeciEmail != null)
            {
                return BadRequest("Email je že v uporabi.");
            }

            // Preverimo, ali uporabniško ime že obstaja
            var obstojeciUporabnik = await _userManager
                .FindByNameAsync(podatki.Username);

            if (obstojeciUporabnik != null)
            {
                return BadRequest("Uporabniško ime je že v uporabi.");
            }

            // Ustvarimo novega uporabnika
            var uporabnik = new IdentityUser
            {
                UserName = podatki.Username,
                Email = podatki.Email
            };

            var rezultat = await _userManager
                .CreateAsync(uporabnik, podatki.Password);

            if (!rezultat.Succeeded)
            {
                return BadRequest(rezultat.Errors);
            }

            return Ok("Registracija je uspešna.");
        }

        // Prijava uporabnika
        [HttpPost("login")]
        public async Task<IActionResult> Prijavi(Prijava podatki)
        {
            var uporabnik = await _userManager
                .FindByEmailAsync(podatki.Email);

            if (uporabnik == null)
            {
                return Unauthorized("Napačen email ali geslo.");
            }

            _signInManager.AuthenticationScheme =
                IdentityConstants.BearerScheme;

            var rezultat = await _signInManager.PasswordSignInAsync(
                uporabnik,
                podatki.Password,
                isPersistent: false,
                lockoutOnFailure: true
            );

            if (!rezultat.Succeeded)
            {
                return Unauthorized("Napačen email ali geslo.");
            }

            return new EmptyResult();
        }

        // Pridobivanje podatkov prijavljenega uporabnika
        [Authorize]
        [HttpGet("me")]
        public async Task<IActionResult> MojProfil()
        {
            var uporabnik = await _userManager.GetUserAsync(User);

            if (uporabnik == null)
            {
                return Unauthorized();
            }

            return Ok(new
            {
                uporabnik.Id,
                uporabnik.UserName,
                uporabnik.Email
            });
        }
    }
}