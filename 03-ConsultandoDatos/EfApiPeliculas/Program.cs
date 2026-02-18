using EfApiPeliculas;
using Microsoft.EntityFrameworkCore;

 var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Swagger / OpenAPI (Swashbuckle)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string connectionString = builder.Configuration.GetConnectionString("EfApiPeliculas")!;
builder.Services.AddDbContext<ApplicationDbContext>(opc =>
{
    //sqlserver.UseNetTopologySuite(): para trabajar con tipos espaciales (geográficos) en SQL Server.
    opc.UseSqlServer(connectionString,sqlserver => sqlserver.UseNetTopologySuite());

    //para consultas de solo lectura, mejora el rendimiento al no rastrear los cambios en las entidades recuperadas.
    opc.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
