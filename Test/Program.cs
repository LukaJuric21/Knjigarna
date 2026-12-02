using Microsoft.EntityFrameworkCore;
using Test.Data;
using Test.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<KnjigarnaContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Knjigarna")
        ?? "Data Source=knjigarna.db"));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddScoped<KnjigaService>();

var app = builder.Build();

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

app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
