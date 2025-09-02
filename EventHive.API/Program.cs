using EventHive.Api.Data;
using EventHive.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;


namespace EventHive.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // -----------------------------------------------------------------------------
            // Database
            // -----------------------------------------------------------------------------
            builder.Services.AddDbContext<AppDbContext>(opt =>
                opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // -----------------------------------------------------------------------------
            // Services
            // -----------------------------------------------------------------------------
            builder.Services.AddHttpContextAccessor();   // Needed for AuditService
            builder.Services.AddScoped<JwtService>();
            builder.Services.AddScoped<NotificationService>();
            builder.Services.AddScoped<AuditService>();

            builder.Services.AddControllers()
     .AddJsonOptions(options =>
     {
         options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
     });

            // -----------------------------------------------------------------------------
            // Swagger (JWT support)
            // -----------------------------------------------------------------------------
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "EventHive API",
                    Version = "v1"
                });

                var securityScheme = new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Description = "Enter 'Bearer {token}'",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,   // 👈 important!
                    Scheme = "Bearer",
                    BearerFormat = "JWT"
                };

                c.AddSecurityDefinition("Bearer", securityScheme);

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
            new string[] {}
        }
    });
            });


            // -----------------------------------------------------------------------------
            // JWT Authentication
            // -----------------------------------------------------------------------------
            JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

            var jwt = builder.Configuration.GetSection("Jwt");
            var keyBytes = Encoding.UTF8.GetBytes(jwt["Key"]!);

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),

                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidIssuer = jwt["Issuer"],        // "EventHive"
                        ValidAudience = jwt["Audience"],    // "EventHiveUsers"

                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero,

                        RoleClaimType = ClaimTypes.Role,
                        NameClaimType = ClaimTypes.NameIdentifier
                    };

                    // 👇 Debug logging so you see in console why a token failed
                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = ctx =>
                        {
                            Console.WriteLine("JWT FAILED: " + ctx.Exception.Message);
                            return Task.CompletedTask;
                        },
                        OnTokenValidated = ctx =>
                        {
                            Console.WriteLine("JWT OK for userId=" +
                                ctx.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value);
                            return Task.CompletedTask;
                        }
                    };
                });

            // -----------------------------------------------------------------------------
            // CORS (Angular at localhost:4200)
            // -----------------------------------------------------------------------------
            builder.Services.AddCors(opt =>
            {
                opt.AddPolicy("AllowAngular",
                    policy => policy
                        .WithOrigins("http://localhost:4200")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
            });

            var app = builder.Build();

            // -----------------------------------------------------------------------------
            // Middleware pipeline
            // -----------------------------------------------------------------------------
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseCors("AllowAngular");

            app.UseAuthentication();   // Must be before UseAuthorization
            app.UseAuthorization();

            app.MapControllers();

            app.Run();




        }
    }
}
