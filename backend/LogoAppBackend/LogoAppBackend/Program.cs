using LogoAppBackend.Data;
using LogoAppBackend.Services;

using Microsoft.EntityFrameworkCore;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IAdminService, AdminService>();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment()) {
    using IServiceScope scope = app.Services.CreateScope();
    AppDbContext database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await database.Database.ExecuteSqlRawAsync("DROP SCHEMA IF EXISTS public CASCADE; CREATE SCHEMA public;");
    await database.Database.MigrateAsync();
    await new DemoDataSeeder(database).SeedAsync();

    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "LogoApp-API"));
}

app.MapControllers();

app.Run();