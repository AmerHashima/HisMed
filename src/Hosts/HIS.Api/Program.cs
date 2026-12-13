using FluentValidation.AspNetCore;
using HIS.Api.Middleware;
using HIS.Api.Persistence;
using HIS.Clinical.Infrastructure;
using HIS.Contracts;
using HIS.Contracts.Localization;
using HIS.Core.Infrastructure;
using HIS.Identity.Contracts;
using HIS.Identity.Infrastructure;
using HIS.Infrastructure.Common.Persistence;
using HIS.Infrastructure.Common.Web;
using HIS.Localization.Infrastructure;
using HIS.Organization.Infrastructure;
using HIS.Patients.Infrastructure;
using HIS.Practitioners.Infrastructure;
using HIS.ReferenceData.Infrastructure;
using HIS.Scheduling.Infrastructure;
using HIS.Security.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Globalization;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

try
{
    // --------------------------
    // Add services to the container
    // --------------------------
    builder.Services.AddDatabase(builder.Configuration);

    // Modules: seeders run in this order at startup.
    builder.Services.AddLocalizationModule();
    builder.Services.AddCoreModule(builder.Configuration);
    builder.Services.AddReferenceDataModule();
    builder.Services.AddSecurityModule(builder.Configuration);
    builder.Services.AddIdentityModule(builder.Configuration);
    builder.Services.AddOrganizationModule(builder.Configuration);
    builder.Services.AddPatientsModule();
    builder.Services.AddPractitionersModule();
    builder.Services.AddSchedulingModule();
    builder.Services.AddClinicalModule();

    builder.Services.Configure<RequestLocalizationOptions>(options =>
    {
        var supportedCultures = new[]
        {
            CultureInfo.GetCultureInfo("ar"),
            CultureInfo.GetCultureInfo("en")
        };
        options.DefaultRequestCulture = new RequestCulture("ar");
        options.SupportedCultures = supportedCultures;
        options.SupportedUICultures = supportedCultures;
        options.ApplyCurrentCultureToResponseHeaders = true;
    });

    builder.Services.AddControllers(options =>
    {
        options.ModelBindingMessageProvider.SetValueIsInvalidAccessor(value => $"The value '{value}' is invalid.");
    }).ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var localizer = context.HttpContext.RequestServices.GetRequiredService<IApiLocalizer>();
            var errors = context.ModelState
                .Where(entry => entry.Value?.Errors.Count > 0)
                .ToDictionary(
                    entry => entry.Key,
                    entry => entry.Value!.Errors.Select(error =>
                        string.IsNullOrWhiteSpace(error.ErrorMessage)
                            ? localizer["ValidationFailed"]
                            : error.ErrorMessage).ToArray());
            var response = ApiResponse.Fail(localizer["ValidationFailed"], errors) with { TraceId = context.HttpContext.TraceIdentifier };
            return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(response);
        };
    }).AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

    // --------------------------
    // Configure FluentValidation
    // --------------------------
    builder.Services.AddFluentValidationAutoValidation()
                    .AddFluentValidationClientsideAdapters();

    // --------------------------
    // Configure CORS to allow any region
    // --------------------------
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
    });

    // --------------------------
    // Configure JWT Authentication with better error handling
    // --------------------------
    var jwtSettings = builder.Configuration.GetSection("JwtSettings");
    var secretKey = jwtSettings["SecretKey"];
    var issuer = jwtSettings["Issuer"];
    var audience = jwtSettings["Audience"];

    // Validate JWT configuration
    if (string.IsNullOrEmpty(secretKey))
    {
        throw new InvalidOperationException("JWT SecretKey is not configured in appsettings.json");
    }
    if (string.IsNullOrEmpty(issuer))
    {
        throw new InvalidOperationException("JWT Issuer is not configured in appsettings.json");
    }
    if (string.IsNullOrEmpty(audience))
    {
        throw new InvalidOperationException("JWT Audience is not configured in appsettings.json");
    }

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.SaveToken = true;
        options.RequireHttpsMetadata = false; // Set to true in production
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            ClockSkew = TimeSpan.Zero, // No tolerance for expiration
            // Additional validation
            RequireExpirationTime = true,
            RequireSignedTokens = true
        };

        // Enhanced events for better debugging
        options.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                logger.LogError("Authentication failed: {Error}", context.Exception.Message);
                
                if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                {
                    context.Response.Headers.Append("Token-Expired", "true");
                    logger.LogWarning("Token expired at {Time}", ((SecurityTokenExpiredException)context.Exception).Expires);
                }
                else if (context.Exception.GetType() == typeof(SecurityTokenInvalidSignatureException))
                {
                    logger.LogError("Invalid token signature - Secret key mismatch!");
                }
                else if (context.Exception.GetType() == typeof(SecurityTokenInvalidIssuerException))
                {
                    logger.LogError("Invalid issuer - Expected: {Expected}, Got: {Actual}", 
                        issuer, ((SecurityTokenInvalidIssuerException)context.Exception).InvalidIssuer);
                }
                else if (context.Exception.GetType() == typeof(SecurityTokenInvalidAudienceException))
                {
                    logger.LogError("Invalid audience - Expected: {Expected}", audience);
                }
                
                return Task.CompletedTask;
            },
            OnChallenge = context =>
            {
                var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<Program>>();
                var localizer = context.HttpContext.RequestServices.GetRequiredService<IApiLocalizer>();
                logger.LogWarning("JWT Challenge triggered - Path: {Path}, Error: {Error}", 
                    context.Request.Path, context.Error ?? "No error specified");
                
                context.HandleResponse();
                context.Response.StatusCode = 401;
                context.Response.ContentType = "application/json";
                var result = System.Text.Json.JsonSerializer.Serialize(new
                {
                    success = false,
                    message = localizer["Unauthorized"],
                    language = localizer.Language,
                    direction = localizer.Direction,
                    error = context.Error ?? "authentication_failed",
                    errorDescription = context.ErrorDescription ?? "JWT token validation failed",
                    data = (object?)null
                });
                return context.Response.WriteAsync(result);
            },
            // A signed token is not enough: its session may have been ended by logout, a password change or an administrator.
            OnTokenValidated = async context =>
            {
                var sessions = context.HttpContext.RequestServices.GetRequiredService<ISessionValidator>();
                if (context.Principal?.GetUserId() is not { } userId ||
                    context.Principal.GetSessionId() is not { } sessionId ||
                    !await sessions.IsActiveAsync(userId, sessionId, context.HttpContext.RequestAborted))
                    context.Fail("The session has ended");
            },
            OnForbidden = context =>
            {
                var localizer = context.HttpContext.RequestServices.GetRequiredService<IApiLocalizer>();
                return context.Response.WriteAsJsonAsync(
                    ApiResponse.Fail(localizer["Forbidden"], statusCode: StatusCodes.Status403Forbidden) with
                    {
                        TraceId = context.HttpContext.TraceIdentifier
                    });
            }
        };
    });

    builder.Services.AddAuthorization();

    // --------------------------
    // Configure Swagger with JWT and Global Authorization
    // --------------------------
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Hospital Information System API",
            Version = "v1",
            Description = "HIS API with JWT Authentication - Use the Authorize button to add your Bearer token",
            Contact = new OpenApiContact
            {
                Name = "HIS Development Team",
                Email = "support@his.com",
                Url = new Uri("https://his.com/support")
            },
            License = new OpenApiLicense
            {
                Name = "MIT License",
                Url = new Uri("https://opensource.org/licenses/MIT")
            }
        });

        // Add JWT Authentication to Swagger
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token in the text input below. Example: 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...'",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer",
            BearerFormat = "JWT"
        });

        // Global security requirement - applies to ALL endpoints
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    },
                    Scheme = "oauth2",
                    Name = "Bearer",
                    In = ParameterLocation.Header
                },
                new List<string>()
            }
        });

        // Include XML comments for better documentation
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            c.IncludeXmlComments(xmlPath);
        }

        // Enable annotations for better Swagger documentation
        c.EnableAnnotations();
    });

    // --------------------------
    // Add Health Checks
    // --------------------------
    builder.Services.AddHealthChecks()
        .AddDbContextCheck<HISDbContext>("database");

    // --------------------------
    // Build app
    // --------------------------
    var app = builder.Build();

    // --------------------------
    // Configure middleware pipeline
    // --------------------------
    
    // Global exception handling
    app.UseRequestLocalization();
    app.UseMiddleware<GlobalExceptionMiddleware>();

    // Enable Swagger for all environments
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "HIS API v1");
        c.RoutePrefix = "swagger";
        c.DocumentTitle = "HIS API Documentation";
        c.DisplayRequestDuration();
        c.EnableTryItOutByDefault();
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
        c.DefaultModelsExpandDepth(-1);
        c.EnableFilter();
        c.EnableDeepLinking();
        c.ConfigObject.AdditionalItems["persistAuthorization"] = true;
    });

    // Health check endpoints
    app.MapHealthChecks("/api/health");
    app.MapHealthChecks("/api/health/ready");
    app.MapHealthChecks("/health");

    // Redirect root to Swagger
    app.MapGet("/", () => Results.Redirect("/swagger"));

    // ⭐ CORS must be before Authentication and Authorization
    app.UseCors("AllowAll");

    // Keep local SPA requests on the configured HTTP development endpoint.
    // Redirecting http://localhost:5236 to https://localhost:7294 changes origin;
    // browsers then drop the Authorization header and the API returns 401.
    if (!app.Environment.IsDevelopment())
    {
        app.UseHttpsRedirection();
    }

    // Authentication must come before Authorization
    app.UseAuthentication();
    app.UseAuthorization();

    app.MapControllers();
    app.MapLocalizationEndpoints();
    app.MapCoreEndpoints();
    app.MapReferenceDataEndpoints();
    app.MapSecurityEndpoints();
    app.MapIdentityEndpoints();
    app.MapOrganizationEndpoints();

    // --------------------------
    // Log startup information
    // --------------------------
    var logger = app.Services.GetRequiredService<ILogger<Program>>();
    logger.LogInformation("=================================================");
    logger.LogInformation("HIS API is starting up...");
    logger.LogInformation("Environment: {Environment}", app.Environment.EnvironmentName);
    logger.LogInformation("JWT Issuer: {Issuer}", issuer);
    logger.LogInformation("JWT Audience: {Audience}", audience);
    logger.LogInformation("CORS Policy: AllowAll - Accepting requests from any origin");
    logger.LogInformation("Swagger UI: /swagger");
    logger.LogInformation("Health Check: /api/health");
    logger.LogInformation("=================================================");

    await app.Services.InitializeDatabaseAsync(logger);

    app.Run();
}
catch (ReflectionTypeLoadException ex)
{
    Console.WriteLine("=================================================");
    Console.WriteLine("ReflectionTypeLoadException occurred:");
    Console.WriteLine($"Message: {ex.Message}");

    if (ex.LoaderExceptions != null)
    {
        Console.WriteLine("Loader Exceptions:");
        foreach (var loaderEx in ex.LoaderExceptions)
        {
            if (loaderEx != null)
            {
                Console.WriteLine($"  - {loaderEx.Message}");
                if (loaderEx.InnerException != null)
                {
                    Console.WriteLine($"    Inner: {loaderEx.InnerException.Message}");
                }
            }
        }
    }
    Console.WriteLine("=================================================");
    throw;
}
catch (Exception ex)
{
    Console.WriteLine("=================================================");
    Console.WriteLine($"Startup error: {ex.Message}");
    Console.WriteLine($"Stack trace: {ex.StackTrace}");
    if (ex.InnerException != null)
    {
        Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
    }
    Console.WriteLine("=================================================");
    throw;
}

public partial class Program { }
