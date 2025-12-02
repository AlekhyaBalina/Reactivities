using Microsoft.EntityFrameworkCore;
using Persistence;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.

app.MapControllers();//give routing
using var scope=app.Services.CreateScope();
var services=scope.ServiceProvider;
try
{
    var context=services.GetRequiredService<AppDbContext>();  //gives access to query the db
    await context.Database.MigrateAsync();
    await DbInitializer.SeedData(context);
    
}
catch(Exception ex)
{
    var Logger = services.GetRequiredService<ILogger<Program>>();
    Logger.LogError(ex,"An error occured during migration.");
}


app.Run();
