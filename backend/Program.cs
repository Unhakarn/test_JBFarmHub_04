using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Jbfarmhubbend.Database;
using Microsoft.OpenApi;
using Jbfarmhubbend.Extensions;
using Jbfarmhubbend.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Enable CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Register Custom Services
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<Jbfarmhubbend.Services.Common.IIdentityService, Jbfarmhubbend.Services.Common.IdentityService>();
builder.Services.AddScoped<Jbfarmhubbend.Services.Auth.IAuthService, Jbfarmhubbend.Services.Auth.AuthService>();
builder.Services.AddScoped<Jbfarmhubbend.Services.Workflow.IApprovalService, Jbfarmhubbend.Services.Workflow.ApprovalService>();
builder.Services.AddScoped<Jbfarmhubbend.Services.Purchase.IPurchaseService, Jbfarmhubbend.Services.Purchase.PurchaseService>();
builder.Services.AddScoped<Jbfarmhubbend.Services.Warehouse.IWarehouseService, Jbfarmhubbend.Services.Warehouse.WarehouseService>();

// JWT Configuration
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["Secret"] ?? "SuperSecretKey12345678901234567890";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"] ?? "JBFarmHUB",
        ValidAudience = jwtSettings["Audience"] ?? "JBFarmHUB_Client",
        IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(secretKey))
    };
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"))
           .UseSnakeCaseNamingConvention());

var app = builder.Build();

// Seed Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try 
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.Migrate(); // Auto-migration
        await DbInitializer.SeedAsync(context);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while migrating or seeding the database.");
    }
}

app.UseGlobalExceptionHandling();

if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseCors("AllowFrontend");

app.UseAuthentication(); // Must be before Authorization
app.UseAuthorization();

app.MapControllers();

app.MapOpenApi();
app.MapScalarApiReference();


app.Run();
