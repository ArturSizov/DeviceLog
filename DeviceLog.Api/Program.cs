using DeviceLog.Api.Filters;
using DeviceLog.Api.Infrastructure;
using DeviceLog.Application.Common.Behaviors;
using DeviceLog.Application.Common.Interfaces;
using DeviceLog.Application.Features.Commands.Device;
using DeviceLog.Application.Features.Commands.User;
using DeviceLog.Application.Features.Handlers.Device;
using DeviceLog.Application.Features.Queries.Device;
using DeviceLog.Application.Features.Queries.User;
using DeviceLog.Application.Interfaces.Repositories;
using DeviceLog.Application.Interfaces.Services;
using DeviceLog.Contracts.Contracts.Response;
using DeviceLog.Infrastructure;
using DeviceLog.Infrastructure.Identity.Services;
using DeviceLog.Infrastructure.Identity.Users;
using DeviceLog.Infrastructure.Repositories;
using DeviceLog.Infrastructure.Services;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using ProSpace.Api.Infrastructure.OpenApi;
using Scalar.AspNetCore;
using System.Reflection;
using System.Text;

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
        builder.Services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        });

        //MediatR service
        builder.Services.AddMediatR(cfg =>
        {
            //User command and query
            cfg.RegisterServicesFromAssembly(typeof(CreateUserCommand).Assembly)
            .RegisterServicesFromAssembly(typeof(DeleteUserCommand).Assembly)
            .RegisterServicesFromAssembly(typeof(SoftDeleteCommand).Assembly)
            .RegisterServicesFromAssembly(typeof(UpdateUserCommand).Assembly)
            .RegisterServicesFromAssembly(typeof(GetAllUsersQuery).Assembly)
            .RegisterServicesFromAssembly(typeof(GetByAppUserIdQuery).Assembly)
            .RegisterServicesFromAssembly(typeof(GetByUserIdQuery).Assembly);

            //Device command and query
            cfg.RegisterServicesFromAssembly(typeof(CreateDeviceCommand).Assembly)
            .RegisterServicesFromAssembly(typeof(DeleteDeviceCommand).Assembly)
            .RegisterServicesFromAssembly(typeof(GetDeviceByIdQuery).Assembly)
            .RegisterServicesFromAssembly(typeof(GetDeviceByIpQuery).Assembly)
            .RegisterServicesFromAssembly(typeof(GetDevicesByUserIdQuery).Assembly)
            .RegisterServicesFromAssembly(typeof(UpdateDeviceCommand).Assembly)
            .RegisterServicesFromAssembly(typeof(UpdateDeviceStatusCommand).Assembly);

            //Behaviors
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
            cfg.AddOpenBehavior(typeof(LoggingBehavior<,>));
        });

        // FluentValidation setup
        builder.Services.AddValidatorsFromAssembly(typeof(CreateDeviceHandler).Assembly);

        // IDENTITY SETUP (Clean API approach: Core only, no cookie authentication conflicts)
        builder.Services.AddIdentityCore<AppUser>(options =>
        {
            // Password settings
            options.Password.RequireDigit = false;
            options.Password.RequireLowercase = false;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequiredLength = 6;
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
                ValidAudience = builder.Configuration["JWT:ValidAudience"],
                ValidIssuer = builder.Configuration["JWT:ValidIssuer"],
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                    builder.Configuration["JWT:Secret"] ?? throw new Exception("JWT secret not found")))
            };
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
            .AddScoped<IIdentityService, IdentityService>()
            .AddScoped<ITokenService, TokenService>()
            .AddScoped<ISecurityService, SecurityService>()
            .AddScoped<IUnitOfWork, UnitOfWork>();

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
        app.UseCors(c => c.AllowAnyHeader().AllowAnyOrigin().AllowAnyMethod());

        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        await app.RunAsync();
    }
}
