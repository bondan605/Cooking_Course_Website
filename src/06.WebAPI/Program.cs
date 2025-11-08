// Import FluentValidation core library
using FluentValidation;
// Import FluentValidation ASP.NET Core integration
using Serilog;
using Serilog.Events;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MyApp.WebAPI.Configuration;
using MyApp.WebAPI.Data;
using MyApp.WebAPI.Extensions;
using MyApp.WebAPI.Middleware;
using MyApp.WebAPI.Services;
using System.Reflection;
using System.Text;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);

// ========== CONTROLLERS ==========
builder.Services.AddControllers();


// ========== DATABASE CONFIG ==========
var isDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

if (isDocker)
{
    builder.Services.AddSqlServerDatabase(builder.Configuration);
}
else
{
    // Non-Docker / Lokal
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
    {
        options.UseSqlServer(builder.Configuration.GetConnectionString("LinqConnection")
            ?? builder.Configuration.GetConnectionString("DefaultConnection")!);

        if (builder.Environment.IsDevelopment())
        {
            options.EnableSensitiveDataLogging();
            options.EnableDetailedErrors();
        }
    });
}

// ==========================
// FORWARDED HEADERS (untuk nginx / reverse proxy)
// ==========================
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor |
                                ForwardedHeaders.XForwardedProto |
                                ForwardedHeaders.XForwardedHost;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();

    if (builder.Environment.IsDevelopment())
        options.ForwardLimit = null;
});

// ==========================
// API BASE URL
// ==========================
var apiBaseUrl = builder.Configuration["ClientSettings:ApiBaseUrl"]
                 ?? "http://localhost:5099";
var apiBaseUri = new Uri(apiBaseUrl);

// Daftarkan AutoMapper untuk object-to-object mapping
// Akan scan assembly untuk mencari Profile classes
builder.Services.AddAutoMapperProfiles();


// Konfigurasi FluentValidation
// AddFluentValidationAutoValidation: otomatis validate input sebelum masuk ke controller
builder.Services.AddFluentValidationAutoValidation();

// Daftarkan business services (CategoryService, ProductService)
builder.Services.AddApplicationServices();


// ========== CORE SERVICES ==========
builder.Services.AddAutoMapperProfiles();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddApplicationServices();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.WithOrigins(
                // Custom domains
                "http://soup.com",
                "http://www.soup.com",
                "http://api.soup.com",
                // "http://api.soup:5000",
                // Custom domains WITHOUT .com (backward compatibility)
                "http://soup",
                "http://www.soup",
                "http://api.soup",
                // Development localhost
                "http://localhost:5085",
                "https://localhost:7100",
                "http://localhost:5099",
                "https://localhost:7269"
            )
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()
            .SetIsOriginAllowedToAllowWildcardSubdomains();
    });
});

// ========== JWT CONFIGURATION ==========
var jwtSettingsSection = builder.Configuration.GetSection("JwtSettings");
builder.Services.Configure<JwtSettings>(jwtSettingsSection);
var jwtSettings = jwtSettingsSection.Get<JwtSettings>() ?? new JwtSettings();

// Tambahkan authentication JWT bearer
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = jwtSettings.ValidateIssuer,
        ValidateAudience = jwtSettings.ValidateAudience,
        ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
        ValidateLifetime = true,
        ValidIssuer = jwtSettings.Issuer,
        ValidAudience = jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
        ClockSkew = TimeSpan.FromMinutes(jwtSettings.ClockSkew)
    };
});

// ========== AUTHORIZATION POLICIES ==========
builder.Services.AddAuthorizationPolicies();

// ========== REGISTER CUSTOM SERVICES ==========
builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IMyClassService, MyClassService>();

// ========== MEDIATR ==========================
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));


// ========== SWAGGER CONFIG ==========
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title = "Soup API",
        Version = "v1",
        Description = "A Soup Course API with JWT Authentication",
        Contact = new()
        {
            Name = "Soup Team",
            Email = "dev@company.com"
        }
    });

    // Include XML documentation (optional)
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath);

    // JWT Bearer setup for Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Masukkan token JWT seperti ini: Bearer {token}",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
    });
});

// ========== BUILD APP ==========
var app = builder.Build();

// ========== AUTO-MIGRATE DATABASE ==========
try
{
    var migrationResult = await app.MigrateAllDatabasesAsync(
        continueOnError: app.Environment.IsDevelopment()
    );

    if (!app.Environment.IsDevelopment() && !migrationResult.IsSuccessful)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogCritical("🛑 Application startup aborted due to migration failures in production");
        throw new InvalidOperationException("Database migration failed in production environment");
    }
}
catch (Exception ex)
{
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "💥 Failed to run database migrations");
    if (!app.Environment.IsDevelopment()) throw;
    logger.LogWarning("⚠️ Continuing without database in development mode");
}

// ========== MIDDLEWARE PIPELINE ==========
if (app.Environment.IsDevelopment() || app.Environment.EnvironmentName == "Docker")
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Soup API V1");
        c.RoutePrefix = "swagger";
    });
}

Console.WriteLine($"🌍 Environment: {app.Environment.EnvironmentName}");


app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();


// ========== START APLIKASI ==========

// Jalankan aplikasi - method ini akan block thread dan listen untuk requests
app.Run();
