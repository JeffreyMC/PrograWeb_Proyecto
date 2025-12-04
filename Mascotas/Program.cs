using Mascotas.Data;
using Mascotas.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

//habilita cors para hacer llamadas a la api desde el frontend
builder.Services.AddCors(options =>
    options.AddPolicy("AllowSpecificOrigin", builder =>
    {
        builder.WithOrigins("https://localhost:7078")
        .AllowAnyMethod()
        .AllowAnyHeader();

    })
);

//base de datos en memoria
//builder.Services.AddDbContext<MascotasContext>(options =>
//    options.UseInMemoryDatabase("MascotasDB")
//);

//coneccion a base de datos
builder.Services.AddDbContext<MascotasContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBConnection"))
);

var app = builder.Build();


// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


//usar cors
app.UseCors("AllowSpecificOrigin");

app.UseHttpsRedirection();

app.UseAuthorization();


app.MapControllers();

app.Run();
