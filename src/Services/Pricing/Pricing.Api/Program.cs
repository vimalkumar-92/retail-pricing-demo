using Microsoft.EntityFrameworkCore;
using Pricing.Api;
using Pricing.Application;
using Pricing.Domain;
using Pricing.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi(); // .NET 10 Native OpenAPI
builder.Services.AddSwaggerGen();

// JWT Auth
var jwtKey = builder.Configuration["Jwt:Key"] ?? "a_very_long_secret_key_for_retail_pricing_development";
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "RetailPricing",
            ValidAudience = builder.Configuration["Jwt:Audience"] ?? "RetailPricingWeb",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

// Configure SQL Server
builder.Services.AddDbContext<PricingDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency Injection
builder.Services.AddScoped<IPricingRepository, PricingRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJobRepository, JobRepository>();
builder.Services.AddScoped<ICsvParser, CsvParser>();

// Background Worker
builder.Services.AddHostedService<PricingBackgroundWorker>();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi(); // .NET 10 Native OpenAPI endpoint
    app.UseSwagger(); // Generates the classic /swagger/v1/swagger.json
    app.UseSwaggerUI(); // Enables the visual /swagger/index.html UI
    
    // Auto-migrate and seed database
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<PricingDbContext>();
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    
    db.Database.EnsureCreated();
    
    // Dynamic Admin Seeding from appsettings.json
    if (!db.Users.Any())
    {
        var adminEmail = config["SeedData:DefaultAdmin:Email"] ?? "admin@retailpricing.com";
        var adminName = config["SeedData:DefaultAdmin:FullName"] ?? "System Admin";
        var adminPass = config["SeedData:DefaultAdmin:Password"] ?? "Admin@123";

        db.Users.Add(new User 
        { 
            Email = adminEmail, 
            FullName = adminName, 
            PasswordHash = adminPass, 
            Role = "Admin",
            Region = "Global"
        });
        db.SaveChanges();
    }
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
