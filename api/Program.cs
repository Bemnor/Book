using api.Data;
using api.Models;
using System.Globalization;
using System.Net;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.Configure<BookstoreXmlOptions>(builder.Configuration.GetSection("BookstoreXml"));
builder.Services.AddSingleton<IBookstoreRepository, BookstoreXmlRepository>();

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.UseHttpsRedirection();




app.Run();

