using Mapster;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using MapsterMapper;
using System.Reflection;
using SurveyBasket.Api;
using SurveyBasket.Api.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var configurations = builder.Configuration["MyKey"];

builder.Services.AddDependencies(builder.Configuration);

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
