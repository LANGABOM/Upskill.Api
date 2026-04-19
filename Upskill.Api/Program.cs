using Upskill.Api.DataProviders.Repositories;
using Upskill.Api.Infrastructure.Data;
using Upskill.Api.Services.Implementations;
using Upskill.Api.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// 🔹 Add services to the container
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔥 Register your dependencies (BEFORE Build)
builder.Services.AddSingleton<DapperContext>();

builder.Services.AddScoped<LeagueRepository>();
builder.Services.AddScoped<ILeagueRepository, LeagueService>();

// 🔹 Build app
var app = builder.Build();

// 🔥 Middleware (order matters)
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// (Later you'll add authentication here)
// app.UseAuthentication();

app.UseAuthorization();

app.MapControllers();

app.Run();