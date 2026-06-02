using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Tbtba.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// التول الرسمية بتاعة دوت نت 9 للـ OpenAPI
builder.Services.AddOpenApi();

// الـ Provider بتاع الـ PostgreSQL لـ Supabase
builder.Services.AddDbContext<ApplicationDbContext>(options => {
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    // دي بتشغل مسار الـ JSON الافتراضي
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();