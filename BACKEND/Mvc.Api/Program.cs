using DbModel.demoDb;
using Microsoft.EntityFrameworkCore;
using Mvc.Bussnies.CalzadoB;
using Mvc.Bussnies.CalzadoTipoB;
using Mvc.Repository.CalzadoRepo.Contratos;
using Mvc.Repository.CalzadoRepo.Implementacion;
using Mvc.Repository.CalzadoTipoRepo.Contratos;
using Mvc.Repository.CalzadoTipoRepo.Implementacion;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<_demoContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("demoDb");
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
});

builder.Services.AddScoped<ICalzadoRepository, CalzadoRepository>();
builder.Services.AddScoped<ICalzadoBussnies, CalzadoBussnies>();

builder.Services.AddScoped<ICalzadoTipoRepository, CalzadoTipoRepository>();
builder.Services.AddScoped<ICalzadoTipoBussnies, CalzadoTipoBussnies>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

app.Run();