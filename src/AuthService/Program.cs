using AuthService.Features.Auth.Register;
using AuthService.Infrastructure.Database;
using AuthService.Infrastructure.Repositories;
using AuthService.Infrastructure.Security;
using AuthService.Middlewares;
using AuthService.Repositories;
using FluentValidation;
using Scalar.AspNetCore;
using AuthService.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddApplicationServices();


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

// Middleware
app.UseExceptionHandler();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();