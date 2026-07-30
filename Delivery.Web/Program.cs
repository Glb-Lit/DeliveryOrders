using Delivery.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDatabase(builder.Configuration);

var app = builder.Build();

app.MapControllers();

app.Run();
