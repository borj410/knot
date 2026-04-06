using Microsoft.EntityFrameworkCore;
using System.Globalization;
using Microsoft.AspNetCore.Diagnostics;
using System.Text.Json;
using KnotBackend.shared.ErrorHandling;
using KnotBackend.shared.Domain.Exceptions;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using KnotBackend.IAM.Application.Internal.CommandServices;
using KnotBackend.IAM.Application.Internal.OutboundServices;
using KnotBackend.IAM.Domain.Model.Commands;
using KnotBackend.IAM.Domain.Repositories;
using KnotBackend.IAM.Infrastructure.Persistence.Repositories;
using KnotBackend.IAM.Infrastructure.Tokens.JWT.Configuration;
using KnotBackend.IAM.Infrastructure.Tokens.JWT.Services;
using KnotBackend.shared.Domain.Repositories;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Configuration;
using KnotBackend.shared.Infrastructure.Persistence.EFC.Repositories;
using KnotBackend.shared.Domain.Constants;
using KnotBackend.users.Application.ACL;
using KnotBackend.users.Application.Internal.CommandServices;
using KnotBackend.users.Application.Internal.QueryServices;
using KnotBackend.users.Domain.Model.Aggregates;
using KnotBackend.users.Domain.Model.ValueObjects;
using KnotBackend.users.Domain.Repositories;
using KnotBackend.users.Domain.Services;
using KnotBackend.users.Infrastructure.Repositories;
using KnotBackend.users.Interfaces.ACL;
using KnotBackend.users.Interfaces.REST.Transform;
using KnotBackend.forums.Application.Internal.CommandServices;
using KnotBackend.forums.Application.Internal.QueryServices;
using KnotBackend.forums.Domain.Repositories;
using KnotBackend.forums.Domain.Services;
using KnotBackend.forums.Infrastructure.Repositories;
using KnotBackend.forums.Interfaces.REST.Transform;
using KnotBackend.IAM.Domain.Model.Aggregates;
using KnotBackend.commerce.Application.Internal.CommandServices;
using KnotBackend.commerce.Application.Internal.QueryServices;
using KnotBackend.commerce.Application.ACL;
using KnotBackend.commerce.Domain.Repositories;
using KnotBackend.commerce.Domain.Services;
using KnotBackend.commerce.Infrastructure.Repositories;
using KnotBackend.commerce.Interfaces.ACL;
using KnotBackend.commerce.Interfaces.REST.Transform;
using KnotBackend.notifications.Application.Internal.CommandServices;
using KnotBackend.notifications.Application.Internal.QueryServices;
using KnotBackend.notifications.Domain.Repositories;
using KnotBackend.notifications.Domain.Services;
using KnotBackend.notifications.Infrastructure.Repositories;
using KnotBackend.notifications.Interfaces.REST.Transform;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Json Web Token
builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

builder.Services.AddScoped<ITokenService, TokenService>();

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var tokenSecret = builder.Configuration.GetSection("TokenSettings:Secret").Value;
        if (string.IsNullOrWhiteSpace(tokenSecret))
        {
            throw new InvalidOperationException("TokenSettings:Secret is required.");
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(tokenSecret)),
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

// CORS Policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllPolicy",
        policy => policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());
});

// Localization
builder.Services.AddLocalization();
var localizationOptions = new RequestLocalizationOptions();
var supportedCultures = new[]
{
    new CultureInfo("en-US"),
    new CultureInfo("es-ES")
};
localizationOptions.SupportedCultures = supportedCultures;
localizationOptions.SupportedUICultures = supportedCultures;
localizationOptions.SetDefaultCulture("en-US");
localizationOptions.ApplyCurrentCultureToResponseHeaders = true;

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(RegisterCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(RegisterUserCustomerCompositeCommandHandler).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(LoginAdminCommand).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(LoginAdminCommandHandler).Assembly);
});

// Database Connection (with System Variable)
var baseCredentials = builder.Configuration.GetConnectionString("DefaultConnection");
var dbName = builder.Configuration.GetConnectionString("DbName");

var finalConnectionString = $"{baseCredentials}database={dbName};";

if (string.IsNullOrEmpty(finalConnectionString))
    throw new InvalidOperationException("Database connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(finalConnectionString));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add Authorization
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminAccess", policy =>
    {
        policy.RequireRole("Admin");
    });
});

// Repositories
builder.Services.AddScoped<IUserCustomerRepository, UserCustomerRepository>();
builder.Services.AddScoped<IUserAdminRepository, UserAdminRepository>();
builder.Services.AddScoped<IIdentityRepository, IdentityRepository>();

// Command Services
builder.Services.AddScoped<IUserCustomerCommandService, UserCustomerCommandService>();
builder.Services.AddScoped<IUserAdminCommandService, UserAdminCommandService>();

// Query Services
builder.Services.AddScoped<IUserCustomerQueryService, UserCustomerQueryService>();
builder.Services.AddScoped<IUserAdminQueryService, UserAdminQueryService>();

builder.Services.AddScoped<IUserCustomerContextFacade, UserCustomerContextFacade>();
builder.Services.AddScoped<IUserAdminContextFacade, UserAdminContextFacade>();

// Forum Repositories
builder.Services.AddScoped<IForumRepository, ForumRepository>();
builder.Services.AddScoped<IPostRepository, PostRepository>();
builder.Services.AddScoped<ICommentRepository, CommentRepository>();
builder.Services.AddScoped<IPostReactionRepository, PostReactionRepository>();
builder.Services.AddScoped<IUserForumRepository, UserForumRepository>();

// Forum Command Services
builder.Services.AddScoped<IForumCommandService, ForumCommandService>();
builder.Services.AddScoped<IPostCommandService, PostCommandService>();
builder.Services.AddScoped<ICommentCommandService, CommentCommandService>();
builder.Services.AddScoped<IPostReactionCommandService, PostReactionCommandService>();
builder.Services.AddScoped<IUserForumCommandService, UserForumCommandService>();

// Forum Query Services
builder.Services.AddScoped<IForumQueryService, ForumQueryService>();
builder.Services.AddScoped<IPostQueryService, PostQueryService>();
builder.Services.AddScoped<ICommentQueryService, CommentQueryService>();
builder.Services.AddScoped<IPostReactionQueryService, PostReactionQueryService>();

// Commerce Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartItemRepository, CartItemRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<IUserProductPreferenceRepository, UserProductPreferenceRepository>();

// Commerce Command Services
builder.Services.AddScoped<IProductCommandService, ProductCommandService>();
builder.Services.AddScoped<ICartItemCommandService, CartItemCommandService>();
builder.Services.AddScoped<IOrderCommandService, OrderCommandService>();
builder.Services.AddScoped<IReviewCommandService, ReviewCommandService>();
builder.Services.AddScoped<IUserProductPreferenceCommandService, UserProductPreferenceCommandService>();

// Commerce Query Services
builder.Services.AddScoped<IProductQueryService, ProductQueryService>();
builder.Services.AddScoped<ICartItemQueryService, CartItemQueryService>();
builder.Services.AddScoped<IOrderQueryService, OrderQueryService>();
builder.Services.AddScoped<IReviewQueryService, ReviewQueryService>();
builder.Services.AddScoped<IRecommendationQueryService, RecommendationQueryService>();

// Commerce ACL
builder.Services.AddScoped<IProductContextFacade, ProductContextFacade>();

// Notifications Repositories
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

// Notifications Command Services
builder.Services.AddScoped<INotificationCommandService, NotificationCommandService>();

// Notifications Query Services
builder.Services.AddScoped<INotificationQueryService, NotificationQueryService>();

builder.Services.AddAutoMapper(
    typeof(UsersMappingProfile).Assembly,
    typeof(ForumsMappingProfile).Assembly,
    typeof(CommerceMappingProfile).Assembly,
    typeof(NotificationsMappingProfile).Assembly
);

// Add Controllers
builder.Services.AddControllers()
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(typeof(KnotBackend.shared.Resources.SharedResource));
    });

// Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Knot API",
        Version = "v1",
        Description = "API for the Knot App"
    });
    
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    
   options.AddSecurityRequirement(new OpenApiSecurityRequirement
   {
       {
           new OpenApiSecurityScheme
           {
               Reference = new OpenApiReference
               {
                   Id = "Bearer",
                   Type = ReferenceType.SecurityScheme
               }
           },
           Array.Empty<string>()
       }
   });
});

var app = builder.Build();

app.UseRequestLocalization(localizationOptions);

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        context.Database.EnsureCreated();
        
        var identityRepository = services.GetRequiredService<IIdentityRepository>();
        var unitOfWork = services.GetRequiredService<IUnitOfWork>();
        var logger = services.GetRequiredService<ILogger<Program>>();

        // Initialize Default Admin User
        await InitializeDefaultAdminAsync(context, identityRepository, unitOfWork, logger);

        // Initialize Deleted User for Anonymization
        await InitializeDeletedUserAsync(context, logger);
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initializing default users in the database.");
    }
}

// Helper method to initialize default admin user
async Task InitializeDefaultAdminAsync(AppDbContext context, IIdentityRepository identityRepository, 
    IUnitOfWork unitOfWork, ILogger<Program> logger)
{
    try
    {
        // Check if admin already exists
        var existingIdentity = await identityRepository.GetByUsernameAsync(UserConstants.DefaultAdminUsername);
        
        if (existingIdentity == null)
        {
            logger.LogInformation($"Initializing default admin user '{UserConstants.DefaultAdminUsername}'...");
            
            // Create UserAdmin with manual ID using the new constructor
            var userAdmin = new UserAdmin(
                UserConstants.DefaultAdminUserId,
                UserConstants.DefaultAdminDisplay,
                UserConstants.DefaultAdminUsername,
                UserConstants.DefaultAdminEmail,
                UserConstants.DefaultAdminAccess,
                UserConstants.DefaultAdminSecurityPin
            );
            
            context.UserAdmins.Add(userAdmin);
            await context.SaveChangesAsync();
            
            // Create associated Identity
            var identity = new Identity(
                UserConstants.DefaultAdminUserId,
                UserConstants.DefaultAdminUsername,
                UserConstants.DefaultAdminPassword
            );
            
            await identityRepository.AddAsync(identity);
            await unitOfWork.CompleteAsync();
            
            logger.LogInformation($"Default admin user '{UserConstants.DefaultAdminUsername}' (ID: {UserConstants.DefaultAdminUserId}) created successfully.");
        }
        else
        {
            logger.LogInformation($"Default admin identity for '{UserConstants.DefaultAdminUsername}' already exists in the database.");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error initializing default admin user.");
        throw;
    }
}

// Helper method to initialize deleted user for anonymization
async Task InitializeDeletedUserAsync(AppDbContext context, ILogger<Program> logger)
{
    try
    {
        // Check if deleted user already exists
        var existingDeletedUser = await context.UserCustomers.FirstOrDefaultAsync(uc => uc.Id == UserConstants.DeletedUserId);
        
        if (existingDeletedUser == null)
        {
            logger.LogInformation($"Initializing deleted user for anonymization (ID: {UserConstants.DeletedUserId})...");
            
            // Create UserCustomer with manual ID using the new constructor
            var deletedUser = new UserCustomer(
                UserConstants.DeletedUserId,
                UserConstants.DeletedUserDisplay,
                UserConstants.DeletedUsername,
                UserConstants.DeletedUserEmail,
                UserConstants.DeletedUserIcon,
                UserConstants.DeletedUserPhrase,
                SubscriptionPlan.basic
            );
            
            context.UserCustomers.Add(deletedUser);
            await context.SaveChangesAsync();
            
            logger.LogInformation($"Deleted user for anonymization created successfully (ID: {UserConstants.DeletedUserId}).");
        }
        else
        {
            logger.LogInformation($"Deleted user for anonymization already exists (ID: {UserConstants.DeletedUserId}).");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error initializing deleted user for anonymization.");
        throw;
    }
}

app.UseExceptionHandler(appBuilder =>
{
    appBuilder.Run(async context =>
    {
        var exceptionHandlerPathFeature = context.Features.Get<IExceptionHandlerPathFeature>();
        var exception = exceptionHandlerPathFeature?.Error;
        
        if (exception is ArgumentException catEx && catEx.ParamName == "category")
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";

            var errorResponse = new ErrorResponse
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Validation Error",
                Detail = catEx.Message.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries)[0],
                TraceId = context.TraceIdentifier
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
        else if (exception is DuplicateEntityException dupEx)
        {
            context.Response.StatusCode = StatusCodes.Status409Conflict; 
            context.Response.ContentType = "application/json";

            var errorResponse = new ErrorResponse
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = dupEx.Message,
                TraceId = context.TraceIdentifier
            };

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
        else
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError; 
            context.Response.ContentType = "application/json";

            var errorResponse = new ErrorResponse
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "An error occurred",
                Detail = "An unexpected error occurred. Please try again later.",
                TraceId = context.TraceIdentifier
            };
            
            var logger = appBuilder.ApplicationServices.GetRequiredService<ILogger<Program>>();
            logger.LogError(exception, "An unhandled exception occurred.");

            await context.Response.WriteAsync(JsonSerializer.Serialize(errorResponse));
        }
    });
});

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Knot API V1");
        c.RoutePrefix = "swagger";
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAllPolicy");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();