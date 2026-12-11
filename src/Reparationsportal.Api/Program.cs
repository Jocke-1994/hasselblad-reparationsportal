using Microsoft.EntityFrameworkCore;
using Reparationsportal.Infrastructure;
using Reparationsportal.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Okända fel blir ProblemDetails (500) utan stacktrace, och 404/405 får samma format.
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Databasen skapas och migreras när appen startar, så att en ny miljö fungerar direkt.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    if (db.Database.IsRelational())
    {
        db.Database.Migrate();
    }
}

app.UseAuthorization();
app.MapControllers();

app.Run();

// Gör Program synlig för WebApplicationFactory i integrationstesterna.
public partial class Program;
