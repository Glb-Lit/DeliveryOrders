using Delivery.Web.Errors;
using Delivery.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddInfrastructure(builder.Configuration)
    .AddServices();

builder.Services
    .AddValidators()
    .AddExceptionHandling();

builder.Services
    .AddControllers()
    .ConfigureApiErrorHandling();

builder.Services.AddSwaggerGen();


var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
