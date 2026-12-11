using ProgAssignment.Services;

// =============================================================
// CODE ATTRIBUTION
// =============================================================
// Title: ASP.NET Core MVC Scaffolding
// Author: Microsoft
// Date: 2026
// Version: .NET 10
// Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/

// Title: Entity Framework Core Documentation
// Author: Microsoft
// Date: 2026
// Version: EF Core 10
// Availability: https://learn.microsoft.com/en-us/ef/core/

// Title: ExchangeRate-API Documentation
// Author: ExchangeRate-API
// Date: 2026
// Availability: https://www.exchangerate-api.com/docs

// Title: Design Patterns: Elements of Reusable Object-Oriented Software
// Author: Gamma, E., Helm, R., Johnson, R., Vlissides, J.
// Date: 1994
// Availability: https://www.oreilly.com/library/view/design-patterns-elements/0201633612/

// Title: C# Full Course for Beginners
// Author: Bro Code
// Date: 2024
// Availability: https://www.youtube.com/@BroCodez

// AI Disclosure:
// Anthropic. 2026. Claude (Version Sonnet 4.6). [Large language model]
// Available at: https://claude.ai
// [Accessed: 22 April 2026]
// =============================================================

var builder = WebApplication.CreateBuilder(args);

// 1. MVC
builder.Services.AddControllersWithViews();

// 2. HTTP CLIENT → API SERVICE
// Registers a typed HttpClient for the ApiService.
// The base URL is pulled from appsettings.json so it can be changed
// per environment without touching the code.
// The MVC app no longer talks to the database directly —
// all data goes through the API instead.
var apiBaseUrl = builder.Configuration["ApiSettings:BaseUrl"]!;

builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri(apiBaseUrl);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    ServerCertificateCustomValidationCallback =
        HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
});

// 3. SESSION
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();
app.UseSession();
app.UseAuthorization();
app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
