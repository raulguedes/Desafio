using Desafio.Api.Configurations;
using Desafio.Infra.Data.Context;
using Microsoft.EntityFrameworkCore;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DesafioContext>(opt => opt.UseInMemoryDatabase("Desafio"));

builder.Services.AddControllers();

builder.Services.AddDependencyInjectionConfiguration(builder.Configuration);

builder.Services.AddSwaggerConfiguration();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();


app.UseSwaggerSetup();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
