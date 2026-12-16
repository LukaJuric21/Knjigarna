using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Services;

var builder = WebApplication.CreateBuilder(args);

// Povezava s podatkovno bazo
builder.Services.AddDbContext<KnjigarnaContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Knjigarna")
        ?? "Data Source=knjigarna.db"));

// Registracija in prijava uporabnikov + vloge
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

// Inicializacija baze, vlog in privzetega admin uporabnika
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<KnjigarnaContext>();
    await db.Database.MigrateAsync();

    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

    string[] vloge = ["Admin", "Uporabnik"];
    foreach (var vloga in vloge)
    {
        if (!await roleManager.RoleExistsAsync(vloga))
        {
            await roleManager.CreateAsync(new IdentityRole(vloga));
        }
    }

    var adminEmail = builder.Configuration["SeedAdmin:Email"] ?? "admin@knjigarna.si";
    var adminUsername = builder.Configuration["SeedAdmin:Username"] ?? "admin";
    var adminPassword = builder.Configuration["SeedAdmin:Password"] ?? "Admin123!";

    var adminUser = await userManager.FindByEmailAsync(adminEmail);
    if (adminUser == null)
    {
        adminUser = new IdentityUser
        {
            UserName = adminUsername,
            Email = adminEmail,
            EmailConfirmed = true
        };

        var ustvarjen = await userManager.CreateAsync(adminUser, adminPassword);
        if (ustvarjen.Succeeded)
        {
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }
    }
    else if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
    {
        await userManager.AddToRoleAsync(adminUser, "Admin");
    }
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