using Infrastructure;
using Infrastructure.SignalR;
using Microsoft.EntityFrameworkCore;
using Modules.Common;
using Modules.Common.Data;
using Modules.LineBot;
using Modules.Notification;
using Modules.Nug;
using Modules.Nug.Data;
using Modules.Stock;
using Modules.Stock.Data;
using Modules.TaiPower;
using Modules.TaiPower.Data;
using NET_API.Config;
using NET_API.Data;
using DotNetEnv;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var environment = builder.Environment;

if (builder.Environment.IsDevelopment())
{
    Env.Load();
}

builder.Services.AddInfrastructure();
builder.Services.AddCommonModule();
builder.Services.AddStockModule();
builder.Services.AddLineBotModule();
builder.Services.AddNotificationModule();
builder.Services.AddNugModule();
builder.Services.AddTaiPowerModule();

builder.Services.AddDataProtection()
    .SetApplicationName("NugAPI");

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var allowOrigins = new[]
{
    "https://mak-web.zeabur.app",
    "http://localhost:5173"
};

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowMakWeb", policy =>
    {
        policy.WithOrigins(allowOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .SetIsOriginAllowed(origin =>
              {
                  Console.WriteLine($"Checking origin: {origin}");
                  return allowOrigins.Contains(origin);
              });
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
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
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });

builder.Services.AddSingleton<DbConnConfig>();
builder.Services.AddScoped<ICommonDbContext>(serviceProvider => serviceProvider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<IStockDbContext>(serviceProvider => serviceProvider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<INugDbContext>(serviceProvider => serviceProvider.GetRequiredService<ApplicationDbContext>());
builder.Services.AddScoped<ITaiPowerDbContext>(serviceProvider => serviceProvider.GetRequiredService<ApplicationDbContext>());

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var dbConnConfig = new DbConnConfig();
    builder.Configuration.GetSection("Database").Bind(dbConnConfig);

    if (environment.IsDevelopment())
    {
        options.UseSqlite(dbConnConfig.GetConnectionString(environment.ContentRootPath));
    }
    else
    {
        options.UseNpgsql(dbConnConfig.GetConnectionString(), npgsqlOptions =>
        {
            npgsqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(5),
                errorCodesToAdd: null
            );
        });
    }
});

var app = builder.Build();

if (app.Environment.IsDevelopment() && app.Configuration.GetValue("Database:AutoMigrate", true))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowMakWeb");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHub<ChatHub>("/chathub");

app.Run();

