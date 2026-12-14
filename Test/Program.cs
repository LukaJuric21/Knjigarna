using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Services;

var builder = WebApplication.CreateBuilder(args);

// Povezava s podatkovno bazo
builder.Services.AddDbContext<KnjigarnaContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Knjigarna")
        ?? "Data Source=knjigarna.db"));

// Registracija in prijava uporabnikov
builder.Services.AddIdentityApiEndpoints<IdentityUser>(options =>
{
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 8;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<KnjigarnaContext>();

// Preverjanje uporabniških pravic
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<KnjigaService>();

var app = builder.Build();

// Podatkovna baza za funkcionalne teste
if (app.Environment.IsEnvironment("FunctionalTesting"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<KnjigarnaContext>();
    await db.Database.MigrateAsync();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (!app.Environment.IsEnvironment("FunctionalTesting"))
{
    app.UseHttpsRedirection();
}

// Preverjanje identitete in pravic uporabnika
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();
app.Run();

public partial class Program { }