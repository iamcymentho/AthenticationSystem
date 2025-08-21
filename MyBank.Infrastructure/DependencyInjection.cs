using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MyBank.Application.Interfaces;
using MyBank.Application.TwoFactor.Commands.EnableTwoFactor;
using MyBank.Domain.Settings;
using MyBank.Infrastructure.Authentication;
using MyBank.Infrastructure.Caching;
using MyBank.Infrastructure.Data;
using MyBank.Infrastructure.Helper;
using MyBank.Infrastructure.Services;
using System.Text;
using System.Text.Json;

namespace MyBank.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services,
                                                           IConfiguration configuration)
        {
            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

            // Redis Cache
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration.GetConnectionString("Redis");
                options.InstanceName = "BakingApp";
            });

            // Configure Two Factor Settings
            services.Configure<TwoFactorSettings>(configuration.GetSection("TwoFactorSettings"));

            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(EnableTwoFactorCommand).Assembly));

            // Authentication & Authorization
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));
            services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IPasswordHashNode, PasswordHashNode>();
            services.AddScoped<IMethodHelper, MethodHelper>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITokenService, TokenService>();


            // Register Two Factor Services
            services.AddScoped<ITwoFactorService, TwoFactorService>();

            // Register supporting services (implement these based on your existing infrastructure)
            services.AddScoped<ISmsService, SmsService>(); // You need to implement this
            services.AddScoped<IEmailService, EmailService>(); // You need to implement this
            services.AddScoped<IEncryptionService, EncryptionService>(); // You need to implement this

            // Configure JWT Authentication
            var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings!.Secret)),
                        ValidateIssuer = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            
            // Caching dependencies
            services.AddSingleton(new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = false
            });

            services.AddScoped<ICacheService, CacheService>();


            return services;

        }
    }
}
