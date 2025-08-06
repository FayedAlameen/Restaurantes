using Restaurantes.Infrastructure.Persistency;
using Restaurantes.Infrastructure.Extensions;
using Restaurantes.Infrastructure.Seeders;
using Restaurantes.Application.Extensions;
using Serilog;
using Serilog.Events;
using Restaurantes.API.Middlewares;
using Restaurantes.Domain.Entities;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<ErrorHandlingMiddle>();
builder.Services.AddScoped<RequestTimeLoggingMiddleware>();


builder.Services.AddApplication();
builder.Services.AddInfrastructer(builder.Configuration);
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration)
);
var app = builder.Build();

var scope = app.Services.CreateScope();
var seeder = scope.ServiceProvider.GetRequiredService<IRestauranteSeeder>();
await seeder.Seed();
// Configure the HTTP request pipeline.
app.UseMiddleware<ErrorHandlingMiddle>();
app.UseMiddleware<RequestTimeLoggingMiddleware>();
app.UseSerilogRequestLogging();
if (app.Environment.IsDevelopment()) 
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapIdentityApi<User>();

app.UseAuthorization();

app.MapControllers();

app.Run();
