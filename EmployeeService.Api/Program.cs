using EmployeeService.Api.Extensions;
using EmployeeService.Infrastructure.Extensions;
using EmployeeService.Infrastructure.Identity;
using EmployeeService.Infrastructure.Persistence;
using EmployeeService.Infrastructure.Seed;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

using Serilog;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

#region ====================== 1. LOGGING (Serilog) ======================

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

#endregion


#region ====================== 2. CORE SERVICES ======================

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(); // .NET 9 OpenAPI

#endregion


#region ====================== 3. SWAGGER CONFIG ======================

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập token theo dạng: Bearer {token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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

#endregion


#region ====================== 4. APPLICATION + INFRA ======================

builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure(builder.Configuration);

#endregion


#region ====================== 5. REDIS ======================

var redisConn = builder.Configuration.GetSection("Redis")["ConnectionString"];
builder.Services.AddStackExchangeRedisCache(opt =>
{
    opt.Configuration = redisConn;
});

#endregion


#region ====================== 6. JWT AUTHENTICATION ======================

var jwtSection = builder.Configuration.GetSection("Jwt");
var secretKey = jwtSection["SecretKey"] ?? "";
var issuer = jwtSection["Issuer"];
var audience = jwtSection["Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = issuer,
        ValidAudience = audience,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey)),

        ClockSkew = TimeSpan.FromSeconds(10)
    };
});

builder.Services.AddAuthorization();

#endregion


var app = builder.Build();

#region ====================== 7. MIDDLEWARE ======================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.UseSerilogRequestLogging();

app.MapControllers();

#endregion


#region ====================== 8. AUTO MIGRATE + SEED ======================

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    for (var i = 0; i < 15; i++)
    {
        try
        {
            await db.Database.MigrateAsync();
            break;
        }
        catch
        {
            await Task.Delay(1500);
        }
    }

    var userManager = scope.ServiceProvider
        .GetRequiredService<Microsoft.AspNetCore.Identity.UserManager<AppUser>>();

    await DbSeeder.SeedAsync(db, userManager, CancellationToken.None);
}

#endregion

app.Run();