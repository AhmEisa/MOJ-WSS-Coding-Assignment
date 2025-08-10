using Microsoft.EntityFrameworkCore;
using ProductManagementSystem.Infrastructure.Data;
using ProductManagementSystem.Application.Repositories;
using ProductManagementSystem.Application.Mappers;
using ProductManagementSystem.Application.Services;
using ProductManagementSystem.Application.Validators;
using ProductManagementSystem.Infrastructure.Repositories;
using ProductManagementSystem.Application.Queries;
using ProductManagementSystem.Domain.Entities;
using ProductManagementSystem.Application.DTOs;
using FluentValidation;
using MediatR;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add MediatR
builder.Services.AddMediatR(typeof(GetAllProductsQuery).Assembly);

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(ProductValidator).Assembly);

// Add Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ISupplierRepository, SupplierRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add Mappers
builder.Services.AddScoped<IMapper<Product, ProductDto>, ProductMapper>();
builder.Services.AddScoped<IMapper<Supplier, SupplierDto>, SupplierMapper>();

// Add Application Services
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ISupplierService, SupplierService>();
builder.Services.AddScoped<ILookupService, LookupService>();

// Add Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"), 
        b => b.MigrationsAssembly("ProductManagementSystem.API")));

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    context.Database.EnsureCreated();
}

app.Run(); 