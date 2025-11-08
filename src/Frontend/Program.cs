using Frontend.Components;
using Frontend.Components.Pages;
using Frontend.Handlers;
using Frontend.Services;
using Frontend.Services.Interface;
using MudBlazor.Services;
using Microsoft.AspNetCore.HttpOverrides;

var builder = WebApplication.CreateBuilder(args);


// ==========================
// DETEKSI DOCKER / LOKAL
// ==========================
var isDocker = Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true";

if (isDocker)
{
    var apiBaseUrl = Environment.GetEnvironmentVariable("ApiBaseUrl");
    if (!string.IsNullOrEmpty(apiBaseUrl))
    {
        builder.Configuration["ApiBaseUrl"] = apiBaseUrl;
    }
}

// ==========================
// API BASE URL
// ==========================
var apiBaseUrlConfig = builder.Configuration["ApiBaseUrl"];
var baseUri = new Uri(apiBaseUrlConfig ?? "http://localhost:5099");

// ==========================
// SERVICES
// ==========================
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

builder.Services.AddScoped(sp =>
{
    var authHandler = sp.GetRequiredService<AuthorizationHeaderHandler>();

    // Buat HttpClientHandler untuk menonaktifkan validasi SSL
    var sslHandler = new HttpClientHandler
    {
        ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
    };

    // AuthorizationHeaderHandler harus berada di luar (paling dekat ke frontend)
    authHandler.InnerHandler = sslHandler;

    // Buat HttpClient dengan handler yang sudah digabung
    return new HttpClient(authHandler)
    {
        BaseAddress = baseUri
    };
});

builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddScoped<AuthorizationHeaderHandler>();
//builder.Services.AddScoped(sp =>
//{
//    var httpClientHandler = new HttpClientHandler
//    {
//        ServerCertificateCustomValidationCallback =
//            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
//    };

//    var httpClient = new HttpClient(httpClientHandler)
//    {
//        BaseAddress = new Uri("https://localhost:7269/")
//    };

//    return httpClient;
//});


// ============== Register services ==============
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ITransactionService, TransactionService>();
builder.Services.AddScoped<IPaymentMethodService, PaymentMethodService>();
builder.Services.AddSingleton<AuthenticationStateService>();
builder.Services.AddScoped<Frontend.Helpers.HttpHelper>();
builder.Services.AddScoped<CourseSecureService>();
builder.Services.AddScoped<CheckoutSecureService>();



builder.Services.AddScoped<IForgotPasswordService, ForgotPasswordService>();
builder.Services.AddScoped<IPaymentMethodService, PaymentMethodService>();

// Add MudBlazor services
builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();



var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Enable static files serving
app.UseStaticFiles();

// Create images directory if not exists
var imagesPath = Path.Combine(app.Environment.WebRootPath, "images", "category", "course", "payment", "soup");
if (!Directory.Exists(imagesPath))
{
    Directory.CreateDirectory(imagesPath);
}

// Rest of middleware...
app.UseRouting();

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();