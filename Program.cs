using FinalProjectAPI.Data;
using Microsoft.EntityFrameworkCore;
using NSwag.AspNetCore; // NSwag v14+

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// EF Core DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// NSwag (Swagger/OpenAPI)
builder.Services.AddOpenApiDocument(settings =>
{
    settings.Title = "IT3045C Final Project API";
    settings.Version = "v1";
});

var app = builder.Build();

// Apply migrations & seed
using (var scope = app.Services.CreateScope())
{
    var ctx = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await ctx.Database.MigrateAsync();
    await DbSeeder.SeedAsync(ctx);
}

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

// NSwag
app.UseOpenApi();
app.UseSwaggerUi();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
