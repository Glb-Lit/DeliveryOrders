using Delivery.Infrastructure.Data;
using Delivery.Web.Extensions;
using Delivery.Web.Validators;
using Microsoft.EntityFrameworkCore;

using Delivery.Web.Validators;
using FluentValidation;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssemblyContaining<CreateOrderRequestValidator>();

builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
