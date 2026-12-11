using Microsoft.EntityFrameworkCore;
using SalesProcessing.Api.Context;
using SalesProcessing.Api.Interfaces;
using SalesProcessing.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<SalesDbContext>(options => 
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("SalesDatabase")));
builder.Services.AddScoped<ISalesService, SalesService>();
builder.Services.AddScoped<IReferenceService, ReferenceService>();

builder.Services.AddControllers();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ViteDev", policy =>
        policy
            .SetIsOriginAllowed(origin =>
            {
                var uri = new Uri(origin);
                return uri.Host is "localhost" or "127.0.0.1";
            })
            .AllowAnyHeader()
            .AllowAnyMethod());
});
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseCors("ViteDev");

app.UseAuthorization();

app.MapControllers();

app.Run();
