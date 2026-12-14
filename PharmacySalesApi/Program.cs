using FluentValidation;
using PharmacySalesApi.Infrastructure;
using PharmacySalesApi.Services;
using PharmacySalesApi.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<InMemoryStore>();

builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<SaleService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateSaleRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();