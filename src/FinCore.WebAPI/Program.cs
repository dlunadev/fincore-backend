using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using FinCore.Application.Accounts.UseCases;
using FinCore.Application.Audit.UseCases;
using FinCore.Application.Auth.UseCases;
using FinCore.Application.Transactions.UseCases;
using FinCore.Infrastructure;
using FinCore.Infrastructure.Persistence;
using FinCore.Infrastructure.Persistence.Seed;
using FinCore.WebAPI.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

static string? FindEnvFile(string name)
{
  var dir = new DirectoryInfo(Directory.GetCurrentDirectory());
  while (dir != null)
  {
    var path = Path.Combine(dir.FullName, name);
    if (File.Exists(path)) return path;
    dir = dir.Parent;
  }
  return null;
}

var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";
if (environment == "Development")
{
  var envFile = FindEnvFile(".env.local") ?? FindEnvFile(".env");
  if (envFile != null) DotNetEnv.Env.Load(envFile);
}

var builder = WebApplication.CreateBuilder(args);

// ── Infrastructure (DbContext, repositories, JWT service, etc.)
builder.Services.AddInfrastructure(builder.Configuration);

// ── Use cases
builder.Services.AddScoped<LoginUseCase>();
builder.Services.AddScoped<GetAccountsUseCase>();
builder.Services.AddScoped<GetAccountUseCase>();
builder.Services.AddScoped<CreateAccountUseCase>();
builder.Services.AddScoped<UpdateAccountUseCase>();
builder.Services.AddScoped<DeactivateAccountUseCase>();
builder.Services.AddScoped<GetTransactionsUseCase>();
builder.Services.AddScoped<GetTransactionUseCase>();
builder.Services.AddScoped<CreateTransactionUseCase>();
builder.Services.AddScoped<CompleteTransactionUseCase>();
builder.Services.AddScoped<RejectTransactionUseCase>();
builder.Services.AddScoped<GetAuditLogsUseCase>();

// ── JWT Authentication
var jwtKey = builder.Configuration["Jwt:SecretKey"]!;
builder.Services
  .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
  .AddJwtBearer(options =>
  {
    options.TokenValidationParameters = new TokenValidationParameters
    {
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateLifetime = true,
      ValidateIssuerSigningKey = true,
      ValidIssuer = builder.Configuration["Jwt:Issuer"],
      ValidAudience = builder.Configuration["Jwt:Audience"],
      IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
  });

builder.Services.AddAuthorization();

// ── CORS
var allowedOrigin = builder.Configuration["Cors:AllowedOrigin"]!;
builder.Services.AddCors(options =>
  options.AddPolicy("AllowFrontend", policy =>
    policy.WithOrigins(allowedOrigin)
      .AllowAnyHeader()
      .AllowAnyMethod()));

// ── Rate limiting
builder.Services.AddRateLimiter(options =>
{
  options.AddFixedWindowLimiter("login", limiter =>
  {
    limiter.Window = TimeSpan.FromMinutes(1);
    limiter.PermitLimit = 10;
    limiter.QueueLimit = 0;
    limiter.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
  });
  options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// ── Health checks
builder.Services.AddHealthChecks();

// ── Controllers + Swagger
builder.Services.AddControllers()
  .AddJsonOptions(opts =>
    opts.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
  c.SwaggerDoc("v1", new OpenApiInfo { Title = "FinCore API", Version = "v1" });
  c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
  {
    Name = "Authorization",
    Type = SecuritySchemeType.Http,
    Scheme = "bearer",
    BearerFormat = "JWT",
    In = ParameterLocation.Header
  });
  c.AddSecurityRequirement(new OpenApiSecurityRequirement
  {
    {
      new OpenApiSecurityScheme
      {
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
      },
      []
    }
  });
});

// ────────────────────────────────────────────────────────────────
var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
  app.UseSwagger();
  app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "FinCore API v1"));
}

app.UseCors("AllowFrontend");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHealthChecks("/healthz");

if (app.Environment.IsDevelopment())
{
  using var scope = app.Services.CreateScope();
  var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
  await db.Database.MigrateAsync();
  await DataSeeder.SeedAsync(db);
}

app.Run();
