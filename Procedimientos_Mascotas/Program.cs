using Microsoft.EntityFrameworkCore;
using Procedimientos_Mascotas.Data;
using Procedimientos_Mascotas.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

////base de datos en memoria
//builder.Services.AddDbContext<ProcedimientosContext>(options =>
//    options.UseInMemoryDatabase("ProcedimientosDB")
//);

//coneccion a base de datos
builder.Services.AddDbContext<ProcedimientosContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection"))
);

//Servicio para hacer llamadas a las API
builder.Services.AddHttpClient();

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
