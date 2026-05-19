
using Azure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Threading.RateLimiting;
using VisitorManagement.Api.Filter;
using VisitorManagement.Api.Helper;
using VisitorManagement.Api.Middleware;
using VisitorManagement.Api.Swagger;
using VisitorManagement.Core.Interfaces;
using VisitorManagement.Core.Services;
using VisitorManagement.Infrastructure.Data;
using VisitorManagement.Infrastructure.Repositories;
using VisitorManagement.Infrastructure.Services;
using VisitorManagement.Shared.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

//builder.Services.AddControllers();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<CustomValidationFilter>();
});



Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)  // read from appsettings.json
    .Enrich.FromLogContext()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning) // reduce noise
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", Serilog.Events.LogEventLevel.Error)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.Authority = "http://10.121.25.203:8080/realms/suntec";
    options.Audience = "account";
    options.RequireHttpsMetadata = false;

    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = "http://10.121.25.203:8080/realms/suntec",
        ValidateAudience = true,
        ValidAudience = "account",
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero 
    };



    //options.Events = new JwtBearerEvents
    //{
    //    OnChallenge = async context =>
    //    {
    //        if (!context.Response.HasStarted)
    //        {
    //            context.HandleResponse(); 
    //            context.Response.StatusCode = 401;
    //            context.Response.ContentType = "application/json";

    //            var result = System.Text.Json.JsonSerializer.Serialize(new
    //            {
    //                status = 401,
    //                error = "Unauthorized",
    //                message = context.ErrorDescription ?? "Token invalid or expired"
    //            });

    //            await context.Response.WriteAsync(result);
    //        }
    //    }
    //};



    options.Events = new JwtBearerEvents
    {
        // Triggered when token is missing or invalid
        OnChallenge = async context =>
        {
            // Stop default response
            context.HandleResponse();

            // Ensure response not already written
            if (context.Response.HasStarted)
                return;

            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json";

            string message;

            // Detect missing or invalid token
            if (!context.Request.Headers.ContainsKey("Authorization"))
                message = "Missing Authorization header. Please provide a valid token.";
            else
                message = "Unauthorized request. Please provide a valid API token.";

            var response = new
            {
                status = false,
                message,
                statusCode = 401
            };

            var json = System.Text.Json.JsonSerializer.Serialize(response);

            // Write to response stream
            await context.Response.WriteAsync(json);

            // 🔹 This ensures response is properly flushed on all environments
            await context.Response.CompleteAsync();
        },

        // Triggered when token is expired or can't be validated
        //OnAuthenticationFailed = async context =>
        //{
        //    context.NoResult();
        //    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        //    context.Response.ContentType = "application/json";

        //    var response = new
        //    {
        //        status = false,
        //        message = " Unauthorized request. Token is invalid or expired.",
        //        statusCode = StatusCodes.Status401Unauthorized
        //    };


        //    // 🔹 Log this failed authentication
        //    var logService = ServiceResolver.GetApiLogService(context.HttpContext);
        //    await logService.LogErrorAsync(
        //        message: "JWT authentication failed",
        //        endpoint: context.Request.Path,
        //        exception: context.Exception.ToString(),
        //        userId: "",
        //        requestPayload: ""
        //    );


        //    var json = System.Text.Json.JsonSerializer.Serialize(response);
        //    await context.Response.WriteAsync(json);
        //},

        OnForbidden = async context =>
        {
            context.Response.StatusCode = 401;
            context.Response.ContentType = "application/json";

            var result = System.Text.Json.JsonSerializer.Serialize(new
            {
                status = false,
                message = "Unauthorized request. Please provide a valid API token.",
                statusCode = 401
            });



            // 🔹 Log forbidden access
            var logService = ServiceResolver.GetApiLogService(context.HttpContext);
            await logService.LogErrorAsync(
                message: "Forbidden access - insufficient permissions",
                endpoint: context.Request.Path,
                exception: "Access Denied",
                userId: "",
                requestPayload: ""
            );

            var json = System.Text.Json.JsonSerializer.Serialize(result);

            await context.Response.WriteAsync(result);
        }




    };



});




// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IInvitationService, InvitationService>();
builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IApiLogService, ApiLogService>();
builder.Services.AddScoped<IApiLogRepository, ApiLogRepository>();

builder.Services.AddScoped<IQrCodeService, QrCodeService>();

builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<ISmtpSettingsRepository, SmtpSettingsRepository>();
builder.Services.AddScoped<IEmailTemplateRepository, EmailTemplateRepository>();

builder.Services.AddSingleton<ILogService, LogService>();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));



//builder.Services.Configure<ApiBehaviorOptions>(options =>
//{
//    options.InvalidModelStateResponseFactory = context =>
//    {
//        var errors = context.ModelState
//            .Where(e => e.Value.Errors.Count > 0)
//            .Select(e => new
//            {
//                Field = e.Key,
//                Error = e.Value.Errors.First().ErrorMessage
//            }).ToList();

//        return new BadRequestObjectResult(new
//        {
//            message = "Validation failed. Please check the input fields.",
//            status = false,
//            errors,
//            statusCode = 400
//        });
//    };
//});


builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    //options.InvalidModelStateResponseFactory = context =>
    //{
    //    // Collect all invalid or missing field names (flattened)
    //    var missingFields = context.ModelState
    //        .Where(e => e.Value.Errors.Count > 0)
    //        .Select(e => e.Key.Contains('.') ? e.Key.Split('.').Last() : e.Key) // flatten nested fields like Invitations[0].recipientEmail
    //        .Distinct()
    //        .ToList();

    //    // Build your exact message format (with leading space before 'Invalid')
    //    string message = missingFields.Any()
    //        ? $" Invalid request format. Missing required fields: {string.Join(", ", missingFields)}"
    //        : " Invalid request format. Missing required fields.";

    //    var response = new
    //    {
    //        status = false,
    //        message = message,
    //        statusCode = StatusCodes.Status400BadRequest
    //    };

    //    return new BadRequestObjectResult(response);
    //};





    options.SuppressModelStateInvalidFilter = true;
});





// Configure Rate Limiting
builder.Services.AddRateLimiter(options =>
{
    // Limit: 5 requests every 10 seconds per IP
    options.AddFixedWindowLimiter("DefaultPolicy", limiterOptions =>
    {
        limiterOptions.PermitLimit = 5; // allow 5 requests
        limiterOptions.Window = TimeSpan.FromSeconds(10);
        limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        limiterOptions.QueueLimit = 0;
    });

    // Customize the response when limit is hit
    options.OnRejected = (context, token) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";

        var jsonResponse = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = false,
            message = "Too many requests. Please try again later.",
            statusCode = StatusCodes.Status429TooManyRequests
        });

        return new ValueTask(context.HttpContext.Response.WriteAsync(jsonResponse, token));

    };
});




builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "Visitor Management API", Version = "v1" });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement()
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

    
    options.OperationFilter<AddUnauthorizedResponseOperationFilter>();
});




var app = builder.Build();

app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
    app.UseSwaggerUI();
//}

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();
app.UseMiddleware<UnsupportedMediaTypeMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseMiddleware<DuplicateKeyValidationMiddleware>();
app.UseMiddleware<MethodNotAllowedMiddleware>();
app.UseRateLimiter();
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();



// Custom 404 Handler
app.Use(async (context, next) =>
{
    await next();

    if (context.Response.StatusCode == StatusCodes.Status404NotFound &&
        !context.Response.HasStarted)
    {
        context.Response.ContentType = "application/json";

        var response = new
        {
            status = false,
            message = $"API endpoint '{context.Request.Path}' not found.",
            statusCode = StatusCodes.Status404NotFound
        };

        var json = System.Text.Json.JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(json);
    }
});




app.MapControllers();

app.Run();
