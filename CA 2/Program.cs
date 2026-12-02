using CA_2.Data;
using CA_2.Models;
using CA_2.Services;
using CA_2.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("DB Connection string missing");


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
// Add Postgres Database

builder.Services.AddScoped<QuestImportService>();

// Registers the database
builder.Services.AddDbContext<EftContext>(opt =>
    opt.UseNpgsql(connectionString));

// Register identity with our endpoints
builder.Services.AddIdentityApiEndpoints<ApplicationUser>()
    .AddEntityFrameworkStores<EftContext>();

// Register the repositories
builder.Services.AddScoped<IQuestProgressRepository, QuestProgressRepository>();

// Repository interface - EF Core repository implementation
builder.Services.AddScoped<
    IQuestProgressRepository,
    QuestProgressRepository>();

// Service interface - business logic implementation
builder.Services.AddScoped<
    IQuestProgressService,
    QuestProgressService>();

// Register importer for hideout
builder.Services.AddScoped<HideoutImportService>();

// Register hideout repository
builder.Services.AddScoped<IHideoutRepository, HideoutRepository>();

// Register hideout service
builder.Services.AddScoped<IHideoutService, HideoutService>();

builder.Services.AddSingleton<ItemLookupService>();

// Allow the frontend to call this API
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Enable Authorisation
builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

var app = builder.Build();

// Health check
app.MapGet("/health", () => Results.Ok("Healthy"));

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    
    using var scope = app.Services.CreateScope();

    var importer = scope.ServiceProvider
        .GetRequiredService<QuestImportService>();

    var path = Path.Combine(
        app.Environment.ContentRootPath,
        "Data",
        "SeedData",
        "quests.json"
    );

    await importer.ImportQuestsAsync(path);
}

// Run the importer when explicity stated
if (args.Contains("--seed-hideout"))
{
    // Create dependancy injection scope
    using var scope = app.Services.CreateScope();
    
    // Retrieve importer through injection
    var importer = scope.ServiceProvider
        .GetRequiredService<HideoutImportService>();
    
    // Locate hideout.json
    var path = Path.Combine(app.Environment.ContentRootPath,
        "Data",
        "SeedData",
        "hideout.json"
    );
    // Execute import
    await importer.ImportAsync(path);
    Console.WriteLine("Hideout import complete");

    return;
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseCors("ReactFrontend");

app.MapControllers();

// Build the login and reg endpoints (no need for a controller, just let the identity control logins)
app.MapGroup("/api/auth")
    .MapIdentityApi<ApplicationUser>();

app.Run();