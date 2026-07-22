using DeviceLog.Api.Infrastructure;
using DeviceLog.Application.Common.Behaviors;
using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Interfaces.Services;
using DeviceLog.Application.Validations.User;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Infrastructure;
using DeviceLog.Infrastructure.HealthChecks;
using DeviceLog.Infrastructure.Identity.Seed;
using DeviceLog.Infrastructure.Identity.Services;
using DeviceLog.Infrastructure.Identity.Users;
using DeviceLog.Infrastructure.Repositories;
using DeviceLog.Infrastructure.Services;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Npgsql;
using ProSpace.Api.Infrastructure.OpenApi;
using Scalar.AspNetCore;
using System.Text;
using System.Threading.RateLimiting;

namespace DeviceLog.DeviceLog.Api
{
    public partial class Program
    {
        private static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // --- DATABASE & IDENTITY CONFIGURATION ---
            builder.Services.AddDbContext<DeviceLogDbContext>(options =>
            {
                options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Controllers registration with global ValidationFilter
            builder.Services.AddControllers();

            //MediatR service
            builder.Services.AddMediatR(cfg =>
            {
                //Command and query
                cfg.RegisterServicesFromAssembly(typeof(LoginUserCommand).Assembly);

                //Behaviors
                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
                cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
            });

            // FluentValidation setup
            builder.Services.AddValidatorsFromAssembly(typeof(LoginUserCommandValidator).Assembly);

            // IDENTITY SETUP (Clean API approach: Core only, no cookie authentication conflicts)
            builder.Services.AddIdentityCore<AppUser>(options =>
            {
                //Token settings
                options.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultProvider;

                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 1;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = false;

                // SignIn settings
                options.SignIn.RequireConfirmedEmail = false;

                // User settings
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<AppRole>()
            .AddEntityFrameworkStores<DeviceLogDbContext>()
            .AddDefaultTokenProviders();

            // AUTHENTICATION SETUP (Using builder.Configuration)
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false;
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateIssuerSigningKey = true,
                    ValidAudience = builder.Configuration["JWT:ValidAudience"],
                    ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]
                                        ?? throw new Exception("JWT:Secret not found")))
                };
            });

            //Set a time-limited token
            builder.Services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(1);
            });

            //Limitations for the ping service
            builder.Services.AddRateLimiter(options =>
            {
                options.AddFixedWindowLimiter("ping", config =>
                {
                    config.PermitLimit = 10;
                    config.Window = TimeSpan.FromMinutes(1);
                    config.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                    config.QueueLimit = 0;
                });

                options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            });

            // AUTHORIZATION SETUP
            builder.Services.AddAuthorization();

            // Automated ASP.NET Core ModelState validation handling
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(e => e.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                        );

                    var response = BaseResponse.ValidationError(errors);
                    return new BadRequestObjectResult(response);
                };

                options.SuppressModelStateInvalidFilter = true;
            });

            // Exception Handling infrastructure
            builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
            builder.Services.AddProblemDetails();

            // Native .NET 10 OpenAPI Engine setup
            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer((document, context, cancellationToken) =>
                {
                    document.Info = new OpenApiInfo { Title = "Auto API", Version = "V1" };
                    return Task.CompletedTask;
                });

                options.AddDocumentTransformer<BearerSecuritySchemeTransformer>();
                options.AddSchemaTransformer<ProSpace.Api.Infrastructure.Swagger.BaseResponseSchemaTransformer>();
            });

            //Http context accessor
            builder.Services.AddHttpContextAccessor();

            // Application Services
            builder.Services
                .AddHostedService<DevicePollingService>()
                .AddScoped<IIdentityService, IdentityService>()
                .AddScoped<ITokenService, TokenService>()
                .AddScoped<ISecurityService, SecurityService>()
                .AddScoped<IUnitOfWork, UnitOfWork>()
                .AddScoped<IPingService, PingService>();

            builder.Services
                .AddHealthChecks()
                .AddCheck<DevicePollingHealthCheck>("device_polling");

            //Repositories
            builder.Services
                .AddScoped<IDevicesRepository, DevicesRepository>()
                .AddScoped<IUsersRepository, UsersRepository>();

            var app = builder.Build();

            // Global Exception Handler MUST be the very first middleware
            app.UseExceptionHandler();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.MapScalarApiReference(options =>
                {
                    options
                        .WithTitle("Auto API Documentation")
                        .WithTheme(ScalarTheme.DeepSpace)
                        .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
                });
            }

            app.UseHttpsRedirection();
            app.UseRouting();

            // CORS execution order: AFTER Routing, BEFORE Auth
            if (app.Environment.IsDevelopment())
            {
                app.UseCors(c => c
                    .WithOrigins("http://localhost:3000", "http://localhost:5173")
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
            }
            else
            {
                app.UseCors(c => c
                    .WithOrigins("https://production-frontend.ru") //TODO
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials());
            }

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // AUTOMATIC MIGRATIONS ON STARTUP
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                try
                {
                    var context = services.GetRequiredService<DeviceLogDbContext>();

                    if (context.Database.IsRelational())
                        await context.Database.MigrateAsync();
                    await IdentitySeed.SeedAsync(services);
                }
                catch (Exception ex)
                {
                    var logger = services.GetRequiredService<ILogger<Program>>();
                    logger.LogError(ex, "An error occurred while migrating the database.");
                }
            }

            await app.RunAsync();
        }
    }
}
