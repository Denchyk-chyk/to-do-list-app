using Business;
using Data;
using WebApi.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
var policy = builder.AddMvcCorsPolicy();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddBaseDataLayer(builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=TodoList.db");
builder.Services.AddBusinessLayer();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    _ = app.UseSwagger();
    _ = app.UseSwaggerUI();
    _ = app.UseCors(policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
}
else
{
    _ = app.UseCors(policy);
}

app.MapControllers();
_ = DataSeeder.SeedAsync(app);

app.Run();

public partial class Program
{
    protected Program()
    {
    }
}
