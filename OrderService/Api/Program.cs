using Api.EndPoints;
using Application;
using Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(s =>
{
    s.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo()
    {
        Title = "Api Ticket",
        Version = "v1",
        Description = "Microservicios de Orden Ticket"
    });
});

builder.Services.AddApplicationServices();

builder.Services.AddInfrastructureServices(builder.Configuration);







var app = builder.Build();



app.UseHttpsRedirection();

app.UseSwagger();
app.UseSwaggerUI();
app.MapOrderEndpoints();



app.Run();
