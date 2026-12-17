using LogoAppBackend.Data;
using LogoAppBackend.Entities.Users;
using LogoAppBackend.Services.Admin;

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IAdminPatientService, AdminPatientService>();
builder.Services.AddScoped<IAdminSpeechTherapistService, AdminSpeechTherapistService>();
builder.Services.AddScoped<IAdminExerciseService, AdminExerciseService>();
builder.Services.AddScoped<IAdminTagService, AdminTagService>();
builder.Services
    .AddIdentityCore<AppUser>(options => options.User.RequireUniqueEmail = true)
    .AddRoles<IdentityRole<long>>()
    .AddEntityFrameworkStores<AppDbContext>();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment()) {
    using IServiceScope scope = app.Services.CreateScope();
    AppDbContext database = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await database.GetService<IMigrator>().MigrateAsync("0");
    await database.Database.MigrateAsync();
    await new DemoDataSeeder(database).SeedAsync();

    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "LogoApp-API"));
}

app.MapControllers();

app.Run();