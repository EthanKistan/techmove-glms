using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ProgAssignment.API.Repositories;
using ProgAssignment.API.Services;
using ProgAssignment.Models;
using System.Text;

// =============================================================
// CODE ATTRIBUTION
// =============================================================

// Title: ASP.NET Core Web API Documentation
// Author: Microsoft
// Date: 2026
// Version: .NET 10
// Availability: https://learn.microsoft.com/en-us/aspnet/core/web-api/

// Title: JWT Bearer Authentication in ASP.NET Core
// Author: Microsoft
// Date: 2026
// Availability: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/

// Title: Swashbuckle / Swagger for ASP.NET Core
// Author: Swashbuckle Contributors
// Date: 2026
// Availability: https://github.com/domaindrivendev/Swashbuckle.AspNetCore

// Title: Entity Framework Core Documentation
// Author: Microsoft
// Date: 2026
// Version: EF Core 10
// Availability: https://learn.microsoft.com/en-us/ef/core/

// Title: Design Patterns: Elements of Reusable Object-Oriented Software
// Author: Gamma, E., Helm, R., Johnson, R., Vlissides, J.
// Date: 1994
// Availability: https://www.oreilly.com/library/view/design-patterns-elements/0201633612/

// AI Disclosure:
// Anthropic. 2026. Claude (Version Sonnet 4.6). [Large language model]
// Available at: https://claude.ai
// [Accessed: June 2026]
// =============================================================

var builder = WebApplication.CreateBuilder(args);

// 1. DATABASE
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. JWT AUTHENTICATION
var jwtKey = builder.Configuration["Jwt:Key"]!;
var jwtIssuer = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// 3. REPOSITORIES AND SERVICES
builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
builder.Services.AddScoped<IContractService, ContractService>();

// 4. CONTROLLERS
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });

// 5. SWAGGER
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "GLMS API",
        Version = "v1",
        Description = "Global Logistics Management System - Backend API"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token. Example: Bearer eyJhbGci..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// 6. CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMVC", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "GLMS API v1"));
}

app.UseCors("AllowMVC");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// DATABASE INITIALISATION
// EnsureCreated creates all tables from the EF Core model if they don't exist yet.
// Retries up to 5 times to handle Docker startup timing.
using (var scope = app.Services.CreateScope())
{
    const int maxRetries = 5;
    for (int attempt = 1; attempt <= maxRetries; attempt++)
    {
        try
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();
            Console.WriteLine("Database ready.");
            break;
        }
        catch (Exception ex)
        {
            if (attempt == maxRetries)
                Console.WriteLine($"Database init failed after {maxRetries} attempts: {ex.Message}");
            else
            {
                Console.WriteLine($"Database init attempt {attempt} failed, retrying in 5s... ({ex.Message})");
                Thread.Sleep(5000);
            }
        }
    }
}

app.Run();

// Marker class used by WebApplicationFactory in the test project.
public class ApiMarker { }
