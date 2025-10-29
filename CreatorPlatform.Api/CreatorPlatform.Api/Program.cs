using CreatorPlatform.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CreatorPlatform API",
        Version = "v1",
        Description = "API para gerenciamento de conteúdos e playlists."
    });
});
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Sqlite")));
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("Open", p => p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseHttpsRedirection();
app.UseSwagger();

app.UseSwaggerUI(c =>
{
    // Aponta explicitamente para o JSON correto
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CreatorPlatform API v1");

    // UI servida em /swagger
    c.RoutePrefix = "swagger";

    // (opcional) abre a doc já expandida
    // c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.List);
});

app.UseCors("Open");
app.MapControllers();

// aplica migrations
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.Run();
